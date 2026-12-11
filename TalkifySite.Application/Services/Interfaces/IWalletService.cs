using TalkifySite.Application.DTOs.Payment;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Wallet;

namespace TalkifySite.Application.Services.Interfaces;

public interface IWalletService
{
    #region Admin

    Task<Result<AdminFilterWalletTransactionsViewModel>> FilterAsync(AdminFilterWalletTransactionsViewModel filter);

    /// <summary>Adds or removes money by hand (a gift, a correction). Every move is a recorded transaction.</summary>
    Task<Result> CreateAsync(AdminCreateWalletTransactionViewModel model);

    /// <summary>Changes the status of a transaction and moves the balance with it. The reason is kept in an audit row.</summary>
    Task<Result> ChangeTransactionStatusAsync(AdminChangeWalletTransactionStatusViewModel model);

    #endregion

    #region Userpanel

    Task<Result<ClientFilterWalletTransactionsViewModel>> FilterAsync(ClientFilterWalletTransactionsViewModel filter);
    Task<WalletViewModel> GetWalletAsync(int userId);
    Task<decimal> GetBalanceAsync(int userId);

    /// <summary>Opens a payment request that charges the wallet through the chosen gateway.</summary>
    Task<Result<RegisterChargeWalletDto>> CreateDepositRequestAsync(CreateWalletDepositViewModel model);

    #endregion
}
