using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.SiteAlerts;

namespace TalkifySite.Data.Repositories;

public class SiteAlertRepository(TalkifySiteDbContext context) : EfRepository<SiteAlert>(context), ISiteAlertRepository
{
}
