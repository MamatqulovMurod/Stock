using Microsoft.EntityFrameworkCore;
using Stock.Application.Services.Users.Contracts;
using Stock.Domain.Entities;
using Stock.Infrastructure;

namespace Stock.Application.Services.Users
{
    public class UserService(ApplicationDbContext dbContext) : IUserService
    {
        public async Task<UserResponse> CreateAsync(UserRequest request)
        {
            var user = new User
            {
                Name = request.Name,
            };
            dbContext.Users.Add(user);
            await dbContext.SaveChangesAsync();

            return new UserResponse
            {
                Id = request.Id,
                Name = request.Name,
            };
        }

        public async  Task<UserResponse> DeleteAsync(long id)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
            if(user == null)
                throw new NotImplementedException($"User with given Id {id} not found ");

            dbContext.Users.Remove(user);
            await dbContext.SaveChangesAsync();

            return new UserResponse
            {
                Id = user.Id,
                Name = user.Name,
            };
        }

        public async  Task<List<UserResponse>> GetAllAsync()
        {
            var users = await dbContext.Users.Select(x => new UserResponse
            {
                Id  = x.Id,
                Name = x.Name
            }).ToListAsync();

            return users;
        }
       
        public async  Task<UserResponse> GetByIdAsync(long id)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
            if(user == null)
                throw new NotImplementedException($"User with given Id {id} not found ");

            return new UserResponse
            {
                Id = user.Id,
                Name = user.Name
            };
        }

        public async  Task<UserResponse> UpdateAsync(long id, UserRequest request)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(x => x.Id == id);
            if(user == null)
                throw new NotImplementedException($"User with given Id {id} not found ");
            user.Name = request.Name;

            await dbContext.SaveChangesAsync();

            return new UserResponse
            {
                Id = user.Id,
                Name = user.Name,
            };
        }
       
    }
}
