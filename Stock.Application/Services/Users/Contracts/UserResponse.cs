using Stock.Domain.Entities;

namespace Stock.Application.Services.Users.Contracts
{
    public record UserResponse
    {
        public long Id { get; set; }
        public string Name { get; set; } = default!;
        public List<User> User { get; set; } = default!;
    }
}
