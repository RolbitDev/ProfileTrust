using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProfileTrust.Models;

namespace ProfileTrust.Data
{

    /// Main EF Core DB context for ProfileTrust, supports Identity and custom domain models.

    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        // DbSets for each domain model
        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Study> Studies { get; set; }
        public DbSet<Qualification> Qualifications { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<WorkExperience> WorkExperiences { get; set; }


        /// Configures entity relationships and constraints for the EF Core model.

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Profile: One-to-one with ApplicationUser, UserId is unique
            builder.Entity<Profile>()
                .HasIndex(p => p.UserId).IsUnique();

            builder.Entity<Profile>()
                .HasOne(p => p.User)
                .WithOne()
                .HasForeignKey<Profile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Study: Many-to-one to ApplicationUser
            builder.Entity<Study>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configure Qualification: Many-to-one to ApplicationUser, optional link to Study
            builder.Entity<Qualification>()
                .HasOne(q => q.User)
                .WithMany()
                .HasForeignKey(q => q.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Qualification>()
                .HasOne(q => q.Study)
                .WithMany()
                .HasForeignKey(q => q.StudyId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure Review: Many-to-one to Profile, optional many-to-one to Reviewer
            builder.Entity<Review>()
                .HasOne(r => r.Profile)
                .WithMany()
                .HasForeignKey(r => r.ProfileId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Review>()
                .HasOne(r => r.Reviewer)
                .WithMany()
                .HasForeignKey(r => r.ReviewerId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // Configure WorkExperience: Many-to-one to ApplicationUser
            builder.Entity<WorkExperience>()
                .HasOne(w => w.User)
                .WithMany()
                .HasForeignKey(w => w.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
