using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.JobOpportunities;

namespace TalkifySite.Data.Repositories;

public class JobFormRepository(TalkifySiteDbContext context):EfRepository<JobForm>(context),IJobFormRepository{}