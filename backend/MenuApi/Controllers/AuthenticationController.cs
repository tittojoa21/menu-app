using MenuApi.Models.Requests;
using MenuApi.Models.Responses;
using MenuApi.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MenuApi.Controllers;

[Route("api/authentication")]
[ApiController]
public class AuthenticationController(IUserService userService) : ControllerBase
{
    private readonly IUserService _userService = userService;

    [HttpPost("login")]
    public IActionResult Login(LoginRequest request)
    {
        var token = _userService.Login(request);
        if (token is null) return Unauthorized("Email o contraseña incorrectos.");

        return Ok(new LoginResponse { Token = token });
    }
}
