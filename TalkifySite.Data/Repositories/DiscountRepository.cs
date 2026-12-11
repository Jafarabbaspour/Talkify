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
}