// Parts shared by the visitor widget and the admin support room: requests, message thread, composer.
(() => {
  const MAX_TEXT = 2000;
  const MAX_IMAGE_BYTES = 5 * 1024 * 1024;
  const MAX_FILE_BYTES = 10 * 1024 * 1024;
  const IMAGE_EXTENSIONS = [".jpg", ".jpeg", ".png", ".webp", ".gif"];
  const FILE_EXTENSIONS = [".pdf", ".doc", ".docx", ".xls", ".xlsx", ".txt", ".zip", ".rar"];
  const CONNECTION_ERROR = "ارتباط با سرور برقرار نشد.";

  const digits = (value) => String(value ?? "").replace(/\d/g, (d) => "۰۱۲۳۴۵۶۷۸۹"[d]);
  const timeOf = (value) => new Intl.DateTimeFormat("fa-IR", { hour: "2-digit", minute: "2-digit" }).format(new Date(value));
  const dayLabel = (value) => {
    const date = new Date(value);
    if (date.toDateString() === new Date().toDateString()) return "امروز";
    if (date.toDateString() === new Date(Date.now() - 86400000).toDateString()) return "دیروز";
    return new Intl.DateTimeFormat("fa-IR", { day: "numeric", month: "long", year: "numeric" }).format(date);
  };
  const sizeLabel = (bytes) => bytes >= 1024 * 1024
    ? `${digits((bytes / 1024 / 1024).toFixed(1))} مگابایت`
    : `${digits(Math.max(1, Math.round(bytes / 1024)))} کیلوبایت`;

  const element = (tag, className, text) => {
    const node = document.createElement(tag);
    if (className) node.className = className;
    if (text !== undefined) node.textContent = text;
    return node;
  };

  /** Always resolves to { success, ... }; `status` is set when the server did not answer with JSON. */
  const request = async (url, { body, token } = {}) => {
    try {
      const response = await fetch(url, {
        method: body ? "POST" : "GET",
        credentials: "same-origin",
        cache: "no-store",
        headers: { Accept: "application/json", ...(token ? { RequestVerificationToken: token } : {}) },
        body
      });
      if (response.status === 429) return { success: false, status: 429, error: "تعداد پیام‌ها زیاد است؛ کمی بعد دوباره تلاش کنید." };
      // a redirect means the session ended
      if (!response.ok || response.redirected) return { success: false, status: response.status, error: CONNECTION_ERROR };
      return await response.json();
    } catch {
      return { success: false, error: CONNECTION_ERROR };
    }
  };

  let signalRLoading = null;
  const loadSignalR = () => {
    if (window.signalR) return Promise.resolve();
    signalRLoading ??= new Promise((resolve, reject) => {
      const script = element("script");
      script.src = "/Common/lib/microsoft-signalr/signalr.min.js";
      script.onload = resolve;
      script.onerror = () => { signalRLoading = null; script.remove(); reject(new Error("signalr")); };
      document.head.append(script);
    });
    return signalRLoading;
  };

  /**
   * One message list. `mineIsAdmin` says which side this screen is.
   * `open(fetchPage)` shows a conversation; fetchPage(beforeId) resolves to a page or null.
   * A later open() or reset() discards the answers of an earlier one, so chats never mix.
   */
  const createThread = (list, { mineIsAdmin, emptyText, onEdit = null }) => {
    const messages = new Map();
    let fetchPage = null;
    let generation = 0;
    let hasMore = false;
    let loadingOlder = false;

    const isMine = (message) => message.fromAdmin === mineIsAdmin;
    const nearBottom = () => list.scrollHeight - list.scrollTop - list.clientHeight < 80;
    const toBottom = () => { list.scrollTop = list.scrollHeight; };

    const bubble = (message) => {
      const mine = isMine(message);
      const node = element("article", `sc-msg ${mine ? "is-mine" : "is-theirs"}`);

      if (message.isVoice && message.fileUrl && window.ChitVoice) {
        node.append(window.ChitVoice.player({ url: message.fileUrl, seconds: message.voiceSeconds }));
      } else if (message.fileUrl) {
        const link = element("a", message.isImage ? "sc-image-link" : "sc-file");
        link.href = message.fileUrl;
        if (message.isImage) {
          link.target = "_blank";
          link.rel = "noopener";
          const image = element("img");
          image.src = message.fileUrl;
          image.alt = message.fileName || "تصویر ارسال‌شده";
          const stick = nearBottom();
          image.addEventListener("load", () => { if (stick) toBottom(); });
          link.append(image);
        } else {
          link.download = message.fileName || "";
          const name = element("span", "sc-file-name", message.fileName);
          name.dir = "auto";
          link.append(element("span", "sc-file-icon", "📎"), name, element("small", "", sizeLabel(message.fileSize)));
        }
        node.append(link);
      }

      if (message.text) {
        const text = element("p", "", message.text);
        text.dir = "auto";
        node.append(text);
      }

      // only the owner of a text message gets the pencil (the server checks again)
      const editable = onEdit && mine && message.text && !message.isVoice;

      const meta = element("span", "sc-meta");
      const time = element("time", "", timeOf(message.createdAt));
      time.dateTime = message.createdAt;
      if (editable) {
        const pencil = element("button", "sc-edit", "ویرایش");
        pencil.type = "button";
        pencil.title = "ویرایش پیام";
        pencil.addEventListener("click", () => startEdit(node, message));
        meta.append(pencil);
      }
      if (message.editedAt) meta.append(element("span", "sc-edited", "ویرایش‌شده"));
      meta.append(time);
      if (mine) {
        const tick = element("span", message.readAt ? "sc-tick is-read" : "sc-tick", message.readAt ? "✓✓" : "✓");
        tick.title = message.readAt ? "خوانده شد" : "ارسال شد";
        meta.append(tick);
      }
      node.append(meta);
      return node;
    };

    const startEdit = (node, message) => {
      const text = node.querySelector("p");
      if (!text || node.querySelector(".sc-edit-box")) return;
      const box = element("div", "sc-edit-box");
      const field = element("textarea");
      field.value = message.text;
      field.rows = Math.min(6, message.text.split("\n").length + 1);
      field.dir = "auto";
      field.maxLength = 2000;
      field.setAttribute("aria-label", "ویرایش پیام");
      const error = element("small", "sc-edit-error");
      error.hidden = true;
      const save = element("button", "sc-edit-save", "ذخیره");
      const cancel = element("button", "sc-edit-cancel", "انصراف");
      save.type = cancel.type = "button";
      const close = () => render(true);
      cancel.addEventListener("click", close);
      save.addEventListener("click", async () => {
        const value = field.value.trim();
        if (!value) { error.textContent = "متن پیام خالی است."; error.hidden = false; return; }
        if (value === message.text) return close();
        save.disabled = true;
        const result = await onEdit(message, value);
        save.disabled = false;
        if (result?.success) return; // the new text arrives through update()
        error.textContent = result?.error || CONNECTION_ERROR;
        error.hidden = false;
      });
      field.addEventListener("keydown", (e) => {
        if (e.key === "Escape") close();
        if (e.key === "Enter" && (e.ctrlKey || e.metaKey)) save.click();
      });
      box.append(field, error, element("span", "sc-edit-actions", ""));
      box.lastChild.append(save, cancel);
      text.replaceWith(box);
      field.focus();
    };

    const render = (keepScroll) => {
      const fromBottom = list.scrollHeight - list.scrollTop;
      const nodes = [];

      if (hasMore) {
        const older = element("button", "sc-older", "پیام‌های قدیمی‌تر");
        older.type = "button";
        older.addEventListener("click", loadOlder);
        nodes.push(older);
      }

      let lastDay = null;
      [...messages.values()].sort((a, b) => a.id - b.id).forEach((message) => {
        const day = new Date(message.createdAt).toDateString();
        if (day !== lastDay) {
          nodes.push(element("div", "sc-day", dayLabel(message.createdAt)));
          lastDay = day;
        }
        nodes.push(bubble(message));
      });

      if (!messages.size) nodes.push(element("p", "sc-empty", emptyText));

      list.replaceChildren(...nodes);
      list.scrollTop = keepScroll ? list.scrollHeight - fromBottom : list.scrollHeight;
    };

    const loadOlder = async () => {
      if (!hasMore || loadingOlder || !fetchPage || !messages.size) return;
      loadingOlder = true;
      const current = generation;
      const page = await fetchPage(Math.min(...messages.keys()));
      loadingOlder = false;
      if (!page || current !== generation) return;
      page.messages.forEach((m) => messages.set(m.id, m));
      hasMore = page.hasMore;
      render(true);
    };

    list.addEventListener("scroll", () => { if (list.scrollTop < 40) loadOlder(); });

    const reset = () => {
      generation++;
      fetchPage = null;
      hasMore = false;
      loadingOlder = false;
      messages.clear();
      list.replaceChildren();
    };

    return {
      reset,
      async open(load) {
        reset();
        fetchPage = load;
        const current = generation;
        list.replaceChildren(element("p", "sc-empty", "در حال بارگذاری…"));
        const page = await load();
        if (current !== generation) return false;
        if (!page) {
          list.replaceChildren(element("p", "sc-empty", CONNECTION_ERROR));
          return false;
        }
        // messages that arrived live while loading are already in the map
        page.messages.forEach((m) => { if (!messages.has(m.id)) messages.set(m.id, m); });
        hasMore = page.hasMore;
        render(false);
        return true;
      },
      add(message) {
        if (!fetchPage || messages.has(message.id)) return;
        const stick = nearBottom() || isMine(message);
        messages.set(message.id, message);
        render(!stick);
      },
      /** An edited message replaces the old one in place. */
      update(message) {
        if (!messages.has(message.id)) return;
        messages.set(message.id, message);
        render(true);
      },
      /** Marks the messages of one side as read (for the ✓✓ receipt). */
      markRead(fromAdmin, readAt) {
        let changed = false;
        messages.forEach((m) => {
          if (m.fromAdmin === fromAdmin && !m.readAt) { m.readAt = readAt; changed = true; }
        });
        if (changed) render(true);
      },
      hasUnreadFromOther: () => [...messages.values()].some((m) => !isMine(m) && !m.readAt)
    };
  };

  /**
   * Text box, attachment picker and send button inside `form`. send(FormData) resolves to { success, error }.
   * `canRecord` adds the microphone (admin side only; visitors can listen but not record).
   */
  const createComposer = (form, send, { canRecord = false } = {}) => {
    form.noValidate = true;
    // the site-wide form validator (forms.js) must leave this form alone: it would show its own
    // "file type not accepted" next to the picker, because it reads the accept list as MIME types
    form.setAttribute("no-validation", "");
    form.innerHTML = `
      <div class="sc-chip" hidden><span dir="auto"></span><button type="button" aria-label="حذف پیوست">✕</button></div>
      <p class="sc-error" role="alert" hidden></p>
      <div class="sc-compose-row">
        <label class="sc-attach" title="پیوست تصویر یا فایل">
          <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M21 12.5 12.5 21a5.5 5.5 0 0 1-7.8-7.8l9.2-9.2a3.7 3.7 0 0 1 5.2 5.2l-9.2 9.2a1.8 1.8 0 0 1-2.6-2.6l8.5-8.5"/></svg>
          <input type="file" class="sc-visually-hidden" aria-label="پیوست تصویر یا فایل">
        </label>
        <textarea class="persian-number" rows="1" placeholder="پیامت را بنویس…" aria-label="متن پیام" maxlength="${MAX_TEXT}"></textarea>
        <button type="submit" class="sc-send" aria-label="ارسال پیام">
          <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M20 4 4 11l6 2.5L12.500 20 20 4Zm-10 9.500L20 4"/></svg>
        </button>
      </div>`;

    const input = form.querySelector('input[type="file"]');
    const textarea = form.querySelector("textarea");
    const chip = form.querySelector(".sc-chip");
    const error = form.querySelector(".sc-error");
    const submit = form.querySelector(".sc-send");
    input.accept = [...IMAGE_EXTENSIONS, ...FILE_EXTENSIONS].join(",");
    let file = null;
    let generation = 0;

    const showError = (text) => { error.textContent = text || ""; error.hidden = !text; };
    const dropFile = () => { file = null; input.value = ""; chip.hidden = true; };
    const grow = () => { textarea.style.height = "auto"; textarea.style.height = `${Math.min(textarea.scrollHeight + 2, 110)}px`; };

    input.addEventListener("change", () => {
      const picked = input.files?.[0];
      if (!picked) return;
      const extension = picked.name.slice(picked.name.lastIndexOf(".")).toLowerCase();
      const isImage = IMAGE_EXTENSIONS.includes(extension);
      if (!isImage && !FILE_EXTENSIONS.includes(extension)) {
        dropFile();
        return showError("این نوع فایل قابل ارسال نیست.");
      }
      if (picked.size > (isImage ? MAX_IMAGE_BYTES : MAX_FILE_BYTES)) {
        dropFile();
        return showError(isImage ? "حجم تصویر باید کمتر از ۵ مگابایت باشد." : "حجم فایل باید کمتر از ۱۰ مگابایت باشد.");
      }
      file = picked;
      chip.querySelector("span").textContent = picked.name;
      chip.hidden = false;
      showError("");
    });
    chip.querySelector("button").addEventListener("click", dropFile);
    textarea.addEventListener("input", grow);
    textarea.addEventListener("keydown", (event) => {
      if (event.key === "Enter" && !event.shiftKey && !event.isComposing) {
        event.preventDefault();
        form.requestSubmit();
      }
    });

    const clear = () => { textarea.value = ""; dropFile(); showError(""); grow(); };

    form.addEventListener("submit", async (event) => {
      event.preventDefault();
      if (submit.disabled) return;
      const text = textarea.value.trim();
      if (!text && !file) return;

      const data = new FormData();
      if (text) data.append("text", text);
      if (file) data.append("file", file);

      const current = generation;
      submit.disabled = true;
      const result = await send(data);
      submit.disabled = false;
      if (current !== generation) return;
      if (!result.success) return showError(result.error);
      clear();
      textarea.focus();
    });

    const recorder = canRecord
      ? window.ChitVoice?.attachRecorder(form, async (blob, seconds, extension) => {
        const data = new FormData();
        data.append("voice", blob, `voice${extension}`);
        data.append("voiceSeconds", seconds);
        const current = generation;
        const result = await send(data);
        return current === generation ? result : { success: true };
      })
      : null;

    return {
      focus: () => textarea.focus(),
      /** Drops the draft, so it can never be sent to another conversation. */
      reset() { generation++; recorder?.cancel(); clear(); }
    };
  };

  window.SupportChat = { digits, timeOf, element, request, loadSignalR, createThread, createComposer };
})();
