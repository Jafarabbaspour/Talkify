using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.Discount;
using TaskjooSite.Domain.Models.JobOpportunities;

namespace TaskjooSite.Data.Repositories;

public class DiscountPlanMappingsRepository(TaskjooSiteDbContext context):EfRepository<DiscountPlanMapping>(context),IDiscountPlanMappingsRepository{}