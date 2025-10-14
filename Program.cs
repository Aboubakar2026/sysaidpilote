using ApiProject.Data;
using ApiProject.Endpoints;
using ApiProject.Middleware;
using ApiProject.Models;
using ApiProject.Services;
using ApiProject.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// 1. Configuration des services pour l'injection de dépendances

// Ajout du DbContext pour Entity Framework Core avec SQLite
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Ajout des services métier
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<AuthService>();

// Ajout des validateurs FluentValidation
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductValidator>();

// Ajout du gestionnaire d'exceptions global
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Configuration de l'authentification JWT
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!))
    };
});

// Configuration de l'autorisation (politique pour les Admins)
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("Admin", policy => policy.RequireRole("Admin"));
});

// Ajout de Swagger/OpenAPI pour la documentation de l'API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "API de Produits", Version = "v1" });
    // Configuration de Swagger pour utiliser l'authentification JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Entrez 'Bearer' [espace] puis votre token dans le champ ci-dessous.",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] {}
        }
    });
});


var app = builder.Build();

// 2. Configuration du pipeline HTTP

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Ajout du middleware de gestion des exceptions
app.UseExceptionHandler();

// Ajout des middlewares d'authentification et d'autorisation
app.UseAuthentication();
app.UseAuthorization();

// 3. Mappage des endpoints
app.MapAuthEndpoints();
app.MapProductEndpoints();


// 4. Initialisation de la base de données
// Applique les migrations et peuple la DB avec des données de test au démarrage.
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var dbContext = services.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync(); // Applique les migrations

    // Ajoute un utilisateur Admin si aucun n'existe
    if (!await dbContext.Users.AnyAsync(u => u.Role == "Admin"))
    {
        var authService = services.GetRequiredService<AuthService>();
        await authService.RegisterAsync("admin", "Admin123!", "Admin");
    }
}

app.Run();