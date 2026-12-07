using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.About;
using TaskjooSite.Domain.Models.JobOpportunities;
using TaskjooSite.Domain.Models.Plan;
using TaskjooSite.Domain.Models.TargetAudience;

namespace TaskjooSite.Data.Repositories;

public class TargetAudienceRepository(TaskjooSiteDbContext context):EfRepository<TargetAudience>(context),ITargetAudienceRepository{}
