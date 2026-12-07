using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Models.Role;
using TaskjooSite.Data.Repositories.Generics;

namespace TaskjooSite.Data.Repositories;

public class UserRoleMappingRepository(TaskjooSiteDbContext context) : EfRepository<UserRoleMapping>(context), IUserRoleMappingRepository{}