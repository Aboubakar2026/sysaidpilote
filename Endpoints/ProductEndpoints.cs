using ApiProject.DTOs;
using ApiProject.Services;
using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;

namespace ApiProject.Endpoints
{
    /// <summary>
    /// Contient les endpoints pour la gestion des produits.
    /// </summary>
    public static class ProductEndpoints
    {
        public static void MapProductEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/products").RequireAuthorization(); // Sécurise tous les endpoints de ce groupe

            // GET /api/products?pageNumber=1&pageSize=10
            group.MapGet("/", async (ProductService service, int pageNumber = 1, int pageSize = 10) =>
            {
                var products = await service.GetProductsAsync(pageNumber, pageSize);
                return Results.Ok(products);
            })
            .WithTags("Products");

            // GET /api/products/{id}
            group.MapGet("/{id}", async (ProductService service, int id) =>
            {
                var product = await service.GetProductByIdAsync(id);
                return product is not null ? Results.Ok(product) : Results.NotFound();
            })
            .Produces<Ok<ProductDto>>()
            .Produces<NotFound>()
            .WithTags("Products");

            // POST /api/products
            group.MapPost("/", async (ProductService service, IValidator<CreateProductDto> validator, CreateProductDto createDto) =>
            {
                var validationResult = await validator.ValidateAsync(createDto);
                if (!validationResult.IsValid)
                {
                    return Results.ValidationProblem(validationResult.ToDictionary());
                }

                var newProduct = await service.CreateProductAsync(createDto);
                return Results.CreatedAtRoute(null, new { id = newProduct.Id }, newProduct);
            })
            .RequireAuthorization("Admin") // Seuls les Admins peuvent créer
            .Produces<CreatedAtRoute<ProductDto>>()
            .Produces<ValidationProblem>()
            .WithTags("Products");

            // PUT /api/products/{id}
            group.MapPut("/{id}", async (ProductService service, IValidator<UpdateProductDto> validator, int id, UpdateProductDto updateDto) =>
            {
                var validationResult = await validator.ValidateAsync(updateDto);
                if (!validationResult.IsValid)
                {
                    return Results.ValidationProblem(validationResult.ToDictionary());
                }

                var success = await service.UpdateProductAsync(id, updateDto);
                return success ? Results.NoContent() : Results.NotFound();
            })
            .RequireAuthorization("Admin") // Seuls les Admins peuvent mettre à jour
            .Produces<NoContent>()
            .Produces<NotFound>()
            .Produces<ValidationProblem>()
            .WithTags("Products");

            // DELETE /api/products/{id}
            group.MapDelete("/{id}", async (ProductService service, int id) =>
            {
                var success = await service.DeleteProductAsync(id);
                return success ? Results.NoContent() : Results.NotFound();
            })
            .RequireAuthorization("Admin") // Seuls les Admins peuvent supprimer
            .Produces<NoContent>()
            .Produces<NotFound>()
            .WithTags("Products");
        }
    }
}