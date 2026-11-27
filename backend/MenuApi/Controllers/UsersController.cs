using MenuApi.Extensions;
using MenuApi.Models.Requests;
using MenuApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenuApi.Controllers;

[Route("api/users")]
[ApiController]
public class UsersController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_userService.GetAll());
    }

    [HttpGet("{userId:int}")]
    public IActionResult GetById(int userId)
    {
        var user = _userService.GetById(userId);
        if (user is null) return NotFound();

        return Ok(user);
    }

    [HttpPost]
    public IActionResult Register(RegisterRequest request)
    {
        var user = _userService.Register(request);
        if (user is null) return Conflict("Ya existe una cuenta con ese email.");

        return Created($"api/users/{user.Id}", user);
    }

    [Authorize]
    [HttpGet("me")]
    public IActionResult GetMe()
    {
        var user = _userService.GetById(User.GetUserId());
        if (user is null) return NotFound();

        return Ok(user);
    }

    [Authorize]
    [HttpPut("me")]
    public IActionResult UpdateMe(UpdateUserRequest request)
    {
        var user = _userService.Update(User.GetUserId(), request);
        if (user is null) return NotFound();

        return Ok(user);
    }

    [Authorize]
    [HttpDelete("me")]
    public IActionResult DeleteMe()
    {
        if (!_userService.Delete(User.GetUserId())) return NotFound();

        return NoContent();
    }
}
