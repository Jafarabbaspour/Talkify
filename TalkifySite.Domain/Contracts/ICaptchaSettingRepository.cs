using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Captcha;

namespace TalkifySite.Domain.Contracts;

public interface ICaptchaSettingRepository : IEfRepository<CaptchaSetting, short>;
