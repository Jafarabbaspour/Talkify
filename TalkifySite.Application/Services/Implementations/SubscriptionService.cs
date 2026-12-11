using TalkifySite.Application.Extensions;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.ViewModels.Order;

namespace TalkifySite.Application.Services.Implementations;

public class SubscriptionService(
    IUserPlanRepository userPlans,
    IPlanRepository plans,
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
                x => x.UserId == userId && !x.IsDeleted && x.StartDate <= now && (x.EndDate == null || x.EndDate > now), default, "PlanItem.Plan"))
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
            MaxMinutes = limits.MaxMinutes,
            StorageMb = limits.StorageMb,
            UsedStorageBytes = mine.Sum(x => x.SizeBytes),
            WebinarsThisMonth = await webinars.CountAsync(x => x.OwnerUserId == userId && !x.IsDeleted && x.CreatedDate >= monthStart),
            WalletBalance = (await wallets.FirstOrDefaultAsync(w => w.UserId == userId))?.Balance ?? 0,
            Orders = (await orders.GetUserOrdersAsync(userId)).Take(5).ToList()
        };
    }

    public async Task<List<PlanOfferViewModel>> GetPlansAsync(int userId)
    {
        var now = DateTime.Now;
        var active = await userPlans.GetAllAsync(x => x.UserId == userId && !x.IsDeleted && x.StartDate <= now && (x.EndDate == null || x.EndDate > now));
        var currentIds = active.Select(x => x.PlanItemId).ToHashSet();

        var all = await plans.GetAllAsync(x => !x.IsDeleted, default, "PlanItems");
        return all.OrderBy(p => p.Id).Select(p => new PlanOfferViewModel
        {
            Id = p.Id, Title = p.Title, Description = p.ShortDescription, IsFree = p.IsFree, IsRecommended = p.IsRecommended,
            Highlights = (p.Highlights ?? "").Split(['\n', '\r'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList(),
            Items = p.PlanItems.Where(i => !i.IsDeleted).OrderBy(i => i.PlanLength).Select(i => new PlanItemOfferViewModel
            {
                Id = i.Id, LengthText = i.PlanLength.GetEnumName(), Price = i.Price, CountOfUsers = i.CountOfUsers, StorageMb = i.StorageMb,
                MaxMeetingMinutes = i.MaxMeetingMinutes, IsCurrent = currentIds.Contains(i.Id)
            }).ToList()
        }).ToList();
    }
}
