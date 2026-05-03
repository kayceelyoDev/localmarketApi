using System.Security.Claims;
using localMarket.api.Dtos.UserProfileDtos;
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
    public class UserProfileController : ControllerBase
    {
        private readonly Data.ApplicationDbContext _context;

        public UserProfileController(Data.ApplicationDbContext context)
        {
            _context = context;
        }

        // Implement endpoints for creating, retrieving, updating, and deleting user profiles here

        [HttpGet("me")]
        public async Task<IActionResult> GetMyUserProfile()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var profile = await _context.UserProfiles
                .Include(p => p.User)
                .FirstOrDefaultAsync(p => p.userId == userId);

            if (profile == null) return NotFound("User profile not found.");

            // Map it to an anonymous object to send a clean JSON response
            var response = new
            {
                Name = profile.User?.FullName ?? "No name set.",
                Email = profile.User?.Email ?? "No email set.",
                Address = profile.address ?? "",
                City = profile.city ?? "",
                Region = profile.region ?? "",
                Rating = profile.rating,
                Status = profile.status ?? "",
                CreatedAt = profile.createdAt
            };

            return Ok(response);
        }

        [HttpPost]
        
        public async Task<IActionResult> CreateUserProfile([FromBody] UserProfileCreationDto userProfileCreationDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

            var existingProfile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.userId == userId);
            if (existingProfile != null) return BadRequest("User profile already exists.");

            var newProfile = new UserProfile
            {
                userId = userId,
                address = userProfileCreationDto.address,
                city = userProfileCreationDto.city,
                region = userProfileCreationDto.region,
                rating = userProfileCreationDto.rating,
                status = userProfileCreationDto.status,
                createdAt = DateTime.UtcNow
            };

            _context.UserProfiles.Add(newProfile);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMyUserProfile), new { id = newProfile.Id }, newProfile);
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateUserProfile([FromBody] UserProfileCreationDto userProfileUpdateDto)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return Unauthorized();

           var profile = await _context.UserProfiles.FirstOrDefaultAsync(p => p.userId == userId);
            if (profile == null) return NotFound("User profile not found.");

            profile.address = userProfileUpdateDto.address ?? profile.address;
            profile.city = userProfileUpdateDto.city ?? profile.city;
            profile.region = userProfileUpdateDto.region ?? profile.region;
            profile.rating = userProfileUpdateDto.rating;
            profile.status = userProfileUpdateDto.status ?? profile.status;

            await _context.SaveChangesAsync();

            return Ok(profile);
        }
    }
}
