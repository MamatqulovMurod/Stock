using Stock.Application.Services.Categories.Contracts;

namespace Stock.Application.Services.Categories;

public interface ICategoryService
{
    Task <CategoryResponse> CreateAsync(CategoryRequest request);
    Task <CategoryResponse> UpdateAsync(long id, CategoryRequest request);
    Task<CategoryResponse> DeleteAsync(long id );
    Task<List<CategoryResponse>> GetAllAsync();
    Task<CategoryResponse> GetByIdAsync(long id);
}
