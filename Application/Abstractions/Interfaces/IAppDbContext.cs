using Domain.Entities;
using DonationHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<Campaign> Campaigns { get; }
        DbSet<Donation> Donations { get; }
        DbSet<Category> Categories { get; }
        DbSet<RefreshToken> RefreshTokens { get; }
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
