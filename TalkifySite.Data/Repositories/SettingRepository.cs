using TalkifySite.Data.Context;
using TalkifySite.Domain.Contracts;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Models.Setting;

namespace TalkifySite.Data.Repositories;

public class SettingRepository(TalkifySiteDbContext context):EfRepository<Setting>(context),ISettingRepository
{
    
}