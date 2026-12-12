// Voice messages for every chat: a player with 0.5x-2x speed and a microphone recorder.
// window.ChitVoice.player({ url, seconds })      -> element to put inside a message bubble
// window.ChitVoice.attachRecorder(form, onDone)  -> adds a mic button to `form`; onDone(blob, seconds, ext) resolves { success, error }
(() => {
  const SPEEDS = [0.5, 0.75, 1, 1.25, 1.5, 1.75, 2];
  const MAX_SECONDS = 300;
  const MIME_TYPES = [["audio/webm;codecs=opus", ".webm"], ["audio/ogg;codecs=opus", ".ogg"], ["audio/mp4", ".m4a"]];

  const digits = (value) => String(value).replace(/\d/g, (d) => "۰۱۲۳۴۵۶۷۸۹"[d]);
  const clock = (total) => {
    const seconds = Math.max(0, Math.round(total || 0));
    return digits(`${Math.floor(seconds / 60)}:${String(seconds % 60).padStart(2, "0")}`);
  };
  const node = (tag, className, html) => {
    const el = document.createElement(tag);
    if (className) el.className = className;
    if (html !== undefined) el.innerHTML = html;
    return el;
  };
  const PLAY = '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M8 5v14l11-7z"/></svg>';
  const PAUSE = '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M7 5h4v14H7zM13 5h4v14h-4z"/></svg>';
  const MIC = '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 15a3 3 0 0 0 3-3V6a3 3 0 0 0-6 0v6a3 3 0 0 0 3 3Zm5-3a5 5 0 0 1-10 0H5a7 7 0 0 0 6 6.9V22h2v-3.1A7 7 0 0 0 19 12h-2Z"/></svg>';

  // ---------- player ----------
  // One shared <audio>: starting a message stops the previous one. Chats redraw their messages often
  // (read receipts, new messages), so a redrawn player of the playing message picks the state back up.
  const audio = new Audio();
  audio.preload = "none";
  let speed = Number(localStorage.getItem("chitVoiceSpeed")) || 1;
  if (!SPEEDS.includes(speed)) speed = 1;
  let currentUrl = "";
  const bound = new Map(); // url -> latest player parts

  const paint = (parts) => {
    if (!parts) return;
    const active = parts.url === currentUrl;
    const playing = active && !audio.paused;
    parts.play.innerHTML = playing ? PAUSE : PLAY;
    parts.play.setAttribute("aria-label", playing ? "توقف" : "پخش");
    parts.seek.value = active ? audio.currentTime : 0;
    parts.time.textContent = clock(active && audio.currentTime ? audio.currentTime : parts.seconds);
    parts.speed.textContent = `${digits(String(speed))}×`;
    parts.root.classList.toggle("is-playing", playing);
  };
  ["play", "pause", "timeupdate"].forEach((name) => audio.addEventListener(name, () => paint(bound.get(currentUrl))));
  // Loading again resets the element. Voice recorded in the browser has no length header, and after
  // playing to the end Chrome may not restart such a file, so every finished message is loaded afresh.
  // (A load also resets the speed, so it is set again afterwards.)
  const load = (url) => {
    audio.src = url;
    audio.defaultPlaybackRate = speed;
    audio.playbackRate = speed;
  };
  audio.addEventListener("ended", () => { load(currentUrl); paint(bound.get(currentUrl)); });
  audio.addEventListener("error", () => { currentUrl = ""; bound.forEach(paint); });

  const select = (url) => {
    if (currentUrl === url) return;
    const previous = bound.get(currentUrl);
    audio.pause();
    currentUrl = url;
    load(url);
    paint(previous);
  };

  const player = ({ url, seconds }) => {
    const root = node("div", "cv-player");
    const play = node("button", "cv-play", PLAY);
    play.type = "button";
    const seek = node("input", "cv-seek");
    seek.type = "range";
    seek.min = 0;
    seek.max = seconds || 1;
    seek.step = 0.1;
    seek.value = 0;
    seek.setAttribute("aria-label", "جایگاه پخش");
    const time = node("span", "cv-time", clock(seconds));
    const speedButton = node("button", "cv-speed", "");
    speedButton.type = "button";
    speedButton.title = "سرعت پخش";
    root.append(play, seek, time, speedButton);

    const parts = { url, seconds, root, play, seek, time, speed: speedButton };
    bound.set(url, parts);
    paint(parts);

    play.addEventListener("click", () => {
      select(url);
      if (!audio.paused) return audio.pause();
      audio.playbackRate = speed;
      audio.play().catch(() => {});
    });
    seek.addEventListener("input", () => {
      select(url);
      audio.currentTime = Number(seek.value);
      paint(parts);
    });
    speedButton.addEventListener("click", () => {
      speed = SPEEDS[(SPEEDS.indexOf(speed) + 1) % SPEEDS.length];
      localStorage.setItem("chitVoiceSpeed", String(speed));
      audio.defaultPlaybackRate = speed;
      audio.playbackRate = speed;
      bound.forEach(paint);
    });
    return root;
  };

  // ---------- recorder ----------
  const supported = () => !!(navigator.mediaDevices?.getUserMedia && window.MediaRecorder);

  const attachRecorder = (form, onDone) => {
    if (!supported()) return null;

    const button = node("button", "cv-mic", MIC);
    button.type = "button";
    button.title = "ضبط پیام صوتی";
    button.setAttribute("aria-label", "ضبط پیام صوتی");

    const bar = node("div", "cv-recording",
      '<button type="button" class="cv-cancel" aria-label="لغو ضبط" title="لغو">✕</button>' +
      '<span class="cv-rec-dot" aria-hidden="true"></span><span class="cv-rec-time">۰:۰۰</span>' +
      '<span class="cv-rec-hint">در حال ضبط…</span>' +
      '<button type="button" class="cv-send" aria-label="ارسال پیام صوتی" title="ارسال">' +
      '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M3 20.5 21 12 3 3.5l.01 6.6L15 12 3.01 13.9z"/></svg></button>');
    bar.hidden = true;
    const error = node("p", "cv-error");
    error.hidden = true;
    error.setAttribute("role", "alert");
    form.before(bar, error);
    const submit = form.querySelector('button[type="submit"]');
    submit.parentNode.insertBefore(button, submit);

    const showError = (text) => { error.textContent = text || ""; error.hidden = !text; };
    let recorder = null;
    let stream = null;
    let chunks = [];
    let startedAt = 0;
    let timer = 0;
    let send = false;

    const finish = () => {
      clearInterval(timer);
      stream?.getTracks().forEach((track) => track.stop());
      stream = null;
      recorder = null;
      bar.hidden = true;
      form.style.removeProperty("display");
    };

    const stop = (shouldSend) => {
      if (!recorder || recorder.state === "inactive") return;
      send = shouldSend;
      recorder.stop();
    };

    button.addEventListener("click", async () => {
      showError("");
      if (!window.isSecureContext) return showError("ضبط صدا فقط روی آدرس امن (https یا localhost) کار می‌کند.");
      const picked = MIME_TYPES.find(([type]) => MediaRecorder.isTypeSupported(type));
      if (!picked) return showError("مرورگر شما از ضبط صدا پشتیبانی نمی‌کند.");
      try {
        stream = await navigator.mediaDevices.getUserMedia({ audio: true });
      } catch (error) {
        return showError(
          error.name === "NotFoundError" ? "میکروفونی روی این دستگاه پیدا نشد."
          : error.name === "NotReadableError" ? "میکروفون در برنامه‌ی دیگری در حال استفاده است."
          : "اجازه‌ی استفاده از میکروفون داده نشد؛ لطفا اجازه استفاده از میکروفن را فعال کنید.");
      }

      chunks = [];
      recorder = new MediaRecorder(stream, { mimeType: picked[0] });
      recorder.addEventListener("dataavailable", (event) => { if (event.data.size) chunks.push(event.data); });
      recorder.addEventListener("stop", async () => {
        const seconds = Math.max(1, Math.round((Date.now() - startedAt) / 1000));
        const blob = new Blob(chunks, { type: picked[0].split(";")[0] });
        const shouldSend = send;
        finish();
        if (!shouldSend || blob.size === 0) return;
        const result = await onDone(blob, Math.min(seconds, MAX_SECONDS), picked[1]);
        if (result && !result.success) showError(result.error);
      });

      startedAt = Date.now();
      bar.querySelector(".cv-rec-time").textContent = clock(0);
      // important: some chat forms are Bootstrap d-flex, which also uses !important
      form.style.setProperty("display", "none", "important");
      bar.hidden = false;
      recorder.start();
      timer = setInterval(() => {
        const elapsed = (Date.now() - startedAt) / 1000;
        bar.querySelector(".cv-rec-time").textContent = clock(elapsed);
        if (elapsed >= MAX_SECONDS) stop(true);
      }, 250);
    });

    bar.querySelector(".cv-cancel").addEventListener("click", () => stop(false));
    bar.querySelector(".cv-send").addEventListener("click", () => stop(true));

    return {
      setDisabled(disabled) { button.disabled = disabled; },
      /** Stops and throws away a running recording (conversation switched, chat closed). */
      cancel() { stop(false); showError(""); },
      showError
    };
  };

  window.ChitVoice = { player, attachRecorder };
})();
