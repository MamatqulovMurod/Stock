using Stock.Application.Services.Categories.Contracts;
using Stock.Application.Services.Products.Contracts;

namespace Stock.Application.Services.Products
{
    public interface IProductService
    {
        Task <ProductResponse>CreateAsync(ProductRequest request);
        Task<ProductResponse> UpdateAsync(long id, ProductRequest request);
        Task<ProductResponse> DeleteAsync(long id);
        Task<List<ProductResponse>> GetAllAsync();
        Task<ProductResponse> GetByIdAsync(long id);
    }
}
