using System.Threading.Tasks;
using CoffeeShopManagement.Application.DTOs;
using CoffeeShopManagement.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShopManagement.Api
{
    public static class ProductEndpoints
    {
        public static void MapProductEndpoints(this WebApplication app)
        {
            // WithTags: thường để đặt nhãn cho nhóm, thường phục vụ trong Swagger.

            var group = app.MapGroup("/api/products").WithTags("Products");

            // Nhúng RAG
            group.MapGet("/search", async (IProductService service, string query, int page = 1, int pageSize = 10) =>
            {
                if (string.IsNullOrEmpty(query))
                    return Results.BadRequest("Query is required");
                var result = await service.SearchRAGAsync(query, page, pageSize);
                return Results.Ok(result);
            });

            group.MapPost("/index-rag", async (IProductService service) =>
            {
                await service.IndexProductsForRAGAsync();
                return Results.Ok("Products indexed for RAG");
            });

            group.MapGet("/check-index", async (IProductService service) =>
            {
                var isSynced = await service.AreAllProductsIndexedAsync();
                return Results.Ok(new { IsSynced = isSynced });
            });

            group.MapPost("/chat", async (IProductService service, string query) =>
            {
                if (string.IsNullOrEmpty(query))
                    return Results.BadRequest("Query is required");
                var result = await service.ChatAsync(query);
                return Results.Ok(result);
            });

            // Lấy toàn bộ danh sách.
            group.MapGet("/", async ([FromServices] IProductService service, HttpContext context) =>
            {
                var query = context.Request.Query;

                int page = int.TryParse(query["page"], out int p) ? p : 1;
                int pageSize = int.TryParse(query["pageSize"], out int ps) ? ps : 10;

                var filters = query
                    .Where(q => q.Key.StartsWith("filters[") && q.Key.EndsWith("]"))
                    .ToDictionary(
                        q => q.Key.Substring(8, q.Key.Length - 9), // Lấy key trong filters[key]
                        q => q.Value.ToString()
                    );

                var result = await service.GetPagedAsync(page, pageSize, filters.Count > 0 ? filters : null);
                return Results.Ok(result);
            });

            // Lấy 1 product theo id.
            group.MapGet("/{id}", async (int id, [FromServices] IProductService service) =>
            {
                try
                {
                    var product = await service.GetByIdAsync(id);
                    return Results.Ok(product);
                }
                catch (Exception ex)
                {
                    return Results.NotFound(ex.Message);
                }
            });

            // Tạo product
            // .Created(uri, value);
            group.MapPost("/", async (ProductDto dto,[FromServices] IProductService service) =>
            {
                try
                {
                    var created = await service.CreateAsync(dto);
                    return Results.Created($"/api/products/{created.Id}", created);
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            });

            // Cập nhật product
            group.MapPut("/{id}", async (int id, ProductDto dto, [FromServices] IProductService service) =>
            {
                try
                {
                    var updated = await service.UpdateAsync(id, dto);
                    return Results.Ok(updated);
                }
                catch (Exception ex)
                {
                    return Results.NotFound(ex.Message);
                }
            });

            // Xóa product
            group.MapDelete("/{id}", async (int id, [FromServices] IProductService service) =>
            {
                try
                {
                    await service.DeleteAsync(id);
                    return Results.NoContent();
                }
                catch (Exception ex)
                {
                    return Results.NotFound(ex.Message);
                }
            });
        }
    }
}