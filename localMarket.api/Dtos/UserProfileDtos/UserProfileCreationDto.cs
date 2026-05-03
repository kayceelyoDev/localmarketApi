using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace localMarket.api.Dtos.UserProfileDtos;

public class UserProfileCreationDto
{
    [Required]
    [MinLength(5, ErrorMessage = "Address must be at least 5 characters long.")]
    public required string address { get; set; }
    [Required]
    public required string city { get; set; }
    [Required]
    public required string region { get; set; }
  
    [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5.")]
    public double rating { get; set; } = 0.0;

    [DefaultValue("active")]
    public string status { get; set; } = "active";
}
