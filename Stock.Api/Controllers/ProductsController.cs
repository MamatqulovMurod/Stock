using Microsoft.AspNetCore.Mvc;
using Stock.Application.Services;
using Stock.Application.Services.Categories;
using Stock.Application.Services.Categories.Contracts;
using Stock.Application.Services.Products;
using Stock.Application.Services.Products.Contracts;

namespace Stock.API.Controllers;


[ApiController]
[Route("api/v1[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> CetAllProduct()
    {
        var response = await productService.GetAllAsync();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdProduct(long id)
    {
        var response = await productService.GetByIdAsync(id);
        if (response == null)
            return NotFound();
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] ProductRequest request)
    {
        var response = await productService.CreateAsync(request);

        if (response == null)
            return BadRequest("Could not create category.");

        return Ok(response);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProduct(long id, [FromBody] ProductRequest request)
    {
        var response = await productService.UpdateAsync(id, request);
        if (response == null)
            return NotFound();
        return Ok(response);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteProduct(long id)
    {
        var response = await productService.DeleteAsync(id);
        if (response == null) return NotFound();
        return NoContent();
    }
}
