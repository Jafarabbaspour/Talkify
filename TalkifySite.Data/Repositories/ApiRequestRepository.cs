using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Api;

namespace TalkifySite.Data.Repositories;

public class ApiRequestRepository(TalkifySiteDbContext context) : EfRepository<ApiRequest>(context), IApiRequestRepository;
