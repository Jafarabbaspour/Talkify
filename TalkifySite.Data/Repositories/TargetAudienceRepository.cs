using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.About;
using TalkifySite.Domain.Models.JobOpportunities;
using TalkifySite.Domain.Models.Plan;
using TalkifySite.Domain.Models.TargetAudience;

namespace TalkifySite.Data.Repositories;

public class TargetAudienceRepository(TalkifySiteDbContext context):EfRepository<TargetAudience>(context),ITargetAudienceRepository{}
