using TalkifySite.Domain.Models.TargetAudience;
using TalkifySite.Domain.ViewModels.License;

namespace TalkifySite.Application.Mappers.TargetAudienceMappings;

public static class TargetAudienceMapper
{
    #region Admin

    public static TargetAudienceViewModel MapToAdminTargetAudienceViewModel(this TargetAudience model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Image = model.Image,
            Description = model.Description,
            ShortDescription = model.ShortDescription,
        };

    public static TargetAudience MapToTargetAudience(this CreateTargetAudienceViewModel model) =>
        new()
        {
            Title = model.Title,
            Description = model.Description,
            ShortDescription = model.ShortDescription,
        };

    public static UpdateTargetAudienceViewModel MapToAdminUpdateTargetAudienceViewModel(this TargetAudience model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            ImageName = model.Image,
            Description = model.Description,
            ShortDescription = model.ShortDescription,
        };

    public static void UpdateTargetAudience(this TargetAudience model, UpdateTargetAudienceViewModel viewModel)
    {
        model.Title = viewModel.Title;
        model.ShortDescription = viewModel.ShortDescription;
        model.Description = viewModel.Description;
  
        
    }

    #endregion

    #region Client

    public static TargetAudienceViewModel MapToClientTargetAudienceViewModel(this TargetAudience model) =>
        new()
        {
            Id = model.Id,
            Title = model.Title,
            Image = model.Image,
            Description = model.Description,
            ShortDescription = model.ShortDescription,
        };

    #endregion
}