using CoffeeShopManagement.Application.DTOs;
using CoffeeShopManagement.Domain.Entities;
using CoffeeShopManagement.Infrastructure.Repositories;

namespace CoffeeShopManagement.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _repository;

        public CategoryService(ICategoryRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories = await _repository.GetAllAsync();
            return categories.Select(c => new CategoryDto
            {
                Id = c.Id,
                Name = c.Name
            });
        }

        public async Task<CategoryDto> GetByIdAsync(int id)
        {
            var category = await _repository.GetByIdAsync(id);
            return new CategoryDto
            {
                Id = category.Id,
                Name = category.Name
            };
        }

        public async Task<CategoryDto> CreateAsync(CategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name
            };
            var created = await _repository.CreateAsync(category);
            return new CategoryDto
            {
                Id = created.Id,
                Name = created.Name
            };
        }

        public async Task<CategoryDto> UpdateAsync(int id, CategoryDto dto)
        {
            var category = new Category
            {
                Id = id,
                Name = dto.Name
            };
            var updated = await _repository.UpdateAsync(category);
            return new CategoryDto
            {
                Id = updated.Id,
                Name = updated.Name
            };
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}