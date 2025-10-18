using Microsoft.EntityFrameworkCore;
using UESAN.Ecommerce.CORE.Core.Entities;
using UESAN.Ecommerce.CORE.Core.Interfaces;
using UESAN.Ecommerce.CORE.Infrastructure.Data;

namespace UESAN.Ecommerce.CORE.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly StoreDbContext _context;

        public ProductRepository(StoreDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            // Incluir la entidad Category para que la propiedad de navegación venga poblada
            return await _context.Product
                .Include(p => p.Category)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Product?> GetProductById(int id)
        {
            // Usar Include + FirstOrDefaultAsync en lugar de FindAsync para poder incluir relaciones
            return await _context.Product
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<int> InsertProduct(Product product)
        {
            await _context.Product.AddAsync(product);
            await _context.SaveChangesAsync();
            return product.Id;
        }

        public async Task UpdateProduct(Product product)
        {
            var productExist = await _context.Product.FindAsync(product.Id);
            if (productExist != null)
            {
                productExist.Description = product.Description;
                productExist.ImageUrl = product.ImageUrl;
                productExist.Price = product.Price;
                productExist.Stock = product.Stock;
                productExist.Discount = product.Discount;
                productExist.CategoryId = product.CategoryId;
                productExist.IsActive = product.IsActive;

                await _context.SaveChangesAsync();
            }
        }

        public async Task DeleteProduct(int id)
        {
            var product = await _context.Product.FindAsync(id);
            if (product != null)
            {
                _context.Product.Remove(product);
                await _context.SaveChangesAsync();
            }
        }
    }
}
