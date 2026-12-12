namespace TalkifySite.Domain.ViewModels.Reportage;

/// <summary>A reportage banner of the site.</summary>
public class ClientReportageViewModel
{
    public string Title { get; set; }
    public string LinkAddress { get; set; }
    public string Image { get; set; }
    public string? Description { get; set; }
    public string? LinkTitle { get; set; }
}
