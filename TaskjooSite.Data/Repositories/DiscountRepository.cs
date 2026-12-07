using Microsoft.EntityFrameworkCore;
using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.Discount;

namespace TaskjooSite.Data.Repositories;

public class DiscountRepository(TaskjooSiteDbContext context) : EfRepository<Discount>(context), IDiscountRepository
{
    public async Task<bool> CheckIfDiscountHasCode(int discountid)
    {
        return await DbSet.AnyAsync(d=>d.Id == discountid && d.Code != null);
    }
}