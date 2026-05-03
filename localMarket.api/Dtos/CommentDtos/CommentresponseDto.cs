using System;

namespace localMarket.api.Dtos.CommentDtos;

public class CommentresponseDto
{
    public int Id { get; set; }
    public int PostId { get; set; }
    public required string UserId { get; set; }
    public required string Content { get; set; }
    public DateTime CreatedAt { get; set; }
}
