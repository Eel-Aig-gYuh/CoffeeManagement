using CoffeeShopManagement.Domain.Entities;

namespace CoffeeShopManagement.Infrastructure.Repositories
{
    public interface IProductRepository
    {
        // Task tương ứng với một công việc bất đồng bộ

        // Phân biết Task và Task<T>
        // Task: phương thức không trả về kết quả.
        // Task<T>: phương thức trả về kết quả kiểu <T>.

        // IEnumerable<T>: đại diện cho một tập hợp (collection các phần tử kiểu <T>)
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int id);
        Task<Product> CreateAsync(Product product);
        Task<Product> UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}