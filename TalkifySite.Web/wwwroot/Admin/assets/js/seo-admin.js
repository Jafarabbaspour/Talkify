// SEO admin forms: character counters and the search / social previews.
(function () {
    'use strict';

    // data-seo-count="min-max" on an input or textarea shows its length and whether it fits
    document.querySelectorAll('[data-seo-count]').forEach(function (input) {
        var range = input.dataset.seoCount.split('-').map(Number);
        var counter = document.createElement('small');
        counter.className = 'd-block mt-1';
        counter.setAttribute('aria-live', 'polite');
        input.insertAdjacentElement('afterend', counter);

        function update() {
            var length = input.value.trim().length;
            var fits = length >= range[0] && length <= range[1];
            counter.textContent = length === 0
                ? 'خالی: مقدار پیش‌فرض استفاده می‌شود'
                : length + ' نویسه (پیشنهادی ' + range[0] + ' تا ' + range[1] + ')';
            counter.className = 'd-block mt-1 ' + (length === 0 ? 'text-muted' : fits ? 'text-success' : 'text-warning');
        }

        input.addEventListener('input', update);
        update();
    });

    var preview = document.querySelector('[data-seo-preview]');
    if (!preview) return;

    function field(name) {
        var input = document.querySelector('[name="' + name + '"]');
        return input ? input.value.trim() : '';
    }

    function show(name, text) {
        preview.querySelector('[data-preview="' + name + '"]').textContent = text;
    }

    function render() {
        var site = preview.dataset;
        var template = field('TitleTemplate');
        var siteName = field('SiteName');
        var name = field('Title');
        var title = name
            ? (template && siteName && name.indexOf(siteName) < 0
                ? template.replace('{title}', name).replace('{site}', siteName)
                : withSite(name))
            : field('DefaultTitle') || site.title;
        var description = field('Description') || field('DefaultDescription') || site.description;

        show('title', title);
        show('description', description.length > 160 ? description.slice(0, 159) + '…' : description);
        show('og-title', field('OgTitle') || title);
        show('og-description', field('OgDescription') || description);

        var origin = (field('SiteUrl') || preview.closest('[data-site-url]')?.dataset.siteUrl || '').replace(/\/$/, '');
        var path = field('CustomSlug') || field('Path');
        var url = field('CanonicalUrl') || (origin ? origin + (path ? '/' + path.replace(/^\//, '') : '/') : '');
        if (url) show('url', url);

        var image = field('Image') || field('DefaultImage') || site.image;
        var img = preview.querySelector('[data-preview="image"]');
        if (img.getAttribute('src') !== image) img.setAttribute('src', image || '');
        img.hidden = !image;
    }

    // the page form: the site name template is applied on the server, mirrored here
    function withSite(name) {
        var holder = preview.closest('[data-title-template]');
        if (!holder || name.indexOf(holder.dataset.siteName) >= 0) return name;
        return holder.dataset.titleTemplate.replace('{title}', name).replace('{site}', holder.dataset.siteName);
    }

    document.addEventListener('input', render);
    render();
})();
