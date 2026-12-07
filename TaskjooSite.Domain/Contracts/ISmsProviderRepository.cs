using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.SmsProvider;

namespace TaskjooSite.Domain.Contracts;

public interface ISmsProviderRepository : IEfRepository<SmsProvider, byte>;