// Header module search. The sidebar is the only list of admin pages; this reads it, so the two cannot drift.
(() => {
  const modal = document.getElementById("adminMenuSearch");
  if (!modal) return;

  const input = modal.querySelector("[data-menu-search-input]");
  const list = modal.querySelector("[data-menu-search-list]");
  const empty = modal.querySelector("[data-menu-search-empty]");

  // Arabic keyboards type a different ye/kaf, and the half-space is often typed as a space or skipped
  const normalize = (text) =>
    text.replace(/ي/g, "ی").replace(/ك/g, "ک").replace(/[\s‌]/g, "").toLowerCase();

  const create = (tag, className, text = "") => {
    const element = document.createElement(tag);
    element.className = className;
    element.textContent = text;
    return element;
  };

  const entries = [...document.querySelectorAll(".sidebarmenu nav[data-target-area]")].flatMap((nav) => {
    // by id (menu-right-mini-3 -> mini-3): several icons of the rail share one data-area-name here
    const group = document.querySelector(`#${nav.id.replace("menu-right-", "")} a`)?.getAttribute("data-bs-title") ?? "";

    return [...nav.querySelectorAll("a.sidebar-link[href]:not(.has-arrow)")].map((source) => {
      const parent = source.closest("ul.first-level")?.previousElementSibling;
      const title = source.textContent.trim();
      const path = [group, parent?.textContent.trim()].filter(Boolean).join(" / ");

      const link = create("a", "d-flex align-items-center gap-3 p-2 rounded bg-hover-light-black");
      link.href = source.getAttribute("href");

      const iconBox = create("span",
        "flex-shrink-0 bg-primary-subtle text-primary rounded round d-flex align-items-center justify-content-center");
      const icon = create("i", (source.querySelector("i") ?? parent?.querySelector("i"))?.className ?? "");
      icon.setAttribute("aria-hidden", "true");
      iconBox.append(icon);

      const label = create("span", "d-block");
      label.append(create("span", "text-dark fw-semibold d-block", title),
        create("span", "fs-2 d-block text-body-secondary", path));

      link.append(iconBox, label);
      const item = create("li", "col-md-6");
      item.append(link);
      list.append(item);

      return { item, link, text: normalize(`${title}${path}`) };
    });
  });

  const filter = () => {
    const query = normalize(input.value);
    entries.forEach((entry) => {
      entry.item.hidden = !entry.text.includes(query);
    });
    empty.hidden = entries.some((entry) => !entry.item.hidden);
  };

  input.addEventListener("input", filter);
  input.addEventListener("keydown", (event) => {
    if (event.key !== "Enter" || !input.value.trim()) return;
    entries.find((entry) => !entry.item.hidden)?.link.click();
  });
  modal.addEventListener("shown.bs.modal", () => input.focus());
  modal.addEventListener("hidden.bs.modal", () => {
    input.value = "";
    filter();
  });
})();
