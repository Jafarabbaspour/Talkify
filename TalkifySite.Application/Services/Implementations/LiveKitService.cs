using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using TalkifySite.Application.Options;
using TalkifySite.Application.Services.Interfaces;

namespace TalkifySite.Application.Services.Implementations;

/// <summary>
/// Talks to a LiveKit server. A LiveKit access token is a plain HS256 JWT, so it is signed here
/// instead of pulling in a package. The API secret never leaves this class.
/// </summary>
public class LiveKitService(IOptions<LiveKitOptions> options, IHttpClientFactory httpFactory) : ILiveKitService
{
    private readonly LiveKitOptions _o = options.Value;

    public string ClientUrl => _o.Url;

    public string CreateToken(string room, string identity, string name, bool isHost, bool mic, bool camera, bool share, bool chat, TimeSpan ttl)
    {
        var sources = Sources(isHost || mic, isHost || camera, isHost || share);

        return Sign(new Dictionary<string, object?>
        {
            ["sub"] = identity,
            ["name"] = name,
            ["video"] = new Dictionary<string, object?>
            {
                ["room"] = room,
                ["roomJoin"] = true,
                ["canSubscribe"] = true,
                ["canPublish"] = sources.Count > 0,
                ["canPublishSources"] = sources,
                ["canPublishData"] = isHost || chat,
                ["canUpdateOwnMetadata"] = true,
                ["roomAdmin"] = isHost
            }
        }, ttl);
    }

    public async Task UpdatePermissionsAsync(string room, string identity, bool mic, bool camera, bool share, bool chat, CancellationToken ct = default)
    {
        var sources = Sources(mic, camera, share);
        // LiveKit replaces the whole permission object: leaving a field out switches it off
        var permission = new
        {
            can_subscribe = true,
            can_publish = sources.Count > 0,
            can_publish_sources = sources.Select(x => x.ToUpperInvariant()).ToArray(),
            can_publish_data = chat,
            can_update_metadata = true
        };
        using var response = await SendAsync("UpdateParticipant", new { room, identity, permission },
            new Dictionary<string, object?> { ["roomAdmin"] = true, ["room"] = room }, ct);
        // not connected right now: the saved rights go into their next token
        if (response.StatusCode != System.Net.HttpStatusCode.NotFound) response.EnsureSuccessStatusCode();
    }

    private static List<string> Sources(bool mic, bool camera, bool share)
    {
        var sources = new List<string>();
        if (mic) sources.Add("microphone");
        if (camera) sources.Add("camera");
        if (share) { sources.Add("screen_share"); sources.Add("screen_share_audio"); }
        return sources;
    }

    public Task CreateRoomAsync(string room, int maxParticipants, CancellationToken ct = default) =>
        CallAsync("CreateRoom", new { name = room, max_participants = maxParticipants, empty_timeout = 600 },
            new Dictionary<string, object?> { ["roomCreate"] = true }, ct);

    public Task DeleteRoomAsync(string room, CancellationToken ct = default) =>
        CallAsync("DeleteRoom", new { room }, new Dictionary<string, object?> { ["roomCreate"] = true }, ct);

    public Task RemoveParticipantAsync(string room, string identity, CancellationToken ct = default) =>
        CallAsync("RemoveParticipant", new { room, identity },
            new Dictionary<string, object?> { ["roomAdmin"] = true, ["room"] = room }, ct);

    public async Task MuteMicrophonesAsync(string room, string? identity, ISet<string> skip, CancellationToken ct = default)
    {
        var admin = new Dictionary<string, object?> { ["roomAdmin"] = true, ["room"] = room };
        using var list = await SendAsync("ListParticipants", new { room }, admin, ct);
        list.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await list.Content.ReadAsStringAsync(ct));
        if (!doc.RootElement.TryGetProperty("participants", out var people)) return;

        foreach (var person in people.EnumerateArray())
        {
            var id = person.GetProperty("identity").GetString()!;
            if ((identity != null && id != identity) || skip.Contains(id) || !person.TryGetProperty("tracks", out var tracks)) continue;
            foreach (var track in tracks.EnumerateArray())
            {
                // The enum is written as a name ("MICROPHONE") or, by some builds, as its number (2).
                var source = track.TryGetProperty("source", out var s) ? s.ToString() : "";
                if (source is not ("MICROPHONE" or "2")) continue;
                await CallAsync("MutePublishedTrack", new { room, identity = id, track_sid = track.GetProperty("sid").GetString(), muted = true }, admin, ct);
            }
        }
    }

    public async Task<int> CountParticipantsAsync(string room, CancellationToken ct = default)
    {
        using var response = await SendAsync("ListParticipants", new { room },
            new Dictionary<string, object?> { ["roomAdmin"] = true, ["room"] = room }, ct);
        // An unknown room answers 404: nobody is in it.
        if (!response.IsSuccessStatusCode) return 0;
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        return doc.RootElement.TryGetProperty("participants", out var list) ? list.GetArrayLength() : 0;
    }

    private async Task CallAsync(string method, object body, Dictionary<string, object?> grant, CancellationToken ct)
    {
        using var response = await SendAsync(method, body, grant, ct);
        response.EnsureSuccessStatusCode();
    }

    private Task<HttpResponseMessage> SendAsync(string method, object body, Dictionary<string, object?> grant, CancellationToken ct)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{_o.ApiUrl.TrimEnd('/')}/twirp/livekit.RoomService/{method}")
        {
            Content = JsonContent.Create(body)
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer",
            Sign(new Dictionary<string, object?> { ["video"] = grant }, TimeSpan.FromMinutes(1)));
        return httpFactory.CreateClient().SendAsync(request, ct);
    }

    private string Sign(Dictionary<string, object?> claims, TimeSpan ttl)
    {
        var now = DateTimeOffset.UtcNow;
        claims["iss"] = _o.ApiKey;
        claims["nbf"] = now.AddMinutes(-1).ToUnixTimeSeconds();
        claims["exp"] = now.Add(ttl).ToUnixTimeSeconds();

        var head = B64(JsonSerializer.SerializeToUtf8Bytes(new { alg = "HS256", typ = "JWT" }));
        var payload = B64(JsonSerializer.SerializeToUtf8Bytes(claims));
        var signature = HMACSHA256.HashData(Encoding.UTF8.GetBytes(_o.ApiSecret), Encoding.ASCII.GetBytes($"{head}.{payload}"));
        return $"{head}.{payload}.{B64(signature)}";
    }

    private static string B64(byte[] bytes) =>
        Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
