namespace Stock.Application.Services.Products.Contracts;

public record ProductRequest
{
    public string Name { get; set; } = default!;
    public decimal Price { get; set; } = default!;
    public long CategoryId { get; set; } = default!; 
}
