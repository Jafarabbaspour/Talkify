using TalkifySite.Data.Context;
using TalkifySite.Data.Repositories.Generics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Captcha;

namespace TalkifySite.Data.Repositories;

public class CaptchaRepository(TalkifySiteDbContext context)
    : EfRepository<Captcha, short>(context), ICaptchaRepository;

public class CaptchaSettingRepository(TalkifySiteDbContext context)
    : EfRepository<CaptchaSetting, short>(context), ICaptchaSettingRepository;
