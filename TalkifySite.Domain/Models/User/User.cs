
using TalkifySite.Domain.Models.Common;
using TalkifySite.Domain.Models.Discount;
using TalkifySite.Domain.Models.Role;
using TalkifySite.Domain.Models.Ticket;

namespace TalkifySite.Domain.Models.User;

public sealed class User : BaseEntity
{
    #region Properties

    public string? AvatarImageName { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public required string Mobile { get; set; }
    public string? Password { get; set; }
    public bool IsActive { get; set; }
    public string? ActiveCode { get; set; }
    public DateTime? ActiveCodeExpireTime { get; set; }
    public int ActiveCodeAttempts { get; set; }

    /// <summary>Legal details printed on the buyer's invoices; all optional.</summary>
    public string? NationalId { get; set; }
    public string? EconomicCode { get; set; }
    public string? RegistrationNumber { get; set; }
    public string? Address { get; set; }
    public string? PostalCode { get; set; }
    public string? TaxNumber { get; set; }

    #endregion

    #region Relations

    public ICollection<Ticket.Ticket> Tickets { get; set; }
    public ICollection<TicketMessage> TicketMessages { get; set; }
    public ICollection<Blog.Blog> Blogs { get; set; }
    public ICollection<UserRoleMapping> UserRoleMappings { get; set; }  
    public ICollection<DiscountUserMapping> DiscountUserMappings { get; set; }

    #endregion
}