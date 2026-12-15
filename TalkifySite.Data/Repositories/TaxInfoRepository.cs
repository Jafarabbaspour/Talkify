using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Setting;

namespace TalkifySite.Data.Repositories;

public class TaxInfoRepository(TalkifySiteDbContext context) : EfRepository<TaxInfo>(context), ITaxInfoRepository;
