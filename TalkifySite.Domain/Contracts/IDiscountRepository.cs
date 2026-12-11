using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Discount;

namespace TalkifySite.Domain.Contracts;

public interface IDiscountRepository:IEfRepository<Discount>
{
    Task<bool> CheckIfDiscountHasCode(int discountid);

    /// <summary>Active discounts inside their dates that still have uses left, with who and what they apply to.</summary>
    Task<List<Discount>> GetValidAsync(DateTime now);

    /// <summary>Takes one use from UsageCount in a single UPDATE, so two buyers can never both take the last one. False when none is left.</summary>
    Task<bool> TryConsumeUsageAsync(int discountId);
}