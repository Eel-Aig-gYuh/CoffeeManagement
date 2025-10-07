using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using CoffeeShopManagement.Application.Services;
using CoffeeShopManagement.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CoffeeShopManagement.Api
{
    public static class CategoryEndpoints
    {
        public static void MapCategoryEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/api/categories").WithTags("Categories");

            // Lấy toàn bộ danh sách.
            group.MapGet("/", async ([FromServices] ICategoryService service) =>
                Results.Ok(await service.GetAllAsync()));


            // Lấy 1 category theo id.
            group.MapGet("/{id}", async (int id, [FromServices] ICategoryService service) =>
            {
                try
                {
                    var category = await service.GetByIdAsync(id);
                    return Results.Ok(category);
                }
                catch (Exception ex)
                {
                    return Results.NotFound(ex.Message);
                }
            });

            // tạo category
            group.MapPost("/", async (CategoryDto dto, [FromServices] ICategoryService service) =>
            {
                try
                {
                    var created = await service.CreateAsync(dto);
                    return Results.Created($"/api/categories/{created.Id}", created);
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            });

            // cập nhật category
            group.MapPut("/{id}", async (int id, CategoryDto dto, [FromServices] ICategoryService service) =>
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

            // xóa category
            group.MapDelete("/{id}", async (int id, [FromServices] ICategoryService service) =>
            {
                try
                {
                    await service.DeleteAsync(id);
                    return Results.NoContent();
                }
                catch (Exception ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            });
        }
    }
}