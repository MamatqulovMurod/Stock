namespace Stock.Application.Services.Users.Contracts
{
    public record UserRequest
    {
        public long Id { get; set; } = default;
        public string Name { get; set; } = default!;
    }
}
