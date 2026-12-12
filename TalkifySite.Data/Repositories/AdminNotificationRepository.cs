using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Notification;
using TalkifySite.Domain.Models.Notification;
using TalkifySite.Domain.ViewModels.Notification;
using Microsoft.EntityFrameworkCore;

namespace TalkifySite.Data.Repositories;

public class AdminNotificationRepository(TalkifySiteDbContext context)
    : EfRepository<AdminNotification>(context), IAdminNotificationRepository
{
    private IQueryable<AdminNotification> Newest() =>
        DbSet.AsNoTracking()
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.Id);

    public async Task AddAndSaveAsync(AdminNotification notification)
    {
        DbSet.Add(notification);
        try
        {
            await Context.SaveChangesAsync();
        }
        catch
        {
            // the context is shared with the business request: a later save must not retry this row
            Context.Entry(notification).State = EntityState.Detached;
            throw;
        }
    }

    public Task<List<AdminNotification>> GetLatestAsync(int count) =>
        Newest().Take(count).ToListAsync();

    public Task PageAsync(AdminFilterNotificationsViewModel filter) =>
        filter.Paging(Newest());
}
