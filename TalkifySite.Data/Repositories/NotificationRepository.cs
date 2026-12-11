using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Meeting;

namespace TalkifySite.Data.Repositories;

public class NotificationRepository(TalkifySiteDbContext context) : EfRepository<Notification>(context), INotificationRepository;
