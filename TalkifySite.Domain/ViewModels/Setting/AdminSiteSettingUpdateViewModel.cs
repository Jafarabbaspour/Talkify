using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using TalkifySite.Domain.Shared;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Domain.ViewModels.Admin.SiteSetting;

public class AdminSiteSettingUpdateViewModel
{
    [Display(Name = "نام سایت")]
    public string SiteName { get; set; }
    [Display(Name = "تصویر Favicon")]
    public string? FaviconName { get; set; }
    [Display(Name = "تصویر Favicon")]
    public IFormFile? FaviconFile { get; set; }
    
    [Display(Name = "لوگو")]
    public string LogoName { get; set; }
    
    [Display(Name = "لوگو")]
    public IFormFile? LogoFile { get; set; }
    
    [Display(Name = "لوگوی فوتر")]
    
    public string? FooterLogoName { get; set; }
    
    [Display(Name = "لوگوی فوتر")]
    public IFormFile? FooterLogoFile { get; set; }
    
    [Display(Name = "تعداد مشتریان")]
    public int? CountOfCustomers { get; set; }
    
    [Display(Name = "شعار سایت")]
    public string? Slogan { get; set; }
    
    [Display(Name = "متن کپی رایت")]
    public string Copyright { get; set; }
    
    [Display(Name = "قوانین و مقررات")]
    public string Rules { get; set; }

    [Display(Name = "حریم خصوصی")]
    public string? Privacy { get; set; }

    [Display(Name = "درصد مالیات بر ارزش افزوده")]
    [Range(0, 100, ErrorMessage = "درصد مالیات باید بین ۰ تا ۱۰۰ باشد.")]
    public decimal TaxPercent { get; set; }

    [Display(Name = "گفتگوی خصوصی بین کاربران فعال باشد")]
    public bool IsUserChatEnabled { get; set; }
    
    [Display(Name = "تصویر روی بنر صفحه اصلی")]
    public string? MainPageImageName { get; set; }
    
    [Display(Name = "تصویر روی بنر صفحه اصلی")]
    public IFormFile? MainPageImageFile { get; set; }
    
}