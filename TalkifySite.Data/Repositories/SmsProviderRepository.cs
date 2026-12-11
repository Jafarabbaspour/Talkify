using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.SmsProvider;
using TalkifySite.Data.Repositories.Generics;

namespace TalkifySite.Data.Repositories;

public class SmsProviderRepository(TalkifySiteDbContext context) : EfRepository<SmsProvider, byte>(context), ISmsProviderRepository{} 