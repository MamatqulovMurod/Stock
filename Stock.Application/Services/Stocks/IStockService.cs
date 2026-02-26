using Stock.Application.Services.Stocks.Contracts;

namespace Stock.Application.Services.Stocks
{
    public interface IStockService
    {
        Task<StockResponse> CreateAsync(StockRequest request);
        Task<StockResponse> UpdateAsync(long id, StockRequest request);
        Task<StockResponse> DeleteAsync(long id);
        Task<StockResponse> GetAllAsync();
        Task<StockResponse> GetByIdAsync(long id);
    }
}
