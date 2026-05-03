using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using localMarket.api.Dtos.AuthDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace localMarket.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserManager<models.ApplicationUser> _userManager;
    private readonly IConfiguration _config;

    public AuthController(UserManager<models.ApplicationUser> userManager, IConfiguration config)
    {
        _userManager = userManager;
        _config = config;
    }

    // Implement registration and login endpoints here

    //registration endpoint
    [HttpPost("register")]
public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
{
   var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
    if (existingUser != null)
    {
        return BadRequest("Email is already in use.");
    }

    var user = new models.ApplicationUser
    {
        UserName = registerDto.Email,
        Email = registerDto.Email,
        FullName = registerDto.FullName
    };

    var result = await _userManager.CreateAsync(user, registerDto.Password);
    if (!result.Succeeded)
    {
        return BadRequest(result.Errors);
    }

    return Ok("User registered successfully.");
}

[HttpPost("login")]
public async Task<IActionResult> Login([FromBody] LoginRequestDto loginDto)
{
    var user = await _userManager.FindByEmailAsync(loginDto.Email);
    if (user == null)
    {
        return BadRequest("Invalid email or password.");
    }

    var isPasswordValid = await _userManager.CheckPasswordAsync(user, loginDto.Password);
    if (!isPasswordValid)
    {
        return BadRequest("Invalid email or password.");
    }

    var token = GenerateJwtToken(user);
    return Ok(new { Message = "Login successful.", Token = token });
}

private string GenerateJwtToken(models.ApplicationUser user)
{
    var claims = new[]
    {
        new Claim(JwtRegisteredClaimNames.Sub, user.Id),
            new Claim(JwtRegisteredClaimNames.Email, user.Email!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new Claim("FullName", user.FullName) // Custom claim!
    };

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]));
    var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: _config["Jwt:Issuer"],
        audience: _config["Jwt:Audience"],
        claims: claims,
        expires: DateTime.Now.AddDays(7),
        signingCredentials: creds
    );

    return new JwtSecurityTokenHandler().WriteToken(token);
}

[HttpPost("logout")]
[Authorize]
public IActionResult Logout()
{
    
    
    return Ok("Logout successful. Please delete your token on the client side.");
}


}