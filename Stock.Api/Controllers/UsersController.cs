using Microsoft.AspNetCore.Mvc;
using Stock.Application.Services.Categories;
using Stock.Application.Services.Categories.Contracts;
using Stock.Application.Services.Users;
using Stock.Application.Services.Users.Contracts;

namespace Stock.API.Controllers;


[ApiController]
[Route("api/v1[controller]")]
public class UserController(IUserService userService) : ControllerBase
{

    [HttpGet]
    public async Task<IActionResult> CetAllUser()
    {
        var response = await userService.GetAllAsync();
        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetByIdUser(long id)
    {
        var response = await userService.GetByIdAsync(id);
        if (response == null)
            return NotFound();
        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] UserRequest request)
    {
        var response = await userService.CreateAsync(request);

        if (response == null)
            return BadRequest("Could not create category.");

        return Ok(response);
    }

    [HttpPut]
    public async Task<IActionResult> UpdateUser(long id, [FromBody] UserRequest request)
    {
        var response = await userService.UpdateAsync(id, request);
        if (response == null)
            return NotFound();
        return Ok(response);
    }

    [HttpDelete]
    public async Task<IActionResult> DeleteUser(long id)
    {
        var response = await userService.DeleteAsync(id);
        if (response == null) return NotFound();
        return NoContent();
    }
}
