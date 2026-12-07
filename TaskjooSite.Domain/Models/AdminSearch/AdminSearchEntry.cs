
using TaskjooSite.Domain.Models.Common;

namespace TaskjooSite.Domain.Models.AdminSearch;

public class AdminSearchEntry : MongoDBBaseEntity
{
    public string Title { get; set; }

    public string Url { get; set; }

    public string? PermissionName { get; set; }
    
}