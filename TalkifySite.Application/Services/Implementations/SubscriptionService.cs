using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Enums.Plan;
using TalkifySite.Domain.ViewModels.Order;

namespace TalkifySite.Application.Services.Implementations;

public class SubscriptionService(
    IUserPlanRepository userPlans,
    IMeetingRecordingRepository recordings,
    IWebinarRepository webinars,
    IWalletRepository wallets,
    IMeetingService meetings,
    IOrderService orders) : ISubscriptionService
{
    public async Task<SubscriptionOverviewViewModel> GetOverviewAsync(int userId)
    {
        var now = DateTime.Now;
        var limits = await meetings.GetLimitsAsync(userId);
        var current = (await userPlans.GetAllAsync(
                x => x.UserId == userId && !x.IsDeleted && x.StartDate <= now && (x.EndDate == null || x.EndDate > now)
                     && x.PlanItem.Plan.Product != PlanProduct.Webinar, default, "PlanItem.Plan"))
            .OrderByDescending(x => x.StartDate).FirstOrDefault();

        var monthStart = new DateTime(now.Year, now.Month, 1);
        var mine = await recordings.GetAllAsync(x => x.OwnerUserId == userId && !x.IsDeleted);

        return new SubscriptionOverviewViewModel
        {
            PlanName = limits.PlanName,
            IsFree = current is null || current.PlanItem.Plan.IsFree,
            LengthText = current is null || current.PlanItem.Plan.IsFree ? null : current.PlanItem.PlanLength.GetEnumName(),
            EndDate = current?.EndDate,
            Capacity = limits.Capacity,
            MaxCameras = limits.MaxCameras,
            Passes = await meetings.GetUnusedPassesAsync(userId),
            MaxMinutes = limits.MaxMinutes,
            StorageMb = limits.StorageMb,
            UsedStorageBytes = mine.Sum(x => x.SizeBytes),
            WebinarsThisMonth = await webinars.CountAsync(x => x.OwnerUserId == userId && !x.IsDeleted && x.CreatedDate >= monthStart),
            WalletBalance = (await wallets.FirstOrDefaultAsync(w => w.UserId == userId))?.Balance ?? 0,
            Orders = (await orders.GetUserOrdersAsync(userId)).Take(5).ToList()
        };
    }

    public async Task<HashSet<int>> GetCurrentItemIdsAsync(int userId)
    {
        var now = DateTime.Now;
        var active = await userPlans.GetAllAsync(x => x.UserId == userId && !x.IsDeleted && x.StartDate <= now && (x.EndDate == null || x.EndDate > now)
                                                      && x.PlanItem.Plan.Product != PlanProduct.Webinar);
        return active.Select(x => x.PlanItemId).ToHashSet();
    }
}
