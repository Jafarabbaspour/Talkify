using System.ComponentModel.DataAnnotations.Schema;
using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.JobOpportunities;

public class JobForm:BaseEntity
{
    public string Name { get; set; }
    public string PhoneNumber { get; set; }
    public string Description { get; set; }
    public int JobOpportunityId { get; set; }

    #region Navigations

    [ForeignKey(nameof(JobOpportunityId))]
    public JobOpportunity JobOpportunity { get; set; }

    #endregion
}