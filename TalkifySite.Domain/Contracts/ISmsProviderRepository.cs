using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.SmsProvider;

namespace TalkifySite.Domain.Contracts;

public interface ISmsProviderRepository : IEfRepository<SmsProvider, byte>;