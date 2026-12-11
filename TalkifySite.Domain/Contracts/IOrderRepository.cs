using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Order;

namespace TalkifySite.Domain.Contracts;

public interface IOrderRepository : IEfRepository<Order>;
