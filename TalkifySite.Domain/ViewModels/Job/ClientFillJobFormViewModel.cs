using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.ViewModels.Client.Job;

public class ClientFillJobFormViewModel
{
    [Display(Name = "شناسه")] 
    public int Id { get; set; }
    
    [Display(Name = "نام و نام خانوادگی")] 

    public string Name { get; set; }
    
    [Display(Name = "شماره تماس")] 
    public string PhoneNumber { get; set; }
    
    [Display(Name = "توضیحات تکمیلی")] 
    public string Description { get; set; }
    
    public int JobOpportunityId { get; set; }

}