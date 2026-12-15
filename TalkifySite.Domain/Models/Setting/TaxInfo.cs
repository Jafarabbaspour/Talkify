using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Setting;

/// <summary>The seller as printed on invoices. One row.</summary>
public class TaxInfo : BaseEntity
{
    public string? Name { get; set; }
    public string? Phone { get; set; }
    public string? NationalId { get; set; }
    public string? EconomicCode { get; set; }
    public string? RegistrationNumber { get; set; }
    public string? Address { get; set; }
    public string? PostalCode { get; set; }
    public string? TaxNumber { get; set; }
    /// <summary>PNG of the signature on the official invoice. Kept here, not in wwwroot, so it has no address to fetch.</summary>
    public byte[]? Signature { get; set; }
}
