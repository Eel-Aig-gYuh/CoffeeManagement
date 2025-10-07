using Microsoft.EntityFrameworkCore;
using CoffeeShopManagement.Domain.Entities;
using CoffeeShopManagement.Infrastructure.Data;

namespace CoffeeShopManagement.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context; // Dependency Injection.
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Category) // Nạp thêm dữ liệu của Category để tránh Lazy Loading.
                .ToListAsync(); // trả về List<Product>
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id); // Truy vấn.
            if (product == null) throw new Exception("Product not found");
            return product;
        }

        public async Task<Product> CreateAsync(Product product)
        {
            product.CreatedAt = DateTime.UtcNow; // Khởi tạo ngày hiện tại
            _context.Products.Add(product); 
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task<Product> UpdateAsync(Product product)
        {
            var existing = await _context.Products.FindAsync(product.Id);
            if (existing == null) throw new Exception("Product not found");
            existing.Name = product.Name;
            existing.Price = product.Price;
            existing.CategoryId = product.CategoryId;
            existing.StockQuantity = product.StockQuantity;
            existing.Description = product.Description;
            existing.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null) throw new Exception("Product not found");
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}