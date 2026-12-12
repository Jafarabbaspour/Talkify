using TalkifySite.Application.Extensions;
using TalkifySite.Application.Seo;
using TalkifySite.Application.Services.Interfaces;
using TalkifySite.Application.Statics;
using TalkifySite.Domain.Contracts;
using TalkifySite.Domain.Models.Seo;
using TalkifySite.Domain.Shared;
using TalkifySite.Domain.ViewModels.Seo;
using Microsoft.AspNetCore.Http;

namespace TalkifySite.Application.Services.Implementations;

public class SeoAdminService(
    SeoCache seoCache,
    ISeoSettingRepository settingRepository,
    ISeoPageRepository pageRepository,
    ISeoRedirectRepository redirectRepository,
    ISeoNotFoundLogRepository notFoundRepository,
    ISeoContentRepository contentRepository) : ISeoAdminService
{
    private const string ImageFolder = "/content/Seo/";
    private const int NotFoundRows = 100;

    // shortcut: the audit reads the newest rows of each content type in one request; page it if the site outgrows this
    private const int AuditContentPerType = 1000;

    private static readonly Dictionary<string, string> NoQuery = [];

    #region Settings

    public async Task<TModel> GetSectionAsync<TModel>(CancellationToken cancellationToken = default)
        where TModel : new()
    {
        var model = new TModel();
        Copy((await seoCache.GetAsync(cancellationToken)).Setting, model);
        return model;
    }

    public async Task<Result> SaveGlobalAsync(SeoGlobalViewModel model,
        CancellationToken cancellationToken = default)
    {
        model.SiteUrl = model.SiteUrl.Trim().TrimEnd('/');
        if (!SeoRules.IsHttpUrl(model.SiteUrl) || new Uri(model.SiteUrl).PathAndQuery != "/")
            return Result.Failure("نشانی اصلی سایت باید مانند https://example.com و بدون مسیر باشد.");

        if (!model.TitleTemplate.Contains("{title}"))
            return Result.Failure("قالب عنوان باید ‎{title}‎ داشته باشد.");

        if (!IsImageAddress(model.DefaultImage))
            return Result.Failure("نشانی تصویر معتبر نیست.");

        if (model.ImageFile is not null)
        {
            var image = await SaveImageAsync(model.ImageFile);
            if (image.IsFailure)
                return Result.Failure(image.Message);
            model.DefaultImage = image.Value;
        }

        return await SaveSettingAsync(model, cancellationToken);
    }

    public async Task<Result> SaveTemplatesAsync(SeoTemplatesViewModel model,
        CancellationToken cancellationToken = default) => await SaveSettingAsync(model, cancellationToken);

    public async Task<Result> SaveTechnicalAsync(SeoTechnicalViewModel model,
        CancellationToken cancellationToken = default)
    {
        var tokens = new[] { model.GoogleVerification, model.BingVerification, model.YandexVerification };
        if (tokens.Any(x => !string.IsNullOrWhiteSpace(x) && !SeoRules.IsVerificationToken(x.Trim())))
            return Result.Failure("کد تأیید فقط مقدار content است، نه کل تگ meta.");

        if (SeoRules.ParseVerifications(model.OtherVerifications) is null)
            return Result.Failure("هر خط کدهای تأیید باید به شکل name=token باشد.");

        if (SeoRules.ValidateJsonLd(model.CustomStructuredData) is { } error)
            return Result.Failure(error);

        if (!IsImageAddress(model.OrganizationLogo))
            return Result.Failure("نشانی لوگو معتبر نیست.");

        return await SaveSettingAsync(model, cancellationToken);
    }

    public async Task<Result> SaveSitemapAsync(SeoSitemapViewModel model,
        CancellationToken cancellationToken = default) => await SaveSettingAsync(model, cancellationToken);

    private async Task<Result> SaveSettingAsync(object model, CancellationToken cancellationToken)
    {
        var setting = await settingRepository.FirstOrDefaultAsync(x => x.Id == 1,
            cancellationToken: cancellationToken);
        if (setting is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        Copy(model, setting);
        settingRepository.Update(setting);
        await settingRepository.SaveChangesAsync(cancellationToken);
        seoCache.Clear();

        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    /// <summary>Copies the properties both objects have; empty text becomes null where the target allows it.</summary>
    private static void Copy(object source, object target)
    {
        var nullability = new System.Reflection.NullabilityInfoContext();

        foreach (var from in source.GetType().GetProperties())
        {
            var to = target.GetType().GetProperty(from.Name);
            if (to is not { CanWrite: true } || to.PropertyType != from.PropertyType || from.Name == "Id")
                continue;

            var value = from.GetValue(source);
            if (value is string text)
                value = !string.IsNullOrWhiteSpace(text) ? text.Trim()
                    : nullability.Create(to).WriteState == System.Reflection.NullabilityState.Nullable ? null : "";

            to.SetValue(target, value);
        }
    }

    private static bool IsImageAddress(string? address) =>
        string.IsNullOrWhiteSpace(address) || SeoRules.IsValidTarget(address.Trim());

    private static async Task<Result<string>> SaveImageAsync(IFormFile file)
    {
        if (!file.IsImage())
            return Result.Failure<string>(ErrorMessages.FileFormatError);

        var name = await file.AddImageToServer(ImageFolder);
        return name.IsFailure ? Result.Failure<string>(name.Message) : ImageFolder + name.Value;
    }

    #endregion

    #region Pages

    public async Task<SeoPageListViewModel> GetPagesAsync(string? search, string? filter,
        CancellationToken cancellationToken = default)
    {
        var snapshot = await seoCache.GetAsync(cancellationToken);
        var rows = await pageRepository.GetAllAsync(x => !x.IsDeleted, cancellationToken);

        var items = rows.OrderByDescending(x => x.IsSystem).ThenBy(x => x.Id).Select(row =>
        {
            var head = Build(snapshot, row, new SeoPageData { Path = row.Path });
            var issues = OwnIssues(row.Title, row.Description);

            return new SeoPageListItemViewModel
            {
                Id = row.Id,
                Name = row.Name,
                Path = row.Path,
                CustomSlug = row.CustomSlug,
                IsSystem = row.IsSystem,
                Indexable = head.Index,
                InSitemap = head.Index && row.IncludeInSitemap,
                // a row for one ad or article may leave fields empty on purpose
                Issues = row.IsSystem && head.Index ? issues : []
            };
        });

        filter = string.IsNullOrWhiteSpace(filter) ? "all" : filter;
        items = filter switch
        {
            "indexed" => items.Where(x => x.Indexable),
            "noindex" => items.Where(x => !x.Indexable),
            "issues" => items.Where(x => x.Issues.Count > 0),
            "custom" => items.Where(x => !x.IsSystem),
            _ => items
        };

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim();
            items = items.Where(x => x.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                                     x.Path.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                                     (x.CustomSlug?.Contains(text, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        return new SeoPageListViewModel { Search = search, Filter = filter, Items = items.ToList() };
    }

    private static List<string> OwnIssues(string? title, string? description)
    {
        var issues = new List<string>();
        if (string.IsNullOrWhiteSpace(title))
            issues.Add("بدون عنوان");
        if (string.IsNullOrWhiteSpace(description))
            issues.Add("بدون توضیحات");
        else if (description.Length is < SeoRules.MinDescriptionLength or > SeoRules.MaxDescriptionLength)
            issues.Add("طول توضیحات نامناسب");
        return issues;
    }

    public async Task<Result<SeoPageEditViewModel>> GetPageAsync(int id, string? path = null,
        CancellationToken cancellationToken = default)
    {
        var model = new SeoPageEditViewModel();

        if (id == 0 && !string.IsNullOrWhiteSpace(path))
        {
            model.Path = SeoRules.NormalizePath(path);
            model.Name = model.Path;
            var existing = await pageRepository.FirstOrDefaultAsync(x => x.Path == model.Path,
                cancellationToken: cancellationToken);
            id = existing?.Id ?? 0;
        }

        if (id > 0)
        {
            var row = await pageRepository.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted,
                cancellationToken: cancellationToken);
            if (row is null)
                return Result.Failure<SeoPageEditViewModel>(ErrorMessages.NotFoundError);

            Copy(row, model);
            model.Id = row.Id;
        }
        else
        {
            // a row added for one address overrides the page; it joins the sitemap only when asked
            model.IncludeInSitemap = false;
        }

        await FillPreviewAsync(model, cancellationToken);
        return model;
    }

    public async Task FillPreviewAsync(SeoPageEditViewModel model, CancellationToken cancellationToken = default)
    {
        var snapshot = await seoCache.GetAsync(cancellationToken);
        var path = SeoRules.NormalizePath(model.Path);

        model.SiteUrl = snapshot.Setting.SiteUrl;
        model.Preview = Build(snapshot, snapshot.Pages.GetValueOrDefault(path), new SeoPageData { Path = path });
    }

    public async Task<Result> SavePageAsync(SeoPageEditViewModel model,
        CancellationToken cancellationToken = default)
    {
        var row = model.Id > 0
            ? await pageRepository.FirstOrDefaultAsync(x => x.Id == model.Id && !x.IsDeleted,
                cancellationToken: cancellationToken)
            : new SeoPage();
        if (row is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        if (row.IsSystem)
            model.Path = row.Path;
        else
        {
            model.Path = SeoRules.NormalizePath(model.Path);
            if (model.Path == "/" || SeoRules.IsProtectedPath(model.Path))
                return Result.Failure("این مسیر قابل مدیریت نیست.");
        }

        if (await pageRepository.AnyAsync(x => x.Id != row.Id && x.Path == model.Path, cancellationToken))
            return Result.Failure(string.Format(ErrorMessages.AlreadyExistError, "مسیر صفحه"));

        var slug = string.IsNullOrWhiteSpace(model.CustomSlug) ? null : SeoRules.NormalizePath(model.CustomSlug);
        if (slug == model.Path)
            slug = null;

        if (slug is not null)
        {
            // only the fixed list pages can be renamed; content keeps its slug in its own module
            if (!row.IsSystem || row.Path == "/" || row.Path.StartsWith("/property-ads/map/") ||
                SeoRules.IsProtectedPath(row.Path))
                return Result.Failure("نشانی این صفحه قابل تغییر نیست.");

            if (!SeoRules.IsValidCustomSlug(slug))
                return Result.Failure("نشانی جدید معتبر نیست یا متعلق به بخش دیگری از سایت است.");

            if (await pageRepository.AnyAsync(x => x.Id != row.Id && (x.Path == slug || x.CustomSlug == slug),
                    cancellationToken))
                return Result.Failure(string.Format(ErrorMessages.AlreadyExistError, "نشانی جدید"));
        }

        if (!string.IsNullOrWhiteSpace(model.CanonicalUrl) && !SeoRules.IsValidTarget(model.CanonicalUrl.Trim()))
            return Result.Failure("نشانی canonical باید مسیر سایت یا نشانی کامل http باشد.");

        if (!IsImageAddress(model.Image))
            return Result.Failure("نشانی تصویر معتبر نیست.");

        if (SeoRules.ValidateJsonLd(model.StructuredData) is { } error)
            return Result.Failure(error);

        if (model.ImageFile is not null)
        {
            var image = await SaveImageAsync(model.ImageFile);
            if (image.IsFailure)
                return Result.Failure(image.Message);
            model.Image = image.Value;
        }

        var isSystem = row.IsSystem;
        var oldPublicPath = row.CustomSlug ?? row.Path;
        model.CustomSlug = slug;
        Copy(model, row);
        row.IsSystem = isSystem;

        if (row.Id == 0)
            await pageRepository.InsertAsync(row, cancellationToken);
        else
            pageRepository.Update(row);

        await pageRepository.SaveChangesAsync(cancellationToken);

        var publicPath = row.CustomSlug ?? row.Path;
        if (isSystem && oldPublicPath != publicPath)
        {
            // the new address must answer itself, so no redirect may start there
            await RemoveRedirectFromAsync(publicPath, cancellationToken);
            // the real path redirects by itself while a slug is set; only a dropped slug needs a stored rule
            if (oldPublicPath != row.Path)
                await PointAsync(oldPublicPath, publicPath, cancellationToken);
        }

        seoCache.Clear();
        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    public async Task<Result> DeletePageAsync(int id, CancellationToken cancellationToken = default)
    {
        var row = await pageRepository.FirstOrDefaultAsync(x => x.Id == id, cancellationToken: cancellationToken);
        if (row is null || row.IsSystem)
            return Result.Failure(ErrorMessages.NotFoundError);

        // a real delete: the unique path must be free for a new row
        pageRepository.Delete(row);
        await pageRepository.SaveChangesAsync(cancellationToken);
        seoCache.Clear();

        return Result.Success(SuccessMessages.DeleteSuccess);
    }

    #endregion

    #region Redirects

    public async Task<SeoRedirectsPageViewModel> GetRedirectsAsync(string? search,
        CancellationToken cancellationToken = default)
    {
        var redirects = await redirectRepository.GetAllAsync(x => !x.IsDeleted, cancellationToken);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim();
            redirects = redirects.Where(x => x.FromPath.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                                             x.ToUrl.Contains(text, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        return new SeoRedirectsPageViewModel
        {
            Search = search,
            Redirects = redirects.OrderByDescending(x => x.Id).Select(x => new SeoRedirectRowViewModel
            {
                Id = x.Id, FromPath = x.FromPath, ToUrl = x.ToUrl, StatusCode = x.StatusCode,
                IsActive = x.IsActive, HitCount = x.HitCount, LastHitDate = x.LastHitDate
            }).ToList(),
            NotFound = (await notFoundRepository.GetTopAsync(NotFoundRows, cancellationToken))
                .Select(x => new SeoNotFoundRowViewModel
                {
                    Id = x.Id, Path = x.Path, Referrer = x.Referrer, HitCount = x.HitCount,
                    LastHitDate = x.LastHitDate
                }).ToList()
        };
    }

    public async Task<Result> SaveRedirectAsync(SeoRedirectViewModel model,
        CancellationToken cancellationToken = default)
    {
        if (model.StatusCode is not (301 or 302))
            return Result.Failure("نوع تغییر مسیر باید ۳۰۱ یا ۳۰۲ باشد.");

        var from = SeoRules.NormalizePath(Uri.UnescapeDataString(model.FromPath));
        var to = model.ToUrl.Trim();

        if (from == "/" || SeoRules.IsProtectedPath(from))
            return Result.Failure("صفحه‌ی اصلی، پنل‌ها، ورود و فایل‌های سایت قابل تغییر مسیر نیستند.");

        if (!SeoRules.IsValidTarget(to))
            return Result.Failure("نشانی جدید باید با / شروع شود یا نشانی کامل http باشد.");

        var snapshot = await seoCache.GetAsync(cancellationToken);
        var target = TargetPath(to, snapshot.Setting.SiteUrl);

        if (target == from)
            return Result.Failure("نشانی قدیمی و جدید یکی هستند.");

        var others = await redirectRepository.GetAllAsync(x => !x.IsDeleted && x.Id != model.Id, cancellationToken);

        if (others.Any(x => x.FromPath == from))
            return Result.Failure(string.Format(ErrorMessages.AlreadyExistError, "این نشانی قدیمی"));

        if (model.IsActive)
        {
            // no chains and no loops: a redirect always points at the final address
            if (target is not null && (others.Any(x => x.IsActive && x.FromPath == target) ||
                                       snapshot.Pages.TryGetValue(target, out var page) && page.CustomSlug != null))
                return Result.Failure("نشانی جدید خودش تغییر مسیر دارد؛ نشانی نهایی را وارد کنید.");

            if (others.Any(x => x.IsActive && TargetPath(x.ToUrl, snapshot.Setting.SiteUrl) == from))
                return Result.Failure("تغییر مسیر دیگری به این نشانی می‌رسد؛ ابتدا مقصد آن را اصلاح کنید.");

            if (snapshot.CustomSlugs.ContainsKey(from))
                return Result.Failure("این نشانی، نشانی فعلی یکی از صفحه‌های سایت است.");
        }

        var row = model.Id > 0
            ? await redirectRepository.FirstOrDefaultAsync(x => x.Id == model.Id,
                cancellationToken: cancellationToken)
            : new SeoRedirect();
        if (row is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        row.FromPath = from;
        row.ToUrl = to;
        row.StatusCode = model.StatusCode;
        row.IsActive = model.IsActive;

        if (row.Id == 0)
            await redirectRepository.InsertAsync(row, cancellationToken);
        else
            redirectRepository.Update(row);

        await redirectRepository.SaveChangesAsync(cancellationToken);

        // the broken address is handled now
        var broken = await notFoundRepository.FirstOrDefaultAsync(x => x.Path == from,
            cancellationToken: cancellationToken);
        if (broken is not null)
        {
            notFoundRepository.Delete(broken);
            await notFoundRepository.SaveChangesAsync(cancellationToken);
        }

        seoCache.Clear();
        return Result.Success(SuccessMessages.UpdateSuccessfullyDone);
    }

    /// <summary>The site path a target stands for; null for another site.</summary>
    private static string? TargetPath(string target, string siteUrl)
    {
        if (target.StartsWith('/'))
            return SeoRules.NormalizePath(Uri.UnescapeDataString(target));

        return Uri.TryCreate(target, UriKind.Absolute, out var uri) &&
               uri.Host.Equals(new Uri(siteUrl).Host, StringComparison.OrdinalIgnoreCase)
            ? SeoRules.NormalizePath(Uri.UnescapeDataString(uri.AbsolutePath))
            : null;
    }

    public async Task<Result> DeleteRedirectAsync(int id, CancellationToken cancellationToken = default)
    {
        var row = await redirectRepository.FirstOrDefaultAsync(x => x.Id == id,
            cancellationToken: cancellationToken);
        if (row is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        redirectRepository.Delete(row);
        await redirectRepository.SaveChangesAsync(cancellationToken);
        seoCache.Clear();

        return Result.Success(SuccessMessages.DeleteSuccess);
    }

    public async Task<Result> DeleteNotFoundAsync(int id, CancellationToken cancellationToken = default)
    {
        var row = await notFoundRepository.FirstOrDefaultAsync(x => x.Id == id,
            cancellationToken: cancellationToken);
        if (row is null)
            return Result.Failure(ErrorMessages.NotFoundError);

        notFoundRepository.Delete(row);
        await notFoundRepository.SaveChangesAsync(cancellationToken);

        return Result.Success(SuccessMessages.DeleteSuccess);
    }

    public async Task RegisterUrlChangeAsync(string oldPath, string newPath,
        CancellationToken cancellationToken = default)
    {
        oldPath = SeoRules.NormalizePath(oldPath);
        newPath = SeoRules.NormalizePath(newPath);
        if (oldPath == newPath)
            return;

        // renamed back: the new address must stop redirecting
        await RemoveRedirectFromAsync(newPath, cancellationToken);
        await PointAsync(oldPath, newPath, cancellationToken);

        var row = await pageRepository.FirstOrDefaultAsync(x => x.Path == oldPath && !x.IsSystem,
            cancellationToken: cancellationToken);
        if (row is not null && !await pageRepository.AnyAsync(x => x.Path == newPath, cancellationToken))
        {
            row.Path = newPath;
            pageRepository.Update(row);
            await pageRepository.SaveChangesAsync(cancellationToken);
        }

        seoCache.Clear();
    }

    private async Task RemoveRedirectFromAsync(string path, CancellationToken cancellationToken)
    {
        var row = await redirectRepository.FirstOrDefaultAsync(x => x.FromPath == path,
            cancellationToken: cancellationToken);
        if (row is null)
            return;

        redirectRepository.Delete(row);
        await redirectRepository.SaveChangesAsync(cancellationToken);
    }

    /// <summary>A permanent redirect, and everything that pointed at the old address now points at the new one.</summary>
    private async Task PointAsync(string from, string to, CancellationToken cancellationToken)
    {
        var all = await redirectRepository.GetAllAsync(x => !x.IsDeleted, cancellationToken);

        foreach (var older in all.Where(x => x.ToUrl.StartsWith('/') && SeoRules.NormalizePath(x.ToUrl) == from))
        {
            older.ToUrl = to;
            redirectRepository.Update(older);
        }

        var row = all.FirstOrDefault(x => x.FromPath == from);
        if (row is null)
        {
            await redirectRepository.InsertAsync(new SeoRedirect { FromPath = from, ToUrl = to },
                cancellationToken);
        }
        else
        {
            row.ToUrl = to;
            row.StatusCode = 301;
            row.IsActive = true;
            redirectRepository.Update(row);
        }

        await redirectRepository.SaveChangesAsync(cancellationToken);
    }

    #endregion

    #region Audit

    public async Task<SeoAuditViewModel> AuditAsync(string? search, string? filter,
        CancellationToken cancellationToken = default)
    {
        var snapshot = await seoCache.GetAsync(cancellationToken);
        var pages = new List<(SeoAuditPageViewModel Page, SeoHeadViewModel Head)>();

        void Check(string name, string kind, SeoPageData data, SeoPage? row, bool ownDescription)
        {
            var head = Build(snapshot, row, data);
            var path = SeoRules.NormalizePath(data.Path);
            var item = new SeoAuditPageViewModel
            {
                Name = name, Kind = kind, Path = row?.CustomSlug ?? path, PageId = row?.Id,
                Title = head.Title, Description = head.Description, Indexable = head.Index
            };

            if (SeoRules.ValidateJsonLd(row?.StructuredData) is { } jsonError)
                item.Issues.Add(new(SeoIssueLevel.Error, jsonError));

            if (!string.IsNullOrWhiteSpace(row?.CanonicalUrl))
            {
                if (!SeoRules.IsValidTarget(row.CanonicalUrl))
                    item.Issues.Add(new(SeoIssueLevel.Error, "نشانی canonical معتبر نیست."));
                else if (TargetPath(row.CanonicalUrl, snapshot.Setting.SiteUrl) is not { } target)
                    item.Issues.Add(new(SeoIssueLevel.Notice, "canonical به سایت دیگری اشاره می‌کند."));
                else if (snapshot.Redirects.ContainsKey(target))
                    item.Issues.Add(new(SeoIssueLevel.Error, "canonical به نشانی‌ای می‌رسد که تغییر مسیر دارد."));
            }

            if (head.Index)
            {
                if (!ownDescription)
                    item.Issues.Add(new(SeoIssueLevel.Error, "توضیحات اختصاصی ندارد و متن پیش‌فرض سایت استفاده می‌شود."));
                else if (head.Description.Length < SeoRules.MinDescriptionLength)
                    item.Issues.Add(new(SeoIssueLevel.Warning, $"توضیحات کوتاه است ({head.Description.Length} نویسه)."));
                else if (head.Description.Length > SeoRules.MaxDescriptionLength)
                    item.Issues.Add(new(SeoIssueLevel.Warning, $"توضیحات بلند است ({head.Description.Length} نویسه)."));

                if (head.Title.Length < SeoRules.MinTitleLength)
                    item.Issues.Add(new(SeoIssueLevel.Warning, $"عنوان کوتاه است ({head.Title.Length} نویسه)."));
                else if (head.Title.Length > SeoRules.MaxTitleLength)
                    item.Issues.Add(new(SeoIssueLevel.Warning, $"عنوان بلند است ({head.Title.Length} نویسه)."));

                if (head.Image is null)
                    item.Issues.Add(new(SeoIssueLevel.Warning, "تصویر اشتراک‌گذاری ندارد."));
                else if (data.ContentType is not null && data.Image is null && string.IsNullOrWhiteSpace(row?.Image))
                    item.Issues.Add(new(SeoIssueLevel.Notice, "تصویر ندارد؛ تصویر پیش‌فرض سایت استفاده می‌شود."));
            }

            pages.Add((item, head));
        }

        foreach (var row in snapshot.Pages.Values.Where(x => x.IsSystem).OrderBy(x => x.Id))
            Check(row.Name, "صفحه", new SeoPageData { Path = row.Path }, row,
                !string.IsNullOrWhiteSpace(row.Description));

        foreach (var type in Enum.GetValues<SeoContentType>())
        {
            var kind = type == SeoContentType.Blog ? "مقاله" : "راهنما";

            foreach (var content in await contentRepository.GetPublishedAsync(type, AuditContentPerType,
                         cancellationToken))
            {
                var data = content.ToPageData();
                var row = snapshot.Pages.GetValueOrDefault(SeoRules.NormalizePath(data.Path));
                var own = !string.IsNullOrWhiteSpace(row?.Description) || !string.IsNullOrWhiteSpace(content.Summary);
                Check(content.Title, kind, data, row, own);
            }
        }

        var indexable = pages.Where(x => x.Head.Index).ToList();
        FlagDuplicates(indexable, x => x.Title, "عنوان تکراری است");
        FlagDuplicates(indexable, x => x.Description, "توضیحات تکراری است");

        var model = new SeoAuditViewModel
        {
            Search = search,
            Filter = string.IsNullOrWhiteSpace(filter) ? "all" : filter,
            CheckedCount = pages.Count,
            IndexableCount = indexable.Count,
            ErrorCount = pages.Sum(x => x.Page.Issues.Count(i => i.Level == SeoIssueLevel.Error)),
            WarningCount = pages.Sum(x => x.Page.Issues.Count(i => i.Level == SeoIssueLevel.Warning)),
            Score = indexable.Count == 0
                ? 0
                : indexable.Count(x => x.Page.Issues.All(i => i.Level == SeoIssueLevel.Notice)) * 100 / indexable.Count,
            SiteIssues = SiteIssues(snapshot.Setting, snapshot.Business)
        };

        // the table lists what needs work
        var list = pages.Select(x => x.Page).Where(x => x.Issues.Count > 0);
        list = model.Filter switch
        {
            "error" => list.Where(x => x.Issues.Any(i => i.Level == SeoIssueLevel.Error)),
            "warning" => list.Where(x => x.Issues.Any(i => i.Level == SeoIssueLevel.Warning)),
            _ => list
        };

        if (!string.IsNullOrWhiteSpace(search))
        {
            var text = search.Trim();
            list = list.Where(x => x.Name.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                                   x.Path.Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        model.Pages = list.OrderBy(x => x.Issues.Min(i => i.Level)).ToList();
        return model;
    }

    private static void FlagDuplicates(List<(SeoAuditPageViewModel Page, SeoHeadViewModel Head)> pages,
        Func<SeoHeadViewModel, string> field, string message)
    {
        foreach (var group in pages.GroupBy(x => field(x.Head), StringComparer.OrdinalIgnoreCase)
                     .Where(x => x.Count() > 1 && x.Key.Length > 0))
        foreach (var (page, _) in group)
        {
            var other = group.First(x => x.Page != page).Page.Path;
            page.Issues.Add(new(SeoIssueLevel.Warning, $"{message} (مانند {other})."));
        }
    }

    private static List<SeoIssue> SiteIssues(SeoSetting setting, SeoBusinessInfo business)
    {
        var issues = new List<SeoIssue>();

        if (new Uri(setting.SiteUrl).IsLoopback)
            issues.Add(new(SeoIssueLevel.Error, "نشانی اصلی سایت هنوز localhost است؛ دامنه‌ی واقعی را در «تنظیمات کلی» ثبت کنید."));
        if (!setting.SiteUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            issues.Add(new(SeoIssueLevel.Error, "نشانی اصلی سایت با https نیست."));
        if (!setting.DefaultRobotsIndex)
            issues.Add(new(SeoIssueLevel.Error, "ایندکس پیش‌فرض سایت خاموش است."));
        if (SeoRules.BlocksWholeSite(setting.RobotsTxt))
            issues.Add(new(SeoIssueLevel.Error, "robots.txt همه‌ی سایت را برای ربات‌ها بسته است."));
        if (!setting.SitemapEnabled)
            issues.Add(new(SeoIssueLevel.Error, "نقشه‌ی سایت خاموش است."));
        if (string.IsNullOrWhiteSpace(setting.DefaultImage))
            issues.Add(new(SeoIssueLevel.Warning, "تصویر پیش‌فرض اشتراک‌گذاری تنظیم نشده است."));
        if (string.IsNullOrWhiteSpace(setting.GoogleVerification))
            issues.Add(new(SeoIssueLevel.Notice,
                "کد Google Search Console ثبت نشده (اگر مالکیت را با DNS تأیید کرده‌اید، لازم نیست)."));
        if (setting.EnableLocalBusinessSchema && string.IsNullOrWhiteSpace(business.Address))
            issues.Add(new(SeoIssueLevel.Warning,
                "کسب‌وکار محلی روشن است ولی در اطلاعات تماس نشانی ثبت نشده؛ داده‌ی آن نمایش داده نمی‌شود."));
        if (SeoRules.ValidateJsonLd(setting.CustomStructuredData) is { } error)
            issues.Add(new(SeoIssueLevel.Error, error));

        return issues;
    }

    #endregion

    private static SeoHeadViewModel Build(SeoSnapshot snapshot, SeoPage? row, SeoPageData data) =>
        SeoHeadBuilder.Build(snapshot.Setting, row, data, snapshot.Business, NoQuery);
}
