using Stock.Application.Services.Users.Contracts;

namespace Stock.Application.Services.Users
{
    public  interface IUserService
    {
        Task <UserResponse> CreateAsync(UserRequest request);
        Task<UserResponse> UpdateAsync(long id, UserRequest request);
        Task<UserResponse> DeleteAsync(long id);
        Task<List<UserResponse>> GetAllAsync();
        Task<UserResponse> GetByIdAsync(long id);
    }
}
