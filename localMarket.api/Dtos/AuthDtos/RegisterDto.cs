using System;
using System.ComponentModel.DataAnnotations;

namespace localMarket.api.Dtos.AuthDtos;

public class RegisterDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public required string FullName { get; set; }
    [Required]
    [EmailAddress]
    public required string Email { get; set; }
    [Required]
    [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
    public required string Password { get; set; }
}
