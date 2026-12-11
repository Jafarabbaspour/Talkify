using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Meeting;

namespace TalkifySite.Domain.Contracts;

public interface IConversationRepository : IEfRepository<Conversation>;
