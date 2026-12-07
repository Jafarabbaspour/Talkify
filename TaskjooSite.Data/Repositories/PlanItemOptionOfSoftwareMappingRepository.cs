using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.JobOpportunities;
using TaskjooSite.Domain.Models.Plan;

namespace TaskjooSite.Data.Repositories;

public class PlanItemOptionOfSoftwareMappingRepository(TaskjooSiteDbContext context):EfRepository<PlanItemOptionOfSoftware>(context),IPlanItemOptionOfSoftwareMappingRepository{}