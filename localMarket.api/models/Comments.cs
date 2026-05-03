using System;

namespace localMarket.api.models;

public class Comments
{
    public int Id { get; set; }
    public required string Content { get; set; }
    public required string UserId { get; set; }
    public required int PostId { get; set; }
    public DateTime CreatedAt { get; set; }

    public ApplicationUser? User { get; set; }
    public Posts? Post { get; set; }
}
