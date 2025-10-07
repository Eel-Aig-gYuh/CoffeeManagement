using CoffeeShopManagement.Domain.Entities;
using CoffeeShopManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CoffeeShopManagement.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;

        public CategoryRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            return await _context.Categories.ToListAsync();
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            var category = await _context.Categories
                .FirstOrDefaultAsync(c => c.Id == id);

            if (category == null) throw new Exception("Category Not Found");
            return category;
        }

        public async Task<Category> CreateAsync(Category category)
        {
            category.CreatedAt = DateTime.UtcNow;
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();
            return category;
        }

        public async Task<Category> UpdateAsync(Category category)
        {
            var existing = await _context.Categories
                .FindAsync(category.Id);

            if (existing == null) throw new Exception("Category Not Found");
            existing.Name = category.Name;
            await _context.SaveChangesAsync();
            return existing;
        }

        public async Task DeleteAsync(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null) throw new Exception("Category not found");
            if (await _context.Products.AnyAsync(p => p.CategoryId == id))
                throw new Exception("Cannot delete category with associated products");
            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
        }
    }
}