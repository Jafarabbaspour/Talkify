// Floating support chat for visitors and signed-in users. Any [data-support-open] element opens it.
(() => {
  const root = document.getElementById("supportChatWidget");
  const Chat = window.SupportChat;
  if (!root || !Chat) return;

  root.innerHTML = `
    <button type="button" class="sc-launcher" aria-expanded="false" aria-controls="scPanel" aria-label="گفت‌وگو با پشتیبانی">
      <svg viewBox="0 0 24 24" aria-hidden="true"><path d="M4 13v-2a8 8 0 0 1 16 0v2M4 13a2 2 0 0 1 2-2h1v6H6a2 2 0 0 1-2-2v-2Zm16 0a2 2 0 0 0-2-2h-1v6h1a2 2 0 0 0 2-2v-2Zm-2 4c0 2-2 3-5 3"/></svg>
      <span class="sc-badge" hidden></span>
    </button>
    <section class="sc-panel" id="scPanel" role="dialog" aria-label="گفت‌وگو با پشتیبانی" hidden>
      <header class="sc-header">
        <div><strong>پشتیبانی تاکیفای</strong><small>پیامت را بنویس؛ همین‌جا پاسخ می‌دهیم.</small></div>
        <button type="button" class="sc-close" aria-label="بستن گفت‌وگو">✕</button>
      </header>
      <div class="sc-thread" aria-live="polite"></div>
      <form class="sc-compose"></form>
    </section>`;

  const launcher = root.querySelector(".sc-launcher");
  const panel = root.querySelector(".sc-panel");
  const badge = root.querySelector(".sc-badge");
  const showLauncher = root.dataset.launcher === "true";
  launcher.hidden = !showLauncher;

  let token = "";
  let conversationId = null;
  let unread = 0;
  let connection = null;
  let opener = null;

  const thread = Chat.createThread(root.querySelector(".sc-thread"), {
    mineIsAdmin: false,
    emptyText: "سلام! چطور می‌توانیم کمکت کنیم؟"
  });

  const setUnread = (count) => {
    unread = count;
    const label = count > 99 ? "۹۹+" : Chat.digits(count);
    // the user panel has no launcher; its sidebar link shows the count instead
    document.querySelectorAll(".sc-badge, [data-support-badge]").forEach((node) => {
      node.textContent = label;
      node.hidden = !count;
    });
  };

  const isViewing = () => !panel.hidden && document.visibilityState === "visible";

  const markRead = async () => {
    if (!isViewing() || (!unread && !thread.hasUnreadFromOther())) return;
    setUnread(0);
    thread.markRead(true, new Date().toISOString());
    await Chat.request("/support-chat/read", { body: new URLSearchParams(), token });
  };

  const loadPage = async (beforeId) => {
    const query = beforeId ? `?beforeId=${beforeId}` : "";
    const result = await Chat.request(`/support-chat/messages${query}`);
    return result.success ? result.page : null;
  };

  const refreshState = async () => {
    const result = await Chat.request("/support-chat/state");
    if (!result.success) return false;
    token = result.token;
    conversationId = result.conversationId;
    setUnread(result.unread);
    if (conversationId) connect();
    return true;
  };

  const showHistory = async () => {
    if (await thread.open(loadPage)) markRead();
  };

  // after a (re)connect: events sent while disconnected are not replayed
  const resync = async () => {
    await refreshState();
    if (!panel.hidden) await showHistory();
  };

  // only once a conversation exists, so ordinary page views open no socket
  const connect = async () => {
    if (connection) return;
    const current = {};
    connection = current;

    try {
      await Chat.loadSignalR();
      const hub = new signalR.HubConnectionBuilder().withUrl("/hubs/support").withAutomaticReconnect().build();

      hub.on("supportMessage", (event) => {
        if (event.conversationId !== conversationId) return;
        if (!panel.hidden) thread.add(event.message);
        if (!event.message.fromAdmin) return;
        if (isViewing()) markRead();
        else setUnread(unread + 1);
      });
      hub.on("supportMessageEdited", (event) => {
        if (event.conversationId === conversationId) thread.update(event.message);
      });
      hub.on("supportRead", (event) => {
        if (event.conversationId !== conversationId) return;
        // an admin read my messages, or I read the replies in another tab
        thread.markRead(!event.byAdmin, event.readAt);
        if (!event.byAdmin) setUnread(0);
      });
      hub.onreconnected(resync);
      hub.onclose(() => {
        connection = null;
        setTimeout(resync, 5000);
      });

      await hub.start();
      current.hub = hub;
    } catch (error) {
      console.error(error);
      connection = null;
      setTimeout(() => { if (conversationId) connect(); }, 10000);
    }
  };

  const send = async (data) => {
    if (!token && !(await refreshState())) return { success: false, error: "ارتباط با سرور برقرار نشد." };

    let result = await Chat.request("/support-chat/send", { body: data, token });
    // the token goes stale when the user signs in or out in another tab
    if (result.status === 400 && (await refreshState())) {
      result = await Chat.request("/support-chat/send", { body: data, token });
    }
    if (!result.success) return result;

    thread.add(result.message);
    if (conversationId !== result.message.conversationId) {
      conversationId = result.message.conversationId;
      connect();
    }
    return result;
  };

  const composer = Chat.createComposer(root.querySelector(".sc-compose"), send);

  const open = async (from) => {
    opener = from || null;
    if (!panel.hidden) return composer.focus();
    panel.hidden = false;
    root.classList.add("is-open");
    launcher.setAttribute("aria-expanded", "true");
    composer.focus();
    await refreshState();
    await showHistory();
  };

  const close = () => {
    panel.hidden = true;
    root.classList.remove("is-open");
    launcher.setAttribute("aria-expanded", "false");
    thread.reset();
    (opener && opener.isConnected ? opener : launcher).focus();
  };

  launcher.addEventListener("click", () => (panel.hidden ? open(launcher) : close()));
  root.querySelector(".sc-close").addEventListener("click", close);
  panel.addEventListener("keydown", (event) => { if (event.key === "Escape") close(); });
  document.addEventListener("click", (event) => {
    const trigger = event.target.closest("[data-support-open]");
    if (!trigger) return;
    event.preventDefault();
    open(trigger);
  });
  document.addEventListener("visibilitychange", markRead);

  // a returning visitor or signed-in user: load the unread count and go live
  if (root.dataset.session === "true") refreshState();
})();
