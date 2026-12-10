using Domain.Entities.Contract;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Infrastructure.Interceptors
{
    public class SoftDeleteInterceptor : SaveChangesInterceptor
    {
        private readonly TimeProvider _timeProvider;

        public SoftDeleteInterceptor(TimeProvider timeProvider)
        {
            _timeProvider = timeProvider;
        }
        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData, InterceptionResult<int> result)
        {
            if (eventData.Context is null)
                return result;

            foreach (var entry in eventData.Context.ChangeTracker.Entries())
            {
                if (entry is not { State: EntityState.Deleted, Entity: ISoftDeletable entity })
                {
                    continue;
                }

                entry.State = EntityState.Modified;
                entity.Delete(_timeProvider.GetUtcNow().UtcDateTime);
            }
            return result;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null)
                return base.SavingChangesAsync(eventData, result, cancellationToken);


            foreach (var entry in eventData.Context.ChangeTracker.Entries())
            {
                if (entry is not { State: EntityState.Deleted, Entity: ISoftDeletable entity })
                {
                    continue;
                }

                entry.State = EntityState.Modified;
                entity.Delete(_timeProvider.GetUtcNow().UtcDateTime);
            }
            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
