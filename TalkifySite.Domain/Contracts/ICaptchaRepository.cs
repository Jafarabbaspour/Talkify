using TalkifySite.Domain.Contracts.Generics;
using TalkifySite.Domain.Models.Captcha;

namespace TalkifySite.Domain.Contracts;

public interface ICaptchaRepository : IEfRepository<Captcha, short>;
