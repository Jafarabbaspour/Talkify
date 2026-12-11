namespace TalkifySite.Domain.ViewModels.Admin.Job;

public class AdminJobFormViewModel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string PhoneNumber { get; set; }
    public string Description { get; set; }
    public int JobOpportunityId { get; set; }
}