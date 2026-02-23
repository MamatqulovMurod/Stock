namespace Stock.Application.Services.Categories.Contracts;

public record CategoryRequest
{
    public string Name { get; set; } = default!;
}
