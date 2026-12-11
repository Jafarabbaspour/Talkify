using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;

namespace TalkifySite.Data.Repositories;

public class WalletTransactionAuditRepository(TalkifySiteDbContext context)
    : EfRepository<WalletTransactionAudit, int>(context), IWalletTransactionAuditRepository;