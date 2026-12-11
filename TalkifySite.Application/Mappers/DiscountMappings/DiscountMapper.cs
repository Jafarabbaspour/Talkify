using TalkifySite.Application.Extensions;
using TalkifySite.Domain.Enums.Discount;
using TalkifySite.Domain.Models.Discount;
using TalkifySite.Domain.ViewModels.Discount;

namespace TalkifySite.Application.Mappers.DiscountMappings;

public static class DiscountMapper
{
    #region Admin

    public static DiscountViewModel MapToAdminDiscountViewModel(this Discount model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Amount = model.Amount,
            Code = model.Code,
            Percent = model.Percent,
            IsActive = model.IsActive,
            UsageCount = model.UsageCount,
            EndDateUtc = model.EndDateUtc?.ToShamsi(),
            StartDateUtc = model.StartDateUtc?.ToShamsi()
        };

    public static Discount MapToDiscount(this CreateDiscountViewModel model , DateTime? startDate , DateTime? endDate) =>
        new()
        {
            Title = model.Title,
            Amount = model.Amount,
            Code = model.Code,
            Percent = model.Percent,
            IsActive = model.ActiveType == DiscountActiveType.Active,
            UsageCount = model.UsageCount,
            EndDateUtc =endDate,
            StartDateUtc = startDate
        };

    public static UpdateDiscountViewModel MapToAdminUpdateDiscountViewModel(this Discount model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Amount = model.Amount,
            Code = model.Code,
            Percent = model.Percent,
            ActiveType = model.IsActive == true ? DiscountActiveType.Active : DiscountActiveType.NotActive,
            UsageCount = model.UsageCount,
            EndDateUtc = model.EndDateUtc?.ToShamsi(),
            StartDateUtc = model.StartDateUtc?.ToShamsi(),
        };

    public static void UpdateDiscount(this Discount model, UpdateDiscountViewModel viewModel , DateTime? startDate , DateTime? endDate)
    {
        model.Title = viewModel.Title;
        model.Code = viewModel.Code;
        model.Amount = viewModel.Amount;
        model.Percent = viewModel.Percent;
        model.IsActive = viewModel.ActiveType == DiscountActiveType.Active;
        model.UsageCount = viewModel.UsageCount;
        model.EndDateUtc = endDate;
        model.StartDateUtc = startDate;
    }

    #endregion

    #region Client

    public static DiscountViewModel MapToClientDiscountViewModel(this Discount model) =>
        new()
        {
        };

    #endregion
}