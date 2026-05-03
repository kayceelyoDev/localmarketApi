using System;

namespace localMarket.api.Dtos.CommentDtos;

public class CommentcreationDto
{
   
    public  required string Content { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
