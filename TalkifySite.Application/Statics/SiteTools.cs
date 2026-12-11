namespace TalkifySite.Application.Statics;

public class SiteTools
{
    
  
    #region Google Auth

    public static string GoogleClientId { get; set; }

    public static string GoogleClientSecret { get; set; }
    
    #endregion
    
    #region Data protection

    public static string keyDirectoryServerPath { get; set; } =
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/KeyDirectory/");

    #endregion

}