using Microsoft.EntityFrameworkCore;
using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.Discount;

namespace TalkifySite.Data.Repositories;

public class DiscountRepository(TalkifySiteDbContext context) : EfRepository<Discount>(context), IDiscountRepository
{
    public async Task<bool> CheckIfDiscountHasCode(int discountid)
    {
        return await DbSet.AnyAsync(d=>d.Id == discountid && d.Code != null);
    }

    public async Task<List<Discount>> GetValidAsync(DateTime now) =>
        await DbSet
            .Include(d => d.DiscountUserMappings)
            .Include(d => d.DiscountPlanMappings)
            .Include(d => d.DiscountPlanItemMappings)
            .Where(d => !d.IsDeleted && d.IsActive
                        && (d.StartDateUtc == null || d.StartDateUtc <= now)
                        && (d.EndDateUtc == null || d.EndDateUtc >= now)
                        && (d.UsageCount == null || d.UsageCount > 0))
            .ToListAsync();

    public async Task<bool> TryConsumeUsageAsync(int discountId)
    {
        if (await DbSet.AnyAsync(d => d.Id == discountId && d.UsageCount == null))
            return true;

        var affected = await DbSet
            .Where(d => d.Id == discountId && d.UsageCount > 0)
            .ExecuteUpdateAsync(s => s.SetProperty(d => d.UsageCount, d => d.UsageCount - 1));
        return affected > 0;
    }
}