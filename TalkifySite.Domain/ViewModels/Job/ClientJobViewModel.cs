using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.ViewModels.Client.Job;

public class ClientJobViewModel
{
    [Display(Name = "شناسه")] public int Id { get; set; }
    
    [Display(Name = "عنوان")]
    public string Title { get; set; }

    public string Slug { get; set; }
    
    [Display(Name = "توضیحات")]
    public string Description { get; set; }
    
    [Display(Name = "تاریخ انقضا")]
    public string ExpireDate { get; set; }   
}