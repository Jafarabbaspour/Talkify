
using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.ElectronicSymbol;

namespace TalkifySite.Domain.Contracts;

public interface IElectronicSymbolRepository:IEfRepository<ElectronicSymbol,short>;