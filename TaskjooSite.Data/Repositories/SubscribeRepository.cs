using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.About;
using TaskjooSite.Domain.Models.JobOpportunities;
using TaskjooSite.Domain.Models.Plan;
using TaskjooSite.Domain.Models.Subscribe;

namespace TaskjooSite.Data.Repositories;

public class SubscribeRepository(TaskjooSiteDbContext context):EfRepository<Subscribe>(context),ISubscribeRepository{}
