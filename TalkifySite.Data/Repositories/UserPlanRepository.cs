using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Plan;

namespace TalkifySite.Data.Repositories;

public class UserPlanRepository(TalkifySiteDbContext context) : EfRepository<UserPlan>(context), IUserPlanRepository;
