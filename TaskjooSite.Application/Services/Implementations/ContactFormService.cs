using Microsoft.EntityFrameworkCore;
using TaskjooSite.Application.DTOs;
using TaskjooSite.Application.Mappers.ContactMappings;
using TaskjooSite.Application.Services.Interfaces;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Domain.Enums.Common;
using TaskjooSite.Domain.Enums.ContactUs;
using TaskjooSite.Domain.Models.Contact;
using TaskjooSite.Domain.ViewModels.Client.ContactUs;
using TaskjooSite.Domain.Shared;
using TaskjooSite.Domain.ViewModels.Admin.ContactUs;

namespace TaskjooSite.Application.Services.Implementations;

public class ContactFormService(IContactFormRepository contactFormRepository,
    IEmailSenderService emailSenderService,
    IViewRenderService viewRenderService):IContactFormService
{
    #region Filter

    public async Task<AdminFilterContactViewModel> FilterAsync(AdminFilterContactViewModel adminFilter)
    {
        var condition = Filter.GenerateConditions<ContactForm>();
        var order = Filter.GenerateOrders<ContactForm>();

        #region Filter

        if (!string.IsNullOrEmpty(adminFilter.Title))
            condition.Add(u => EF.Functions.Like(u.Subject, $"%{adminFilter.Title}%"));

        if (!string.IsNullOrEmpty(adminFilter.Email))
            condition.Add(u => EF.Functions.Like(u.Email, $"%{adminFilter.Email}%"));

        switch (adminFilter.FilterOrderBy)
        {
            case FilterOrderBy.Ascending:
                order.Add(u => u.CreatedDate);
                break;
            case FilterOrderBy.Descending:

                break;
        }

        switch (adminFilter.DeleteStatus)
        {
            case DeleteStatus.All:
                break;
            case DeleteStatus.Deleted:
                condition.Add(u => u.IsDeleted);
                break;
            case DeleteStatus.NotDeleted:
                condition.Add(u => !u.IsDeleted);
                break;
        }

        switch (adminFilter.ContactUsStatus)
        {
            case ContactUsStatus.All:
                break;
            case ContactUsStatus.InProcess:
                condition.Add(u => u.Answer == null);
                break;
            case ContactUsStatus.IsAnswered:
                condition.Add(u => u.Answer != null);
                break;
        }

        #endregion

        await contactFormRepository.FilterAsync(adminFilter, condition, u => u.MapToContactUsViewModel(), order);

        return adminFilter;
    }

    #endregion

    #region Create

    public async Task<Result> CreateAsync(ClientCreateContactViewModel model)
    {
        var newContactUs = model.MapToContactUs();

        await contactFormRepository.InsertAsync(newContactUs);
        await contactFormRepository.SaveChangesAsync();
        
        return Result.Success(SuccessMessages.MessageSentSuccessfully);
    }

    #endregion

    #region DeleteOrRecoverAsync

    public async Task<Result> DeleteOrRecoverAsync(short id)
    {
        if (id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var contact = await contactFormRepository.GetByIdAsync(id);

        if (contact is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        var result = contactFormRepository.SoftDeleteOrRecover(contact);
        await contactFormRepository.SaveChangesAsync();
        if (result)
            return Result.Success(SuccessMessages.DeleteSuccess);

        return Result.Success(SuccessMessages.RecoverSuccess);
    }

    #endregion

    #region AnswerAsync

    public async Task<Result> AnswerAsync(AdminAnswerContactMessageViewModel model)
    {
        if (model.Id < 1)
            return Result.Failure(ErrorMessages.BadRequestError);

        var contact = await contactFormRepository.GetByIdAsync(model.Id);

        if (contact is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        if (contact.Answer is not null)
            return Result.Failure(ErrorMessages.AlreadyAnsweredThisMessage);
        
        contact.Answer = model.Answer;

        contactFormRepository.Update(contact);
        await contactFormRepository.SaveChangesAsync();
        
        if (contact.Answer is not null)
        {
            var bodyModel = contact.MapToAdminEmailTemplateContactUsViewModel();

            var body = await viewRenderService.RenderToStringAsync("Email/ContactUs", bodyModel);
            if (!string.IsNullOrEmpty(body))
            {
                var newMail = new SendMailRequestDto
                {
                    Body = body,
                    Subject = contact.Subject,
                    To = contact.Email,
                    Title = contact.Subject,
                    From = "تسکجو"
                };
                var result = await emailSenderService.SendAsync(newMail);
            }
        }

        return Result.Success(SuccessMessages.EmailSentSuccessfully);
    }

    #endregion

    #region FillModelForAnswer

    public async Task<Result<AdminAnswerContactMessageViewModel>> FillModelForAnswerAsync(short id)
    {
        if (id < 1)
            return Result.Failure<AdminAnswerContactMessageViewModel>(ErrorMessages.BadRequestError);

        var contact = await contactFormRepository.GetByIdAsync(id);

        if (contact is null)
            return Result.Failure<AdminAnswerContactMessageViewModel>(ErrorMessages.NotFoundError);

        return contact.MapToAdminAnswerContactUsMessageViewModel();
    }

    #endregion
}