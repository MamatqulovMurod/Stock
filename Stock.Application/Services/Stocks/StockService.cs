//using Stock.Application.Services.Stocks.Contracts;
//using Stock.Infrastructure;
//using Microsoft.EntityFrameworkCore;

//namespace Stock.Application.Services.Stocks
//{
//    public class StockService(ApplicationDbContext dbContext) : IStockService
//    {
//        public async Task<StockResponse> CreateAsync(StockRequest request)
//        {
//            var stock = new Stock
//            {
//                Name = request.Name,
//                TotalCount = request.TotalCount,
//            };

//            dbContext.Stocks.Add(stock);
//            await dbContext.SaveChangesAsync();

//            return new StockResponse
//            {
//                Name = request.Name,
//                TotalCount = request.TotalCount,
//            };
//        }

//        public async Task<StockResponse> DeleteAsync(long id)

//        {
//            var stock = await dbContext.Stocks.FirstOrDefaultAsync(s => s.Id == id);
//            if(stock == null)
//              throw new NotImplementedException($"Stock not found with given {id} Id ");

//            dbContext.Stocks.Remove(stock);
//            await dbContext.SaveChangesAsync();

//            return new StockResponse
//            {
//                Name = stock.Name,
//                TotalCount = stock.TotalCount,
//            };
//        }

//        public async Task<StockResponse> GetAllAsync()
//        {
//            var stocks = await dbContext.Stocks.Select(s => new StockResponse
//            {
//                Name = s.Name,
//                TotalCount = s.TotalCount,
//            }).ToListAsync();

//            return stocks;
//        }

//        public Task<StockResponse> GetByIdAsync(long id)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<StockResponse> UpdateAsync(long id, StockRequest request)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}
