using Application.Abstractions.Interfaces;
using Domain.Entities;
using DonationHub.Domain.Entities;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options)
        : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options), IAppDbContext
    {
        public DbSet<Campaign> Campaigns { get; set; }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Donation> Donations { get; set; }
        public DbSet<ApplicationUser> ApplicationUsers { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            modelBuilder.Entity<Campaign>()
                .HasQueryFilter(e => !e.IsDeleted);

            modelBuilder.Entity<Category>()
                .HasQueryFilter(e => !e.IsDeleted);

            modelBuilder.Entity<Donation>()
               .HasQueryFilter(e => !e.IsDeleted);

            modelBuilder.Entity<ApplicationUser>()
               .HasQueryFilter(e => !e.IsDeleted);

        }
    }
}
