using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.JobOpportunities;

namespace TaskjooSite.Data.Repositories;

public class JobFormRepository(TaskjooSiteDbContext context):EfRepository<JobForm>(context),IJobFormRepository{}