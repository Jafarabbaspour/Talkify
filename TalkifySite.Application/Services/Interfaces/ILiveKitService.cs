namespace TalkifySite.Application.Services.Interfaces;

public interface ILiveKitService
{
    string ClientUrl { get; }

    /// <summary>Signed access token. The host gets room admin; everyone else only what the meeting allows.</summary>
    string CreateToken(string room, string identity, string name, bool isHost, bool mic, bool camera, bool share, bool chat, TimeSpan ttl);

    /// <summary>Creates the room (or returns the existing one). maxParticipants is the hard capacity.</summary>
    Task CreateRoomAsync(string room, int maxParticipants, CancellationToken ct = default);

    /// <summary>Changes what a connected participant may do, without making them join again.</summary>
    Task UpdatePermissionsAsync(string room, string identity, bool mic, bool camera, bool share, bool chat, CancellationToken ct = default);

    Task DeleteRoomAsync(string room, CancellationToken ct = default);
    Task RemoveParticipantAsync(string room, string identity, CancellationToken ct = default);
    /// <summary>Mutes the microphone of one participant (identity) or of everyone not in skip (identity null).</summary>
    Task MuteMicrophonesAsync(string room, string? identity, ISet<string> skip, CancellationToken ct = default);
    Task<int> CountParticipantsAsync(string room, CancellationToken ct = default);
}
