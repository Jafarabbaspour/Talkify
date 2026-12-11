using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.JobOpportunities;
using TalkifySite.Domain.Models.Plan;

namespace TalkifySite.Data.Repositories;

public class PlanItemOptionOfSoftwareMappingRepository(TalkifySiteDbContext context):EfRepository<PlanItemOptionOfSoftware>(context),IPlanItemOptionOfSoftwareMappingRepository{}