using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;
using TalkifySite.Domain.Shared;

namespace TalkifySite.Domain.ViewModels.Admin.AboutUs;

public class ClientAboutViewModel
{
    
   
    public string Title { get; set; }

    public string? Text { get; set; }
    
    public string? TextForFooter { get; set; }
    
    public string? VideoName { get; set; }
    
    public IFormFile? VideoFile { get; set; }
    
    public string? ImageName { get; set; }
    
    public IFormFile? ImageFile { get; set; }

   
   
}