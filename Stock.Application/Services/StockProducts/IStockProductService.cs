using Stock.Application.Services.StockProducts.Contracts;

namespace Stock.Application.Services.StockProducts
{
    public interface IStockProductService
    {
        Task AddAsync(StockProductRequest request);
        Task UpdateAsync(long id, StockProductRequest request);
        Task DeleteAsync(long id);
        Task<List<StockProductResponse>> GetAllAsync();
        Task<StockProductResponse> GetByIdAsync(long id);

            
    }
}
