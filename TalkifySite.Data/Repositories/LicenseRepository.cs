using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.About;
using TalkifySite.Domain.Models.JobOpportunities;
using TalkifySite.Domain.Models.License;
using TalkifySite.Domain.Models.Plan;

namespace TalkifySite.Data.Repositories;

public class LicenseRepository(TalkifySiteDbContext context):EfRepository<License>(context),ILicenseRepository{}