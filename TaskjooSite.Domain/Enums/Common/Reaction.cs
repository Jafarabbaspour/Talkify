using System.ComponentModel.DataAnnotations;

namespace TaskjooSite.Domain.Enums.Common;

public enum ReactionType:byte
{
    [Display(Name = "لایک")]
    Like,

    [Display(Name = "دیس لایک")]
    DisLike
}