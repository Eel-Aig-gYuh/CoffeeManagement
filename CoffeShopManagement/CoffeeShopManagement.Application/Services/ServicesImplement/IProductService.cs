using CoffeeShopManagement.Application.DTOs;

namespace CoffeeShopManagement.Application.Services
{
    public interface IProductService
    {
        // Task<IEnumerable<ProductDto>> GetAllAsync();
        Task<PagedResult<ProductDto>> GetPagedAsync(int page, int pageSize, Dictionary<string, string>? filters = null);
        Task<ProductDto> GetByIdAsync(int id);
        Task<ProductDto> CreateAsync(ProductDto dto);
        Task<ProductDto> UpdateAsync(int id, ProductDto dto);
        Task DeleteAsync(int id);

        // Nhúng RAG
        Task IndexProductsForRAGAsync(); // Thêm để lập chỉ mục sản phẩm
        Task<bool> AreAllProductsIndexedAsync();
        Task<PagedResult<ProductDto>> SearchRAGAsync(string query, int page, int pageSize); // Thêm tìm kiếm RAG
        Task<ChatResponse> ChatAsync(string query);
    }

    public class ChatResponse
    {
        public string Answer { get; set; } = string.Empty;
        public List<int> ProductIds { get; set; } = new List<int>();
    }
}