using Stock.Application.Services.Users.Contracts;

namespace Stock.Application.Services.Users
{
    public  interface IUserService
    {
        Task AddAcync(UserRequest request);
        Task UpdateAsync(long id, UserRequest request);
        Task DeleteAsync(long id);
        Task<List<UserResponse>> GetAllAsync();
        Task<UserResponse> GetByIdAsync(long id);
    }
}
