using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Models.User;
using TaskjooSite.Data.Repositories.Generics;

namespace TaskjooSite.Data.Repositories;

public class UserRepository(TaskjooSiteDbContext context) : EfRepository<User>(context), IUserRepository{}