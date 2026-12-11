using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.Discount;
using TalkifySite.Domain.Models.JobOpportunities;

namespace TalkifySite.Data.Repositories;

public class DiscountPlanMappingsRepository(TalkifySiteDbContext context):EfRepository<DiscountPlanMapping>(context),IDiscountPlanMappingsRepository{}