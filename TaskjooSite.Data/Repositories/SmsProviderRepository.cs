using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Models.SmsProvider;
using TaskjooSite.Data.Repositories.Generics;

namespace TaskjooSite.Data.Repositories;

public class SmsProviderRepository(TaskjooSiteDbContext context) : EfRepository<SmsProvider, byte>(context), ISmsProviderRepository{} 