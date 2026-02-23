namespace Stock.Application.Services.Categories.Contracts;

public record CategoryResponse
{
    public long Id { get; set; }
    public string Name { get; set; } = default!;
}
