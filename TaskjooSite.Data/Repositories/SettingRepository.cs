using TaskjooSite.Data.Context;
using TaskjooSite.Domain.Contracts;
using TaskjooSite.Data.Repositories.Generics;
using TaskjooSite.Domain.Models.Setting;

namespace TaskjooSite.Data.Repositories;

public class SettingRepository(TaskjooSiteDbContext context):EfRepository<Setting>(context),ISettingRepository
{
    
}