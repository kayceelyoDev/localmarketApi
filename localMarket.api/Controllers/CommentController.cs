using System.Security.Claims;
using localMarket.api.Dtos.CommentDtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace localMarket.api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]

    public class CommentController : ControllerBase
    {
        private readonly Data.ApplicationDbContext _context;
        public CommentController(Data.ApplicationDbContext context)
        {
            _context = context;
        }
        

        [HttpPost("post/{postId}/comments")]
        public async Task<IActionResult> CreateComment([FromBody, FromRoute] CommentcreationDto commentcreationDto, int postId)
        {
            var post = await _context.Posts.FindAsync(postId);
            if (post == null) return NotFound("Post not found.");

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var comment = new models.Comments
            {
                PostId = postId,
                UserId = userId,
                Content = commentcreationDto.Content,
                CreatedAt = commentcreationDto.CreatedAt
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Comment created successfully", commentId = comment.Id });
        }
    }
}
