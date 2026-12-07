
using TaskjooSite.Domain.Models.Common;
using TaskjooSite.Domain.Models.Discount;
using TaskjooSite.Domain.Models.Role;
using TaskjooSite.Domain.Models.Ticket;

namespace TaskjooSite.Domain.Models.User;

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

    #endregion

    #region Relations

    public ICollection<Ticket.Ticket> Tickets { get; set; }
    public ICollection<TicketMessage> TicketMessages { get; set; }
    public ICollection<Blog.Blog> Blogs { get; set; }
    public ICollection<UserRoleMapping> UserRoleMappings { get; set; }  
    public ICollection<DiscountUserMapping> DiscountUserMappings { get; set; }

    #endregion
}