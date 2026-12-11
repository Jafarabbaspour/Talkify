using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Domain.ViewModels.License;

public class UpdateOptionOfSoftwareViewModel
{
    public int Id { get; set; }
    [Display(Name="عنوان ")]
    public string Name { get; set; }
    [Display(Name="توضیح کوتاه ")]
    public string? ShortDescription { get; set; }
    [Display(Name="توضیحات تکمیلی ")]
    public string? AdditionalInfo { get; set; }
    public int PlanItemId{ get; set; }
}