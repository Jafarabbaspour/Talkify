using System.ComponentModel.DataAnnotations;

namespace TalkifySite.Domain.Enums.Common;

public enum ReactionType:byte
{
    [Display(Name = "لایک")]
    Like,

    [Display(Name = "دیس لایک")]
    DisLike
}