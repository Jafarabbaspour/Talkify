
using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.ElectronicSymbol;

namespace TaskjooSite.Domain.Contracts;

public interface IElectronicSymbolRepository:IEfRepository<ElectronicSymbol,short>;