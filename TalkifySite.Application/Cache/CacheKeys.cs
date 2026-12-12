namespace TalkifySite.Application.Cache;

public static class CacheKeys
{
    #region Captcha

    public static readonly CacheKey CaptchaSectionPrefix = new("CaptchaSection-");
    public static readonly CacheKey CaptchaSection = new("CaptchaSection-{0}");
    public static readonly CacheKey CaptchaChallengeAnswer = new("CaptchaChallenge-{0}");

    #endregion

    #region Permissions

    public static readonly CacheKey UserRoleMappings = new("UserRoleMappings-{0}");
    
    public static readonly CacheKey RolePermissionMappings = new("RolePermissionMappings");

    #endregion
}