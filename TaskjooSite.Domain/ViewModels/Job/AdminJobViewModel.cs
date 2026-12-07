using System.ComponentModel.DataAnnotations;

namespace TaskjooSite.Domain.ViewModels.Admin.Job;

public class AdminJobViewModel
{
    [Display(Name = "شناسه")] public int Id { get; set; }
    
    public string Title { get; set; }
    
    public string ExpireDate { get; set; }   

    public bool IsDeleted { get; set; }
}