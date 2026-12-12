// Admin notification center. The hub only says "something changed"; the markup comes from the server.
(() => {
  const centers = [...document.querySelectorAll("[data-notification-center]")];
  if (!centers.length) return;

  let newestSeenId = null; // null until the first load, so old items never pop up
  let queue = Promise.resolve();

  const fetchText = async (url) => {
    const response = await fetch(url, { credentials: "same-origin", cache: "no-store" });
    // a redirect means the session ended: do not paste the login page into the header
    if (!response.ok || response.redirected) throw new Error(`notifications: ${response.status}`);
    return response.text();
  };

  const popUp = (item) => {
    if (!window.toastr) return;
    const text = (selector) => item.querySelector(selector).textContent.trim();
    toastr.info(text("[data-notification-sender]"), text("[data-notification-title]"), {
      escapeHtml: true,
      timeOut: 8000,
      onclick: () => window.location.assign(item.href)
    });
  };

  const load = async () => {
    const html = await fetchText(centers[0].dataset.feedUrl);

    centers.forEach((center) => {
      center.querySelector("[data-notification-menu]").innerHTML = html;
    });

    const menu = centers[0].querySelector("[data-notification-menu]");
    const unread = Number(menu.querySelector("[data-unread-count]").dataset.unreadCount);
    document.querySelectorAll("[data-notification-badge]").forEach((badge) => {
      badge.textContent = unread > 99 ? "99+" : unread;
      badge.hidden = !unread;
    });

    const items = [...menu.querySelectorAll("[data-notification-id]")];
    const idOf = (item) => Number(item.dataset.notificationId);
    if (newestSeenId !== null) {
      items.filter((item) => idOf(item) > newestSeenId).reverse().forEach(popUp);
    }
    newestSeenId = Math.max(newestSeenId ?? 0, ...items.map(idOf));
  };

  const reloadListPage = async () => {
    const list = document.querySelector("[data-notification-list]");
    if (!list) return;
    const page = new DOMParser().parseFromString(await fetchText(window.location.href), "text/html");
    list.innerHTML = page.querySelector("[data-notification-list]").innerHTML;
  };

  // one load at a time, so a burst of events cannot show an item twice or out of order
  const enqueue = (task) => {
    queue = queue.then(task).catch((error) => console.error(error));
  };
  const refresh = () => enqueue(load);
  const refreshAll = () => {
    refresh();
    enqueue(reloadListPage);
  };

  document.addEventListener("submit", async (event) => {
    const form = event.target.closest("[data-notification-read-all]");
    if (!form) return;
    event.preventDefault();
    const response = await fetch(form.action, { method: "POST", credentials: "same-origin", body: new FormData(form) });
    if (response.ok) refreshAll();
    else window.toastr?.error("انجام نشد؛ صفحه را دوباره بارگذاری کنید.");
  });

  refresh();

  if (!window.signalR) return;

  // the one /hubs/admin connection of the page; other admin scripts subscribe to it
  const connection = new signalR.HubConnectionBuilder().withUrl("/hubs/admin").withAutomaticReconnect().build();
  window.adminHub = connection;
  connection.on("notificationsChanged", refreshAll);

  // reload after every (re)connect: events sent while disconnected are not replayed
  const start = () => connection.start().then(refresh).catch(() => setTimeout(start, 5000));
  connection.onreconnected(refreshAll);
  connection.onclose(() => setTimeout(start, 5000));
  start();
})();
