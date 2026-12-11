namespace TalkifySite.Domain.ViewModels.License;

public class OptionOfSoftwareViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string? ShortDescription { get; set; }
    public string? AdditionalInfo { get; set; }
    public bool IsDeleted { get; set; }
}