using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Abstractions.Interfaces
{
    public interface IUnitOfWork
    {
        Task<int> CompleteAsync(CancellationToken cancellationToken = default);
    }
}
