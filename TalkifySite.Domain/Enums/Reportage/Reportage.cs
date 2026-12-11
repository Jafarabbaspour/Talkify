using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Reportage;

public enum ReportageLocation:byte
{
    [Display(Name = "بالای صفحه ")] 
    Top,

    [Display(Name = "پایین صفحه ")]
    Bottom
}

public enum ReportageSection : byte
{
    [Display(Name = "دوره")]
    Course,

    [Display(Name = "مقاله")]
    Blog,

    [Display(Name = "دوره و مقاله")]
    CourseAndBlog
}

public enum FilterReportageLocation 
{
    [Display(Name = "همه")]
    All,

    [Display(Name = "بالای صفحه ")]
    Top,

    [Display(Name = "پایین صفحه ")]
    Bottom
}

public enum FilterReportageSection 
{
    [Display(Name = "همه")]
    All,

    [Display(Name = "دوره")]
    Course,

    [Display(Name = "مقاله")]
    Blog,

    [Display(Name = "دوره و مقاله")]
    CourseAndBlog
}