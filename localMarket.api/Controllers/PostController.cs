using System.Security.Claims;
using localMarket.api.Dtos.PostDtos;
using localMarket.api.models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace localMarket.api.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly Data.ApplicationDbContext _context;
        public PostController(Data.ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyPosts()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var posts = await _context.Posts.Where(p => p.UserId == userId).ToListAsync();
            if (posts == null || posts.Count == 0) return NotFound("No posts found for this user.");

            var response = posts.Select(p => new
            {
                Id = p.Id,
                Title = p.Title,
                Description = p.Description,
                Category = p.Category,
                Price = p.Price,
                Location = p.Location,
                Condition = p.Condition,
                ImageUrl = p.ImageUrl,
                Status = p.Status,
                CreatedAt = p.CreatedAt
            });

            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost([FromBody] PostCreationDto postCreationDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var post = new Posts
            {
                UserId = userId,
                Title = postCreationDto.Title,
                Description = postCreationDto.Description,
                Category = postCreationDto.Category,
                Price = postCreationDto.Price,
                Location = postCreationDto.Location,
                Condition = postCreationDto.Condition,
                ImageUrl = postCreationDto.ImageUrl,
                Status = postCreationDto.Status,
                CreatedAt = DateTime.UtcNow
            };

            _context.Posts.Add(post);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMyPosts), new { id = post.Id }, post);
        }

        //fetch single post by id
        [HttpGet("{id}")]
        public async Task<IActionResult> GetPost(int id)
        {
            var post = await _context.Posts
                .Include(p => p.Comments)
                    .ThenInclude(c => c.User) // We need the user to get their FullName
                .FirstOrDefaultAsync(p => p.Id == id);

            if (post == null) return NotFound();

            var response = new PostResponseDto
            {
                Id = post.Id,
                Title = post.Title,
                Description = post.Description,
                Category = post.Category,
                Price = post.Price,
                Location = post.Location,
                UserId = post.UserId,
                Condition = post.Condition,
                ImageUrl = post.ImageUrl,
                Status = post.Status,
                CreatedAt = post.CreatedAt,

                // Map comments to the CommentResponseDto to break the cycle
                Comments = post.Comments.Select(c => new CommentResponseDto
                {
                    Id = c.Id,
                    Content = c.Content,
                    Fullname = c.User?.FullName ?? "User",
                    CreatedAt = c.CreatedAt
                }).ToList()
            };

            return Ok(response);
        }
    }
}
