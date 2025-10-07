using System.Net.Http.Json;
using CoffeeShopManagement.Application.DTOs;
using CoffeeShopManagement.Domain.Entities;
using CoffeeShopManagement.Infrastructure.Repositories;

namespace CoffeeShopManagement.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repository;
        private readonly HttpClient _httpClient;

        public ProductService(IProductRepository repository, IHttpClientFactory httpClientFactory)
        {
            _repository = repository;
            _httpClient = httpClientFactory.CreateClient("RAG");
        }


        public async Task<PagedResult<ProductDto>> GetPagedAsync(int page, int pageSize, Dictionary<string, string>? filters = null)
        {
            var query = await _repository.GetAllAsync();

            // Lọc động dựa trên filters
            if (filters != null)
            {
                foreach (var filter in filters)
                {
                    switch (filter.Key.ToLower())
                    {
                        case "name":
                            query = query.Where(p => p.Name.Contains(filter.Value, StringComparison.OrdinalIgnoreCase)).ToList();
                            break;
                        case "categoryid":
                            if (int.TryParse(filter.Value, out int categoryId))
                                query = query.Where(p => p.CategoryId == categoryId).ToList();
                            break;
                        case "description":
                            query = query.Where(p => p.Description != null && p.Description.Contains(filter.Value, StringComparison.OrdinalIgnoreCase)).ToList();
                            break;
                            // Thêm case cho các trường khác nếu cần (như price, stockQuantity)
                    }
                }
            }

            // Tính tổng số bản ghi
            var totalCount = query.Count();

            // Phân trang
            var items = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category?.Name ?? string.Empty,
                    StockQuantity = p.StockQuantity,
                    Description = p.Description
                })
                .ToList();

            return new PagedResult<ProductDto>
            {
                Items = items,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ProductDto> GetByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            return new ProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.Name ?? string.Empty,
                StockQuantity = product.StockQuantity,
                Description = product.Description
            };
        }

        public async Task<ProductDto> CreateAsync(ProductDto dto)
        {
            var product = new Product
            {
                Name = dto.Name,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                StockQuantity = dto.StockQuantity,
                Description = dto.Description
            };

            var created = await _repository.CreateAsync(product);
            return new ProductDto
            {
                Id = created.Id,
                Name = created.Name,
                Price = created.Price,
                CategoryId = created.CategoryId,
                CategoryName = created.Category?.Name ?? string.Empty,
                StockQuantity = created.StockQuantity,
                Description = created.Description
            };
        }

        public async Task<ProductDto> UpdateAsync(int id, ProductDto dto)
        {
            var product = new Product
            {
                Id = id,
                Name = dto.Name,
                Price = dto.Price,
                CategoryId = dto.CategoryId,
                StockQuantity = dto.StockQuantity,
                Description = dto.Description

            };
            var updated = await _repository.UpdateAsync(product);
            return new ProductDto
            {
                Id = updated.Id,
                Name = updated.Name,
                Price = updated.Price,
                CategoryId = updated.CategoryId,
                CategoryName = updated.Category?.Name ?? string.Empty,
                StockQuantity = updated.StockQuantity,
                Description = updated.Description
            };
        }


        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        // Nhúng RAG
        public async Task IndexProductsForRAGAsync()
        {
            var products = await _repository.GetAllAsync();
            var ragProducts = products.Select(p => new
            {
                id = p.Id,
                name = p.Name,
                description = p.Description ?? "",
                price = p.Price,
                category = p.Category.Name
            }).ToList();
            Console.WriteLine($"Indexing {ragProducts.Count} products to Chroma");
            var response = await _httpClient.PostAsJsonAsync("/index", ragProducts);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Failed to index: {error}");
                throw new Exception($"Failed to index products: {error}");
            }
            Console.WriteLine("Indexing completed successfully");
        }

        public async Task<bool> AreAllProductsIndexedAsync()
        {
            var products = await _repository.GetAllAsync();
            var response = await _httpClient.GetAsync("/indexed-ids");
            response.EnsureSuccessStatusCode();
            var indexedIds = await response.Content.ReadFromJsonAsync<IndexedIdsResponse>();
            if (indexedIds == null || indexedIds.Ids == null) return false;

            var mysqlIds = products.Select(p => p.Id.ToString()).ToHashSet();
            var chromaIds = new HashSet<string>(indexedIds.Ids);
            return mysqlIds.SetEquals(chromaIds);
        }

        public async Task<PagedResult<ProductDto>> SearchRAGAsync(string query, int page, int pageSize)
        {
            if (page < 1 || pageSize < 1)
                throw new ArgumentException("Page and pageSize must be positive");

            if (!await AreAllProductsIndexedAsync())
            {
                Console.WriteLine("Products not fully indexed, reindexing...");
                await IndexProductsForRAGAsync();
            }

            var response = await _httpClient.PostAsJsonAsync("/search", new { query, top_k = 100 });
            response.EnsureSuccessStatusCode();
            var result = await response.Content.ReadFromJsonAsync<RAGSearchResult>();
            if (result == null || result.Ids == null) return new PagedResult<ProductDto>();

            var ids = result.Ids.Select(id => int.Parse(id)).ToList();
            var products = await _repository.GetAllAsync();
            var filtered = products
                .Where(p => ids.Contains(p.Id))
                .OrderBy(p => ids.IndexOf(p.Id))
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new ProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Price = p.Price,
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category?.Name ?? string.Empty,
                    StockQuantity = p.StockQuantity,
                    Description = p.Description
                })
                .ToList();

            return new PagedResult<ProductDto>
            {
                Items = filtered,
                TotalCount = ids.Count,
                Page = page,
                PageSize = pageSize
            };
        }

        public async Task<ChatResponse> ChatAsync(string query)
        {
            if (string.IsNullOrEmpty(query))
                throw new ArgumentException("Query is required");

            if (!await AreAllProductsIndexedAsync())
            {
                Console.WriteLine("Products not fully indexed, reindexing...");
                await IndexProductsForRAGAsync();
            }

            var response = await _httpClient.PostAsJsonAsync("/chat", new { query, top_k = 5 });
            response.EnsureSuccessStatusCode();
            var chatResult = await response.Content.ReadFromJsonAsync<ChatResult>();
            if (chatResult == null) throw new Exception("Chat response is null");

            return new ChatResponse
            {
                Answer = chatResult.Answer,
                ProductIds = chatResult.ProductIds.Select(id => int.Parse(id)).ToList()
            };
        }

        private class RAGSearchResult
        {
            public List<string> Ids { get; set; } = new List<string>();
            public List<float> Distances { get; set; } = new List<float>();
        }

        private class IndexedIdsResponse
        {
            public List<string> Ids { get; set; } = new List<string>();
        }

        private class ChatResult
        {
            public string Answer { get; set; } = string.Empty;
            public List<string> ProductIds { get; set; } = new List<string>();
        }
    }
}