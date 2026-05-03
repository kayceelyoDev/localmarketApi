using System;
using localMarket.api.models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace localMarket.api.Data;

public class ApplicationDbContext : IdentityDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<ApplicationUser> ApplicationUsers { get; set; }
    public DbSet<Posts> Posts { get; set; }
    public DbSet<Comments> Comments { get; set; }
    protected override void OnModelCreating(ModelBuilder builder)
{
    base.OnModelCreating(builder);

    // 1. User <-> UserProfile (1-to-1)
    builder.Entity<ApplicationUser>()
        .HasOne(a => a.UserProfile)
        .WithOne(u => u.User)
        .HasForeignKey<UserProfile>(u => u.userId);

    // 2. User <-> Posts (1-to-Many)
    builder.Entity<Posts>()
        .HasOne(p => p.User)       
        .WithMany(u => u.Posts)    
        .HasForeignKey(p => p.UserId);

    // 3. User <-> Comments (1-to-Many)
    builder.Entity<Comments>()
        .HasOne(c => c.User)       
        .WithMany(u => u.Comments) 
        .HasForeignKey(c => c.UserId);

    // 4. NEW: Posts <-> Comments (1-to-Many)
    builder.Entity<Comments>()
        .HasOne(c => c.Post)       // A Comment belongs to ONE Post
        .WithMany(p => p.Comments) // A Post has MANY Comments
        .HasForeignKey(c => c.PostId) // 👈 Make sure PostId exists in your Comments model!
        .OnDelete(DeleteBehavior.Cascade); // Optional: If a post is deleted, delete its comments too
}
}
