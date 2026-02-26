//using Stock.Application.Services.Stocks.Contracts;
//using Stock.Application.Services.Users.Contracts;
//using Stock.Domain.Entities;
//using Stock.Infrastructure;

//namespace Stock.Application.Services.Stocks
//{
//    public class StockService(ApplicationDbContext dbContext) : IStockService
//    {
//        //public async Task<StockResponse> CreateAsync(StockRequest request)
//        //{
//        //    var stock =  new 
//        //    {
//        //        Name = request.Name,
//        //    };
           
//        //    dbContext.Stocks.Add(stock);
//        //    await dbContext.SaveChangesAsync();

//        //    return new StockResponse
//        //    {
//        //        Name = request.Name,
//        //    };
//        //}

//        public Task<StockResponse> DeleteAsync(long id)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<StockResponse> GetAllAsync()
//        {
//            throw new NotImplementedException();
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
