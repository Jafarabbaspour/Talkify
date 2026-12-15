// Admin support room: conversation list (15 per page, infinite scroll) and the selected chat.
(() => {
  const root = document.getElementById("supportRoom");
  const Chat = window.SupportChat;
  if (!root || !Chat) return;

  const urls = root.dataset;
  const token = () => root.querySelector('input[name="__RequestVerificationToken"]')?.value || "";
  const list = root.querySelector("[data-sc-list]");
  const items = root.querySelector("[data-sc-items]");
  const listState = root.querySelector("[data-sc-list-state]");
  const placeholder = root.querySelector("[data-sc-placeholder]");
  const chat = root.querySelector("[data-sc-chat]");

  const conversations = new Map();
  let cursor = null; // last row of the last page from the server
  let hasMore = true;
  let loading = false;
  let listGeneration = 0;
  let selectedId = null;

  const thread = Chat.createThread(root.querySelector(".sc-thread"), {
    mineIsAdmin: true,
    emptyText: "پیامی در این گفت‌وگو نیست.",
    onEdit: async (message, text) => {
      const result = await post(urls.editUrl, new URLSearchParams({ messageId: message.id, text }));
      if (result.success) {
        thread.update(result.message);
        refreshConversation(message.conversationId);
      }
      return result;
    }
  });

  const get = (url, params) => {
    const query = new URLSearchParams(Object.entries(params).filter(([, v]) => v !== null && v !== undefined));
    return Chat.request(`${url}?${query}`);
  };
  const post = (url, data) => Chat.request(url, { body: data, token: token() });

  const shortTime = (value) => {
    const date = new Date(value);
    return date.toDateString() === new Date().toDateString()
      ? Chat.timeOf(value)
      : new Intl.DateTimeFormat("fa-IR", { month: "short", day: "numeric" }).format(date);
  };
  const dateTime = (value) =>
    new Intl.DateTimeFormat("fa-IR", { year: "numeric", month: "short", day: "numeric", hour: "2-digit", minute: "2-digit" })
      .format(new Date(value));

  // ---------- list ----------
  const row = (item) => {
    const button = Chat.element("button", `sc-row${item.id === selectedId ? " is-active" : ""}`);
    button.type = "button";
    button.dataset.id = item.id;
    if (item.id === selectedId) button.setAttribute("aria-current", "true");

    const top = Chat.element("span", "sc-row-line");
    top.append(Chat.element("strong", "", item.name), Chat.element("time", "", shortTime(item.lastMessageAt)));

    const info = Chat.element("span", "sc-row-info", item.isGuest ? "کاربر مهمان" : `کاربر عضو · ${item.mobile ?? ""}`);

    const bottom = Chat.element("span", "sc-row-line");
    const preview = Chat.element("span", "sc-row-preview", `${item.lastIsFromAdmin ? "شما: " : ""}${item.preview}`);
    bottom.append(preview);
    if (item.unreadCount > 0) {
      const badge = Chat.element("span", "badge rounded-pill bg-danger", Chat.digits(item.unreadCount > 99 ? "99+" : item.unreadCount));
      badge.setAttribute("aria-label", `${item.unreadCount} پیام خوانده‌نشده`);
      bottom.append(badge);
    }

    button.append(top, info, bottom);
    return button;
  };

  const renderList = () => {
    const focused = items.contains(document.activeElement) ? document.activeElement.dataset.id : null;
    const sorted = [...conversations.values()].sort((a, b) =>
      new Date(b.lastMessageAt) - new Date(a.lastMessageAt) || b.id - a.id);
    items.replaceChildren(...sorted.map(row));
    if (focused) items.querySelector(`[data-id="${focused}"]`)?.focus({ preventScroll: true });
    if (!loading) listState.textContent = sorted.length ? "" : "هنوز گفت‌وگویی شروع نشده است.";
  };

  const nearEnd = () => list.scrollHeight - list.scrollTop - list.clientHeight < 120;

  const loadMore = async () => {
    if (loading || !hasMore) return;
    loading = true;
    const current = listGeneration;
    listState.textContent = "در حال بارگذاری…";
    const result = await get(urls.conversationsUrl, { beforeAt: cursor?.lastMessageAt, beforeId: cursor?.id });
    if (current !== listGeneration) return;
    loading = false;

    if (!result.success) {
      listState.textContent = result.error;
      return; // scrolling again retries
    }
    result.list.items.forEach((item) => conversations.set(item.id, item));
    cursor = result.list.items.at(-1) ?? cursor;
    hasMore = result.list.hasMore;
    renderList();
    // a tall screen may show the whole page without a scrollbar
    if (nearEnd()) loadMore();
  };

  const reloadList = () => {
    listGeneration++;
    const keep = conversations.get(selectedId);
    conversations.clear();
    if (keep) conversations.set(keep.id, keep);
    cursor = null;
    hasMore = true;
    loading = false;
    return loadMore();
  };

  /** Reads one row again: it may be new, or not among the loaded pages. */
  const refreshConversation = async (id) => {
    const result = await get(urls.conversationUrl, { conversationId: id });
    if (!result.success) return null;
    conversations.set(id, result.item);
    renderList();
    if (id === selectedId) renderHeader(result.item);
    return result.item;
  };

  // ---------- selected chat ----------
  const renderHeader = (item) => {
    chat.querySelector("[data-sc-name]").textContent = item.name;
    chat.querySelector("[data-sc-info]").textContent =
      `${item.isGuest ? "کاربر مهمان" : `کاربر عضو · ${item.mobile ?? ""}`} · شروع گفت‌وگو: ${dateTime(item.startedAt)}`;
  };

  const markRead = async () => {
    const id = selectedId;
    if (!id || document.visibilityState !== "visible") return;
    const item = conversations.get(id);
    if (!item?.unreadCount && !thread.hasUnreadFromOther()) return;
    thread.markRead(false, new Date().toISOString());
    if (item) {
      item.unreadCount = 0;
      renderList();
    }
    await post(urls.readUrl, new URLSearchParams({ conversationId: id }));
  };

  const showMessages = async (id) => {
    const opened = await thread.open(async (beforeId) => {
      const result = await get(urls.messagesUrl, { conversationId: id, beforeId });
      return result.success ? result.page : null;
    });
    if (opened && id === selectedId) markRead();
  };

  const select = async (id) => {
    if (id === selectedId) return;
    selectedId = id;
    composer.reset();
    thread.reset();
    renderList();

    const item = conversations.get(id) ?? (await refreshConversation(id));
    if (id !== selectedId) return;
    if (!item) {
      selectedId = null;
      chat.hidden = true;
      placeholder.hidden = false;
      window.toastr?.error("گفت‌وگو پیدا نشد.");
      return;
    }

    renderHeader(item);
    placeholder.hidden = true;
    chat.hidden = false;
    history.replaceState(null, "", `?conversationId=${id}`);
    composer.focus();
    await showMessages(id);
  };

  const composer = Chat.createComposer(root.querySelector(".sc-compose"), async (data) => {
    const id = selectedId;
    data.append("conversationId", id);
    const result = await post(urls.sendUrl, data);
    if (result.success) {
      if (id === selectedId) thread.add(result.message);
      refreshConversation(id);
    }
    return result;
  }, { canRecord: true });

  items.addEventListener("click", (event) => {
    const button = event.target.closest(".sc-row");
    if (button) select(Number(button.dataset.id));
  });
  list.addEventListener("scroll", () => { if (nearEnd()) loadMore(); });
  document.addEventListener("visibilitychange", markRead);

  // ---------- live ----------
  const connect = async () => {
    await Chat.loadSignalR();
    const hub = new signalR.HubConnectionBuilder().withUrl("/hubs/support?room=admin").withAutomaticReconnect().build();

    hub.on("supportMessage", ({ conversationId, message }) => {
      if (conversationId === selectedId) {
        thread.add(message);
        if (!message.fromAdmin) markRead();
      }
      refreshConversation(conversationId).then(() => {
        // the row was read from the server before our own "read" may have reached it
        if (conversationId === selectedId) markRead();
      });
    });
    hub.on("supportMessageEdited", ({ conversationId, message }) => {
      if (conversationId === selectedId) thread.update(message);
      refreshConversation(conversationId);
    });
    hub.on("supportRead", ({ conversationId, byAdmin, readAt }) => {
      if (conversationId === selectedId) thread.markRead(!byAdmin, readAt);
      const item = conversations.get(conversationId);
      if (byAdmin && item) {
        item.unreadCount = 0;
        renderList();
      }
    });

    // events sent while disconnected are not replayed
    const resync = () => {
      reloadList();
      if (selectedId) showMessages(selectedId);
    };
    const start = (again) => hub.start()
      .then(() => { if (again) resync(); })
      .catch(() => setTimeout(() => start(true), 5000));
    hub.onreconnected(resync);
    hub.onclose(() => setTimeout(() => start(true), 5000));
    start(false);
  };

  connect().catch((error) => console.error(error));
  loadMore().then(() => {
    const requested = Number(urls.selectedId);
    if (requested) select(requested);
  });
})();
