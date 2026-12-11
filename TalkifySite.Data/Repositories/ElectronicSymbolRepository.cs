using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.ElectronicSymbol;


namespace TalkifySite.Data.Repositories;

public class ElectronicSymbolRepository(TalkifySiteDbContext context) : EfRepository<ElectronicSymbol, short>(context), IElectronicSymbolRepository;