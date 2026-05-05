using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Ecommerce.Application.DTOs.User;
using Ecommerce.Application.Interfaces;

namespace Ecommerce.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    // ==========================
    // GET: api/User
    // ==========================
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetAll()
    {
        var users = await _userService.GetAllAsync();
        return Ok(users);
    }

    // ==========================
    // GET: api/User/{id}
    // ==========================
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        if (user is null)
            return NotFound(new { message = "Usuario no encontrado" });

        return Ok(user);
    }

    // ==========================
    // POST: api/User
    // ==========================
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create([FromBody] CreateUserRequestDto request)
    {
        var createdUser = await _userService.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = createdUser.Id }, createdUser);
    }

    // ==========================
    // PUT: api/User/{id}
    // ==========================
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequestDto request)
    {
        var updatedUser = await _userService.UpdateAsync(id, request);

        if (updatedUser is null)
            return NotFound(new { message = "Usuario no encontrado" });

        return Ok(updatedUser);
    }

    // ==========================
    // DELETE: api/User/{id}
    // ==========================
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _userService.DeleteAsync(id);

        if (!deleted)
            return NotFound(new { message = "Usuario no encontrado" });

        return NoContent();
    }
}