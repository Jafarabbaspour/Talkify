using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.JobOpportunities;

public class JobOpportunity:BaseEntity
{
    public string Title { get; set; }
    public string Slug { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string Description { get; set; }

    #region Navitations

    public ICollection<JobForm> JobForms{ get; set; }

    #endregion
}