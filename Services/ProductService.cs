using ApiProject.Data;
using ApiProject.DTOs;
using ApiProject.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiProject.Services
{
    /// <summary>
    /// Service gérant la logique métier pour les produits.
    /// </summary>
    public class ProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Récupère une liste paginée de produits.
        /// </summary>
        public async Task<IEnumerable<ProductDto>> GetProductsAsync(int pageNumber, int pageSize)
        {
            return await _context.Products
                .AsNoTracking()
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto { Id = p.Id, Name = p.Name, Price = p.Price })
                .ToListAsync();
        }

        /// <summary>
        /// Récupère un produit par son ID.
        /// </summary>
        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return null;
            }
            return new ProductDto { Id = product.Id, Name = product.Name, Price = product.Price };
        }

        /// <summary>
        /// Crée un nouveau produit.
        /// </summary>
        public async Task<ProductDto> CreateProductAsync(CreateProductDto createDto)
        {
            var product = new Product
            {
                Name = createDto.Name,
                Price = createDto.Price
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return new ProductDto { Id = product.Id, Name = product.Name, Price = product.Price };
        }

        /// <summary>
        /// Met à jour un produit existant.
        /// </summary>
        public async Task<bool> UpdateProductAsync(int id, UpdateProductDto updateDto)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return false;
            }

            product.Name = updateDto.Name;
            product.Price = updateDto.Price;

            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Supprime un produit.
        /// </summary>
        public async Task<bool> DeleteProductAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return false;
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}