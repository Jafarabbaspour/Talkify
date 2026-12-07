using TaskjooSite.Domain.Contracts.Generics;
using TaskjooSite.Domain.Models.User;

namespace TaskjooSite.Domain.Contracts;

public interface IUserRepository : IEfRepository<User>;

