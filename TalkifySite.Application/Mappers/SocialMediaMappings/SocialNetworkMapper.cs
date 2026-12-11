using TalkifySite.Application.Extensions;
using TalkifySite.Domain.Models.SocialMedia;
using TalkifySite.Domain.ViewModels.Admin.SocialNetwork;
using TalkifySite.Domain.ViewModels.Client.SocialNetwork;


namespace TalkifySite.Application.Mappers.SocialMediaMappings;

public static class SocialMediaMapper
{
    public static SocialMedia MapToSocialMedia(this AdminCreateSocialMediaViewModel model) =>
        new()
        {
            IconName = model.IconName,
            Title = model.Title,
            Url = model.Url.NormalizeSiteUrl(),
        };

    public static AdminSocialMediaViewModel MapToSocialMediaViewModel(this SocialMedia socialMedia) =>
        new()
        {
            IconName = socialMedia.IconName,
            Title = socialMedia.Title,
            Url = socialMedia.Url,
            Id = socialMedia.Id,
            CreateDate = socialMedia.CreatedDate,
        };

    public static void MapToSocialMedia(this SocialMedia model, AdminSocialMediaUpdateViewModel viewModel)
    {
        model.IconName = viewModel.IconName;
        model.Title = viewModel.Title;
        model.Url = viewModel.Url.NormalizeSiteUrl();
    }

    public static AdminSocialMediaUpdateViewModel MapToAdminSocialMediaUpdateViewModel(this SocialMedia model) =>
        new()
        {
            IconName = model.IconName,
            Title = model.Title,
            Url = model.Url,
            Id = model.Id,
        };

    public static ClientSocialMediaViewModel MapToClientSocialMediaViewModel(this SocialMedia socialMedia) =>
        new()
        {
            SocialName = socialMedia.Title,
            IconName = socialMedia.IconName,
            Url = socialMedia.Url
        };
}