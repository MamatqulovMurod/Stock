using Stock.Application.Services.Categories.Contracts;
using Stock.Application.Services.Products.Contracts;

namespace Stock.Application.Services.Products
{
    public interface IProductService
    {
        Task AddAsync(ProductRequest request);
        Task UpdateAsync(long id, ProductRequest request);
        Task DeleteAsync(long id);
        Task<List<ProductResponse>> GetAllAsync();
        Task<ProductResponse> GetByIdAsync(long id);
    }
}
