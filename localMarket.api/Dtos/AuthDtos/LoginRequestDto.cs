using System;
using System.ComponentModel.DataAnnotations;

namespace localMarket.api.Dtos.AuthDtos;

public class LoginRequestDto
{
    [Required]
    [EmailAddress]
    public required string Email { get; set; }
    [Required]
    public required string Password { get; set; }
}
