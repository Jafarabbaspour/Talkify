using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.JobOpportunities;

namespace TaskjooSite.Data.Repositories;

public class JobRepository(TaskjooSiteDbContext context):EfRepository<JobOpportunity>(context),IJobRepository{}