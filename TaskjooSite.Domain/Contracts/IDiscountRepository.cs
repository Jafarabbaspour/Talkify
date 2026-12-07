using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.Discount;

namespace TaskjooSite.Domain.Contracts;

public interface IDiscountRepository:IEfRepository<Discount>
{
    Task<bool> CheckIfDiscountHasCode(int discountid);
}