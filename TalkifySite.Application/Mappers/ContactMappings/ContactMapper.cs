
using TalkifySite.Application.Extensions;
using TalkifySite.Domain.Models.Contact;
using TalkifySite.Domain.ViewModels.Admin.ContactUs;
using TalkifySite.Domain.ViewModels.Client.ContactUs;

namespace TalkifySite.Application.Mappers.ContactMappings;

public static class ContactMapper
{
    public static AdminContactViewModel MapToContactUsViewModel(this ContactForm contactUs) =>
        new()
        {
            Email = contactUs.Email,
            PhoneNumber = contactUs.PhoneNumber,
            FullName = contactUs.FullName,
            Subject = contactUs.Subject,
            Id = contactUs.Id,
            IsDeleted = contactUs.IsDeleted,
            CreateDate = contactUs.CreatedDate,
            Answer = contactUs.Answer,
            
        };


    public static ContactForm MapToContactUs(this ClientCreateContactViewModel contactUs) =>
        new()
        {
            Email = contactUs.Email,
            PhoneNumber = contactUs.PhoneNumber,
            FullName = contactUs.FullName,
            Subject = contactUs.Subject,
            Text = contactUs.Message,
        };

    public static AdminAnswerContactMessageViewModel MapToAdminAnswerContactUsMessageViewModel(this ContactForm contactUs) =>
        new()
        {
            Email = contactUs.Email,
            Subject = contactUs.Subject,
            Id = contactUs.Id,
            UserMessage = contactUs.Text,
            Answer = contactUs.Answer,
            Createdate = contactUs.CreatedDate.ToShamsiDateTime()
        };

    public static AdminEmailTemplateContactVIewModel MapToAdminEmailTemplateContactUsViewModel(this ContactForm contactUs) =>
        new()
        {
            Title = contactUs.Subject,
            AdminMessage = contactUs.Answer,
            FullName = contactUs.FullName

        };
}