using System;
using System.Text.Json.Serialization;

namespace localMarket.api.models;

public class Posts
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public required string Category { get; set; }
    public required decimal Price { get; set; }
    public required string Location { get; set; }
    public required string UserId { get; set; }
    public required string Condition { get; set; }
    public required string ImageUrl { get; set; }
    public required string Status { get; set; }
    public DateTime CreatedAt { get; set; }

    [JsonIgnore]
    public ApplicationUser? User { get; set; }
    public ICollection<Comments> Comments { get; set; } = new List<Comments>();
}
