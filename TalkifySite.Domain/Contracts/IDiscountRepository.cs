using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Discount;

namespace TalkifySite.Domain.Contracts;

public interface IDiscountRepository:IEfRepository<Discount>
{
    Task<bool> CheckIfDiscountHasCode(int discountid);
}