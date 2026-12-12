// shared by every form with a captcha; loading it twice does nothing.
// Provider scripts are loaded from here, so a form added later with innerHTML (the ticket popup) works too.
(() => {
  if (window.talkifyCaptcha) return;
  window.talkifyCaptcha = true;

  const loading = new Map();

  const loadScript = (src) => {
    if (!loading.has(src)) {
      loading.set(src, new Promise((resolve, reject) => {
        const script = document.createElement("script");
        script.src = src;
        script.onload = resolve;
        script.onerror = () => {
          loading.delete(src);
          script.remove();
          reject(new Error(`captcha script could not be loaded: ${src}`));
        };
        document.head.appendChild(script);
      }));
    }
    return loading.get(src);
  };

  const loadRecaptcha = async (render) => {
    await loadScript(`https://www.google.com/recaptcha/api.js?hl=fa&render=${encodeURIComponent(render)}`);
    await new Promise((resolve) => window.grecaptcha.ready(resolve));
  };

  let arCaptchaCount = 0;

  // draws the widgets that are on the page now and are not drawn yet
  const initialize = () => {
    document.querySelectorAll(".captcha-recaptcha-v2:not([data-ready])").forEach(async (box) => {
      box.dataset.ready = "true";
      await loadRecaptcha("explicit");
      window.grecaptcha.render(box, { sitekey: box.dataset.siteKey });
    });

    document.querySelectorAll(".captcha-v3-token:not([data-ready])").forEach((input) => {
      input.dataset.ready = "true";
      loadRecaptcha(input.dataset.siteKey);
    });

    document.querySelectorAll(".site-arcaptcha:not([data-ready])").forEach(async (box) => {
      box.dataset.ready = "true";
      box.id = `arcaptcha-${++arCaptchaCount}`;
      await loadScript("/talkify/js/arcaptcha.min.js");
      window.arcaptcha.render(`#${box.id}`, { site_key: box.dataset.siteKey });
    });
  };

  // new image / math question
  document.addEventListener("click", async (event) => {
    const button = event.target.closest("[data-captcha-refresh-url]");
    if (!button) return;
    event.preventDefault();

    const response = await fetch(button.dataset.captchaRefreshUrl, { cache: "no-store" });
    if (!response.ok) return;

    const holder = document.createElement("template");
    holder.innerHTML = (await response.text()).trim();
    const fresh = holder.content.querySelector(".captcha-wrapper");
    if (fresh) button.closest(".captcha-wrapper").replaceWith(fresh);
  });

  // reCAPTCHA v3 tokens live two minutes, so one is asked for at submit time
  document.addEventListener("submit", async (event) => {
    const form = event.target;
    const input = form.querySelector(".captcha-v3-token");
    if (!input || event.defaultPrevented || form.dataset.captchaReady === "true") return;
    event.preventDefault();

    try {
      await loadRecaptcha(input.dataset.siteKey);
      input.value = await window.grecaptcha.execute(input.dataset.siteKey, { action: input.dataset.action });
    } catch {
      // Google cannot be reached: send without a token, and the server explains why it refused
      input.value = "";
    }

    form.dataset.captchaReady = "true";
    form.requestSubmit();
    form.dataset.captchaReady = "false";
  });

  const start = () => {
    initialize();
    new MutationObserver(initialize).observe(document.body, { childList: true, subtree: true });
  };

  if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", start);
  else start();
})();
