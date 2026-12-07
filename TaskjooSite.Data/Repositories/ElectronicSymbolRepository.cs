using TaskjooSite.Data.Context;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Models.ElectronicSymbol;


namespace TaskjooSite.Data.Repositories;

public class ElectronicSymbolRepository(TaskjooSiteDbContext context) : EfRepository<ElectronicSymbol, short>(context), IElectronicSymbolRepository;