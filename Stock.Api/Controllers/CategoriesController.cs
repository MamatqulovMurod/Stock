using Microsoft.AspNetCore.Mvc;
using Stock.Application.Services.Categories;
using Stock.Application.Services.Categories.Contracts;

namespace Stock.API.Controllers;


[ApiController]
[Route("api/v1[controller]")]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> CetAllCategory()
    {
        var response = await categoryService.GetAllAsync();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdCategory(long id)
    {
        var response = await categoryService.GetByIdAsync(id);
        if (response == null)
            return NotFound();
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory([FromBody] CategoryRequest request)
    {
        var response = await categoryService.CreateAsync(request);

        if (response == null)
            return BadRequest("Could not create category.");

        return Ok(response);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateCategory(long id, [FromBody] CategoryRequest request)
    {
        var response = await categoryService.UpdateAsync(id, request);
        if (response == null)
            return NotFound();
        return Ok(response);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteCategory(long id)
    {
        var  response = await categoryService.DeleteAsync(id);
        if (response == null) return NotFound();
        return NoContent();
    } 
}
