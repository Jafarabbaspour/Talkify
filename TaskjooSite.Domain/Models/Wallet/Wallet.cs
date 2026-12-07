using TaskjooSite.Domain.Enums.Wallet;
using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.Wallets;

public class Wallet:BaseEntity<int>
{
    #region Properties

    public int UserId { get; set; }

    public int? OrderId { get; set; }

    public short GatewayId { get; set; }

    public TransactionType Type { get; set; }

    public TransactionCase Case { get; set; }

    public TransactionWay TransactionWay { get; set; }

    public double Price  { get; set; }

    public string Description { get; set; }

    public string? RefId { get; set; }

    public string IP { get; set; }

    public string OS { get; set; }

    public bool Payed { get; set; }
    
    #endregion

    #region Relations

    public User.User User { get; set; }


    public PaymentGateway.PaymentGateway Gateway { get; set; }
    
    
    #endregion     
}