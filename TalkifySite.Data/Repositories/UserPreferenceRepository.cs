using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.User;
using TalkifySite.Data.Repositories.Generics;

namespace TalkifySite.Data.Repositories;

public class UserPreferenceRepository(TalkifySiteDbContext context) : EfRepository<UserPreference>(context), IUserPreferenceRepository;
