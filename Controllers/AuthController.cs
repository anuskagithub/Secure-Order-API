using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using SecureOrderAPI.Models;
using SecureOrderAPI.DTOs;
using SecureOrderAPI.Services;


namespace SecureOrderAPI.Controllers;


[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IJwtService _jwtService;


    public AuthController(UserManager<ApplicationUser> userManager, IJwtService jwtService)
    {
        _userManager = userManager;
        _jwtService = jwtService;
    }


    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest req)
    {
        var user = new ApplicationUser { UserName = req.UserName, Email = req.Email };
        var result = await _userManager.CreateAsync(user, req.Password);
        if (!result.Succeeded)
        {
            return BadRequest(result.Errors.Select(e => e.Description));
        }


        var token = _jwtService.GenerateToken(user);
        return Ok(new AuthResponse(token, DateTime.UtcNow.AddMinutes(60)));
    }


    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest req)
    {
        ApplicationUser? user = null;


        if (req.UserNameOrEmail.Contains('@'))
        {
            user = await _userManager.FindByEmailAsync(req.UserNameOrEmail);
        }
        else
        {
            user = await _userManager.FindByNameAsync(req.UserNameOrEmail);
        }


        if (user == null)
            return Unauthorized("Invalid credentials");


        var valid = await _userManager.CheckPasswordAsync(user, req.Password);
        if (!valid)
            return Unauthorized("Invalid credentials");


        var token = _jwtService.GenerateToken(user);
        return Ok(new AuthResponse(token, DateTime.UtcNow.AddMinutes(60)));
    }
}