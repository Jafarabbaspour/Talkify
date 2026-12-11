using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.Reportage;
using TopLearn.Domain.Contracts;

namespace TalkifySite.Data.Repositories;

public class ReportageRepository(TalkifySiteDbContext context):EfRepository<Reportage,short>(context),IReportageRepository;