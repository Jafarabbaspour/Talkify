namespace TalkifySite.Domain.ViewModels.Client.Blog;

/// <summary>What this visitor answered, and how many found the guide useful.</summary>
public sealed record GuideVoteViewModel(bool? Mine, int UsefulCount);
