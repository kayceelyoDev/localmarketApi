using System;
using System.ComponentModel.DataAnnotations;

namespace localMarket.api.Dtos.PostDtos;

public class PostCreationDto
{
    [Required]
    public required string Title { get; set; }
    [Required]
    public required string Description { get; set; }
    [Required]
    public required decimal Price { get; set; }
    [Required]
    public required string Condition { get; set; }
    [Required]
    public required string Location { get; set; }
    [Required]
    public required string Category { get; set; }
    [Required]
    public required string Status { get; set; } = "onSale";
    public  string ImageUrl { get; set; } = string.Empty;
}
