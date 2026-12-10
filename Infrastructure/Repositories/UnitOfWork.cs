using Application.Abstractions.Interfaces;
using Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        public UnitOfWork(AppDbContext context) 
        {
            _context = context;
        }
        public async Task<int> CompleteAsync(CancellationToken ct)
        {
          return  await _context.SaveChangesAsync(ct);
        }
    }
}
