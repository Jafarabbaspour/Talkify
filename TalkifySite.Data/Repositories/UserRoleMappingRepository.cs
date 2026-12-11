using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Role;
using TalkifySite.Data.Repositories.Generics;

namespace TalkifySite.Data.Repositories;

public class UserRoleMappingRepository(TalkifySiteDbContext context) : EfRepository<UserRoleMapping>(context), IUserRoleMappingRepository{}