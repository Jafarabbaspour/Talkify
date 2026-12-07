using TaskjooSite.Data.Context;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.Reportage;
using TopLearn.Domain.Contracts;

namespace TaskjooSite.Data.Repositories;

public class ReportageRepository(TaskjooSiteDbContext context):EfRepository<Reportage,short>(context),IReportageRepository;