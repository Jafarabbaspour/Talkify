using TalkifySite.Domain.Models.Contact;
using TalkifySite.Domain.ViewModels.Admin.ContactUsInformation;
using TalkifySite.Domain.ViewModels.Client.ContactUsInformation;

namespace TalkifySite.Application.Mappers.ContactMappings;

public static class ContactInformationMapper
{
    
    public static void MapToContactUsInformation(this ContactInfo model, AdminUpdateContactUsInformationViewModel contactUsInformation)
    {
        model.Id = contactUsInformation.Id;
        model.Address = contactUsInformation.Address;
        model.Email = contactUsInformation.Email;
        model.PhoneNumber = contactUsInformation.PhoneNumber;
        model.TimeToContact = contactUsInformation.TimeToContact;
    }

    public static AdminUpdateContactUsInformationViewModel MapToAdminEditContactUsInformationViewModel(this ContactInfo model) =>
        new()
        {
            Id = model.Id,
            Address = model.Address,
            Email = model.Email,
            PhoneNumber = model.PhoneNumber,
            TimeToContact = model.TimeToContact
        };

    public static ClientContactInformationViewModel MapToContactUsInformationViewModel(this ContactInfo model) =>
        new()
        {
            Id = model.Id,
            Address = model.Address,
            Email = model.Email,
            TimeToContact = model.TimeToContact,
            PhoneNumber = model.PhoneNumber,
        };

}