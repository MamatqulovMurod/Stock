using Microsoft.EntityFrameworkCore;
using Stock.Application.Services.Categories.Contracts;
using Stock.Domain.Entities;
using Stock.Infrastructure;
using System.Net.WebSockets;

namespace Stock.Application.Services.Categories;

public class CategoryService(ApplicationDbContext dbContext) : ICategoryService
{
    public async Task<CategoryResponse> CreateAsync(CategoryRequest request)
    {
        var category = new Category
        {   
            Name = request.Name,
        };
        dbContext.Categories.Add(category);
        await dbContext.SaveChangesAsync();

        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
        };
    }

    public  async Task<CategoryResponse> DeleteAsync(long id)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category == null)
            throw new Exception($"Category not found with given Id {id} ");

        dbContext.Categories.Remove(category);
        await dbContext.SaveChangesAsync();

        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
        };
    }

    public async Task<List<CategoryResponse>> GetAllAsync()
    {
        var categories = await dbContext.Categories.Select(c => new CategoryResponse
        {
            Id = c.Id,
            Name = c.Name
        }).ToListAsync();

        return categories;

    }

    public async  Task<CategoryResponse> GetByIdAsync(long id)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if(category == null)
            throw new Exception($"Category not found with given Id {id} ");

        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name
        };

    }

    public  async Task<CategoryResponse> UpdateAsync(long id, CategoryRequest request)
    {
        var category = await dbContext.Categories.FirstOrDefaultAsync(c => c.Id == id);
        if (category == null)
            throw new Exception($"Category not found with given Id {id} ");
          category.Name = request.Name;

        await dbContext.SaveChangesAsync();

        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
        };
    }
}
