using Infrastructure.Data.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using DonationHub.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Infrastructure.Identity;
using Application.Abstractions.Interfaces;
namespace Infrastructure.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) 
        : IdentityDbContext<ApplicationUser,IdentityRole<Guid>,Guid>(options),IAppDbContext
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
