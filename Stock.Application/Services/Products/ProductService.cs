using Microsoft.EntityFrameworkCore;
using Stock.Application.Services.Categories.Contracts;
using Stock.Application.Services.Products;
using Stock.Application.Services.Products.Contracts;
using Stock.Domain.Entities;
using Stock.Infrastructure;
using System.Reflection.Metadata.Ecma335;

namespace Stock.Application.Services
{
    public class ProductService(ApplicationDbContext dbContext) : IProductService
    {
        public async  Task<ProductResponse> CreateAsync(ProductRequest request)
        {
            var product = new Product
            {   
                Name = request.Name,
                Price = request.Price,
                CategoryId = request.CategoryId,
            };
            dbContext.Products.Add(product);
            await dbContext.SaveChangesAsync();

            return new ProductResponse
            {
                Name = request.Name,
                Price = request.Price,
                CategoryId = request.CategoryId,
            };

        }

        public async Task<ProductResponse> DeleteAsync(long id)
        {
            var product = await dbContext.Products.FirstOrDefaultAsync(c => c.Id == id);
            if (product == null)
            throw new NotImplementedException($"Product not found with given Id {id} ");

            dbContext.Products.Remove(product);
            await dbContext.SaveChangesAsync();

            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
            };
        }

        public async Task<List<ProductResponse>> GetAllAsync()
        {
            var products = await dbContext.Products.Select(c => new ProductResponse
            {
                Id = c.Id,
                Name = c.Name,
            }).ToListAsync();

            return products;
        }

        public async Task<ProductResponse> GetByIdAsync(long id)
        {
            var products = await dbContext.Products.FirstOrDefaultAsync(c => c.Id == id);
            if(products == null)
            throw new NotImplementedException($"Product not found with given Id {id} ");

            return new ProductResponse
            {
                Id = products.Id,
                Name = products.Name,

            };

        }
        public async Task<ProductResponse> UpdateAsync(long id, ProductRequest request)
        {
            var products = await dbContext.Products.FirstOrDefaultAsync(c => c.Id == id);
            if(products == null)
            throw new NotImplementedException($"Product not found with given Id {id} ");
            products.Name = request.Name;

            await dbContext.SaveChangesAsync();

            return new ProductResponse
            {
                Id = products.Id,
                Name = products.Name,
            };
        }

        
    }
}
