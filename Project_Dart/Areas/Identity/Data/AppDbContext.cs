using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Project_Dart.Areas.Identity.Data;
using Project_Dart.Models;

namespace Project_Dart.Data;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // COMMENTS
        builder.Entity<Comment>()
            .HasOne(c => c.Upload)
            .WithMany()
            .HasForeignKey(c => c.UploadId)
            .OnDelete(DeleteBehavior.NoAction); // 👈 important

        builder.Entity<Comment>()
            .HasOne(c => c.User)
            .WithMany()
            .HasForeignKey(c => c.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // VIDEO REACTIONS
        builder.Entity<VideoReaction>()
            .HasOne(vr => vr.Upload)
            .WithMany()
            .HasForeignKey(vr => vr.UploadId)
            .OnDelete(DeleteBehavior.NoAction); // 👈 THIS WAS MISSING

        builder.Entity<VideoReaction>()
            .HasOne(vr => vr.User)
            .WithMany()
            .HasForeignKey(vr => vr.UserId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public DbSet<Project_Dart.Models.Category> Category { get; set; } = default!;

public DbSet<Project_Dart.Models.Uploads> Uploads { get; set; } = default!;

    public DbSet<VideoReaction> VideoReactions { get; set; }
    public DbSet<Comment> Comments { get; set; }

}
