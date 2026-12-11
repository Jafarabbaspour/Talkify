// User panel only: confirm dialog, inbox, notifications, modals, theme picker, wallet.
(() => {
  const root = document.documentElement;
  const $$ = (s, el = document) => [...el.querySelectorAll(s)];
  const $ = (s, el = document) => el.querySelector(s);
  const byId = id => document.getElementById(id);
  const toast = window.tkToast;

  // One confirm dialog (in the panel shell) for every delete / cancel
  const dialog = byId('confirm');
  if (dialog) {
    let source;
    document.addEventListener('click', e => {
      const t = e.target.closest('[data-confirm]');
      if (!t) return;
      source = t;
      const tip = bootstrap.Tooltip.getInstance(t);
      if (tip) tip.hide();
      $('[data-question]', dialog).textContent = t.dataset.confirm;
      bootstrap.Modal.getOrCreateInstance(dialog).show();
    });
    $('[data-yes]', dialog).addEventListener('click', () => {
      const { mode, done, after } = source.dataset;
      // page-header buttons have no row of their own: look in the whole page
      const item = source.closest('[data-item], [data-scope]') || byId('main');
      if (mode === 'remove') {
        const target = source.closest('[data-item]');
        const list = target.closest('[data-filter]');
        $$('[data-tip]', target).forEach(el => bootstrap.Tooltip.getInstance(el)?.dispose());
        target.remove();
        if (list) list.dispatchEvent(new CustomEvent('tk:changed'));
      } else if (mode === 'cancel') {
        const status = $('[data-status]', item);
        const badge = document.createElement('span');
        badge.className = 'tk-badge is-danger';
        badge.textContent = after;
        status.replaceChildren(badge);
        if (item.matches('tr[data-item]')) {
          item.dataset.cat = 'cancel';
          $$('[data-tip]', item).forEach(el => {
            if (/^(ورود|لغو|ویرایش|کپی)/.test(el.getAttribute('aria-label'))) {
              bootstrap.Tooltip.getInstance(el)?.dispose();
              el.remove();
            }
          });
          item.closest('[data-filter]').dispatchEvent(new CustomEvent('tk:changed'));
        } else {
          source.disabled = true;
        }
      } else if (mode === 'sessions') {
        $$('[data-session]').forEach(s => s.remove());
        source.disabled = true;
      }
      toast(done);
    });
  }

  // Messages: pick a conversation; on phones show either the list or the chat
  const inbox = byId('inbox');
  if (inbox) {
    $$('[data-conv]', inbox).forEach(b => b.addEventListener('click', () => {
      $$('[data-conv]', inbox).forEach(x => x.setAttribute('aria-pressed', x === b));
      $$('.thread', inbox).forEach(t => { t.hidden = t.id !== `c-${b.dataset.conv}`; });
      const count = $('.count', b);
      if (count) count.remove();
      inbox.classList.add('open');
    }));
    $$('[data-back]', inbox).forEach(b => b.addEventListener('click', () => {
      inbox.classList.remove('open');
      $('[data-conv][aria-pressed="true"]', inbox).focus();
    }));
  }

  // Notifications: read state
  const markRead = li => {
    li.classList.remove('unread');
    $('.new', li)?.remove();
  };
  $$('[data-read]').forEach(a => a.addEventListener('click', () => markRead(a.closest('li'))));
  $$('[data-read-all]').forEach(b => b.addEventListener('click', () => {
    $$('.notes-list li.unread').forEach(markRead);
    $('.has-dot')?.classList.remove('has-dot');
    toast('همه اعلان‌ها خوانده شد.');
  }));

  // Modals that take their content from the button that opened them
  document.addEventListener('show.bs.modal', e => {
    const from = e.relatedTarget;
    if (!from) return;
    if (from.dataset.fill) {
      const [name, mail] = from.dataset.fill.split('|');
      byId('k-name').value = name;
      byId('k-mail').value = mail;
    }
    if (from.dataset.play) $('.modal-title', e.target).textContent = from.dataset.play;
  });

  // Theme picker in settings (the header toggle lives in theme.js)
  $$('[data-theme-select]').forEach(select => {
    try { select.value = localStorage.getItem('tk-theme') || ''; } catch { /* storage blocked */ }
    select.addEventListener('change', () => {
      const system = matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
      root.setAttribute('data-bs-theme', select.value || system);
      try {
        if (select.value) localStorage.setItem('tk-theme', select.value);
        else localStorage.removeItem('tk-theme');
      } catch { /* storage blocked */ }
    });
  });

  // Wallet: preset amounts fill the box; the amount travels to the test gateway
  const charge = byId('charge');
  if (charge) {
    const amount = byId('amount');
    const base = charge.dataset.next.split('?')[0];
    const sync = () => { charge.dataset.next = `${base}?for=wallet&amount=${encodeURIComponent(amount.value)}`; };
    $$('[name="preset"]', charge).forEach(r => r.addEventListener('change', () => { amount.value = r.value; sync(); }));
    amount.addEventListener('input', () => {
      $$('[name="preset"]', charge).forEach(r => { r.checked = r.value === amount.value; });
      sync();
    });
    sync();
  }
})();
