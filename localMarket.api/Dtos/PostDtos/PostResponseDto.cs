public class PostResponseDto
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

    // This is the "Flow Fixer"
    public List<CommentResponseDto> Comments { get; set; } = new();
}
public class CommentResponseDto
{
    public int Id { get; set; }
    public string Content { get; set; } = string.Empty;
    public string Fullname { get; set; } = string.Empty; 
    public DateTime CreatedAt { get; set; }
}