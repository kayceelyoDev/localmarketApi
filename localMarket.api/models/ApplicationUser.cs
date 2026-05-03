using System;
using Microsoft.AspNetCore.Identity;

namespace localMarket.api.models;

public class ApplicationUser : IdentityUser
{
    public required string FullName { get; set; }
    public DateTime CreatedAt { get; set; }

    public UserProfile? UserProfile { get; set; }
    public ICollection<Posts>? Posts { get; set; }
    public ICollection<Comments>? Comments { get; set; }
}
