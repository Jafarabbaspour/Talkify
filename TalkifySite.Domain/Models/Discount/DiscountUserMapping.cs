using TalkifySite.Domain.Models.Common;

namespace TalkifySite.Domain.Models.Discount;

public class DiscountUserMapping : BaseEntity
{
    #region Properties

    public int UserId { get; set; }

    public int DiscountId { get; set; }

    #endregion

    #region Relations

    public User.User User { get; set; }

    public Discount Discount { get; set; }

    #endregion
}