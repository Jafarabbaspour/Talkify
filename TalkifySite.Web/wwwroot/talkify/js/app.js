// Frontend-only behaviour shared by every page. Nothing here talks to a server.
(() => {
  const root = document.documentElement;
  const $$ = (s, el = document) => [...el.querySelectorAll(s)];
  const $ = (s, el = document) => el.querySelector(s);
  const byId = id => document.getElementById(id);
  const fa = n => Number(n).toLocaleString('fa-IR', { useGrouping: false });
  const money = n => Math.round(n).toLocaleString('fa-IR');
  const norm = s => s.replace(/ي/g, 'ی').replace(/ك/g, 'ک').replace(/‌/g, ' ').trim().toLowerCase();

  const toast = text => {
    let box = byId('toasts');
    if (!box) {
      document.body.insertAdjacentHTML('beforeend', '<div id="toasts" class="toast-container position-fixed bottom-0 start-0 p-3" role="status" aria-live="polite"></div>');
      box = byId('toasts');
    }
    const el = document.createElement('div');
    el.className = 'toast';
    el.innerHTML = '<div class="toast-body"></div>';
    el.firstChild.textContent = text;
    box.append(el);
    el.addEventListener('hidden.bs.toast', () => el.remove());
    new bootstrap.Toast(el, { delay: 3500 }).show();
  };

  $$('[data-tip]').forEach(el => new bootstrap.Tooltip(el, { trigger: 'hover focus' }));

  document.addEventListener('click', e => {
    const t = e.target.closest('[data-copy], [data-toast], [data-go], [data-peek], [data-ctrl], [data-side-toggle], [data-print]');
    if (!t) return;
    if (t.dataset.toast) toast(t.dataset.toast);
    if (t.dataset.go) setTimeout(() => { location.href = t.dataset.go; }, 900);
    if (t.dataset.copy) {
      (navigator.clipboard ? navigator.clipboard.writeText(t.dataset.copy) : Promise.reject())
        .then(() => toast('لینک کپی شد.'), () => toast(`کپی خودکار نشد: ${t.dataset.copy}`));
    }
    if (t.matches('[data-peek]')) {
      const input = byId(t.dataset.peek);
      const show = input.type === 'password';
      input.type = show ? 'text' : 'password';
      t.setAttribute('aria-pressed', show);
    }
    if (t.matches('[data-ctrl]')) t.setAttribute('aria-pressed', t.getAttribute('aria-pressed') !== 'true');
    if (t.matches('[data-side-toggle]')) {
      const mini = root.classList.toggle('side-mini');
      try { localStorage.setItem('tk-side', mini ? 'mini' : 'full'); } catch { /* storage blocked */ }
    }
    if (t.matches('[data-print]')) window.print();
  });

  // Demo forms: validate what is visible, show a short loading state, report.
  // data-next opens the next page. A hidden [data-step2] makes it a two-step (SMS code) form.
  const resendTimer = button => {
    let left = 60;
    const label = 'ارسال دوباره';
    button.disabled = true;
    button.textContent = `${label} (${fa(left)})`;
    const id = setInterval(() => {
      left -= 1;
      button.textContent = left ? `${label} (${fa(left)})` : label;
      if (!left) { button.disabled = false; clearInterval(id); }
    }, 1000);
  };
  $$('[data-resend]').forEach(b => b.addEventListener('click', () => { toast('نمایشی: پیامکی ارسال نمی‌شود.'); resendTimer(b); }));

  $$('form[data-demo]').forEach(form => form.addEventListener('submit', e => {
    e.preventDefault();
    const fields = $$('input, select, textarea', form).filter(f => !f.closest('[data-step2][hidden]'));
    $$('[data-match]', form).forEach(m => m.setCustomValidity(m.value === byId(m.dataset.match).value ? '' : 'no'));
    const bad = fields.filter(f => !f.checkValidity());
    fields.forEach(f => { f.setAttribute('aria-invalid', bad.includes(f)); f.classList.toggle('is-invalid', bad.includes(f)); });
    const described = fields[0] && fields[0].getAttribute('aria-describedby');
    const msg = $('[data-msg]', form) || (described && byId(described));
    const say = (text, error) => {
      if (!msg) return toast(text);
      msg.textContent = text;
      msg.classList.toggle('error', error);
      msg.hidden = !text;
    };
    if (bad.length) { say(form.dataset.bad || 'لطفاً خطاهای فرم را برطرف کنید.', true); bad[0].focus(); return; }
    const button = $('[type="submit"]', form);
    const step = $('[data-step2][hidden]', form);
    button.disabled = true;
    button.classList.add('loading');
    say('', false);
    setTimeout(() => {
      button.disabled = false;
      button.classList.remove('loading');
      if (step) {
        step.hidden = false;
        button.textContent = form.dataset.second;
        resendTimer($('[data-resend]', step));
        $('input', step).focus();
        return;
      }
      const dialog = form.closest('.modal');
      if (dialog) {
        bootstrap.Modal.getInstance(dialog).hide();
        toast(form.dataset.ok);
        form.reset();
        return;
      }
      say(form.dataset.ok, false);
      if (form.dataset.next) setTimeout(() => { location.href = form.dataset.next; }, 900);
    }, 700);
  }));

  // Lists: search + category chips + column sort + pages, all decided in one place.
  // <div data-filter data-per="6"> ... <x data-item data-cat="">
  $$('[data-filter]').forEach(box => {
    const input = $('input[type="search"]', box);
    const chips = $$('[data-cat-set]', box);
    const pager = $('[data-pages]', box);
    const per = Number(box.dataset.per) || Infinity;
    let page = 0;
    const run = () => {
      const q = norm(input ? input.value : '');
      const chip = chips.find(c => c.getAttribute('aria-pressed') === 'true');
      const cat = chip ? chip.dataset.catSet : '';
      const items = $$('[data-item]', box);
      const matches = items.filter(i => (!q || norm(i.textContent).includes(q)) && (!cat || i.dataset.cat === cat));
      const pages = Math.max(1, Math.ceil(matches.length / per));
      page = Math.min(page, pages - 1);
      const visible = per === Infinity ? matches : matches.slice(page * per, (page + 1) * per);
      items.forEach(i => { i.hidden = !visible.includes(i); });
      $$('[data-group]', box).forEach(g => { g.hidden = !$('[data-item]:not([hidden])', g); });
      const empty = $('[data-empty]', box);
      if (empty) empty.hidden = matches.length > 0;
      if (pager) {
        pager.innerHTML = '';
        if (pages > 1) for (let n = 0; n < pages; n += 1) {
          pager.insertAdjacentHTML('beforeend', `<li class="page-item${n === page ? ' active' : ''}"><button type="button" class="page-link" aria-label="صفحه ${fa(n + 1)}"${n === page ? ' aria-current="page"' : ''}>${fa(n + 1)}</button></li>`);
          pager.lastElementChild.firstElementChild.addEventListener('click', () => { page = n; run(); });
        }
      }
    };
    const restart = () => { page = 0; run(); };
    if (input) input.addEventListener('input', restart);
    chips.forEach(chip => chip.addEventListener('click', () => {
      chips.forEach(c => c.setAttribute('aria-pressed', c === chip));
      restart();
    }));
    $$('button.sort', box).forEach(button => button.addEventListener('click', () => {
      const th = button.closest('th');
      const index = th.cellIndex;
      const up = th.getAttribute('aria-sort') !== 'ascending';
      $$('th[aria-sort]', box).forEach(h => h.setAttribute('aria-sort', 'none'));
      th.setAttribute('aria-sort', up ? 'ascending' : 'descending');
      const body = $('tbody', box);
      $$('tr', body)
        .sort((a, b) => a.cells[index].dataset.v.localeCompare(b.cells[index].dataset.v, 'fa', { numeric: true }) * (up ? 1 : -1))
        .forEach(row => body.append(row));
      restart();
    }));
    box.addEventListener('tk:changed', run);
    run();
  });

  // Chat-like forms (meeting, messages, support): append my own message to the nearby list
  $$('form[data-chat]').forEach(form => form.addEventListener('submit', e => {
    e.preventDefault();
    const input = $('input', form);
    const text = input.value.trim();
    if (!text) return;
    const log = $('ul', form.parentElement);
    const li = document.createElement('li');
    li.className = 'mine';
    li.innerHTML = '<small>شما · همین حالا</small><p></p>';
    li.lastChild.textContent = text;
    log.append(li);
    li.scrollIntoView({ block: 'nearest' });
    input.value = '';
  }));

  // Checkout totals (sample prices; 10% sample tax; demo coupon TALK20)
  const checkout = byId('checkout');
  if (checkout) {
    let rate = 0;
    const balance = Number(checkout.dataset.balance);
    const submit = $('[type="submit"]', checkout);
    const update = () => {
      const plan = $('[name="plan"]:checked', checkout);
      const method = $('[name="pay"]:checked', checkout).value;
      const base = Number($('[name="period"]:checked', checkout).value === 'year' ? plan.dataset.year : plan.dataset.month);
      const off = base * rate;
      const tax = (base - off) * 0.1;
      const total = Math.round(base - off + tax);
      const short = method === 'wallet' && total > balance;
      const fromWallet = method === 'gate' || short ? 0 : Math.min(balance, total);
      const viaGateway = short ? 0 : total - fromWallet;
      byId('s-base').textContent = money(base);
      byId('s-off').textContent = money(off);
      byId('s-tax').textContent = money(tax);
      byId('s-total').textContent = money(total);
      byId('s-wallet').textContent = money(fromWallet);
      byId('s-gate').textContent = money(viaGateway);
      byId('wallet-short').hidden = !short;
      submit.disabled = short;
      checkout.dataset.next = viaGateway ? 'payment-gateway.html' : 'payment-success.html';
      checkout.dataset.ok = viaGateway ? 'در حال رفتن به درگاه آزمایشی…' : 'پرداخت از کیف پول (نمایشی)…';
    };
    const wanted = new URLSearchParams(location.search).get('plan');
    const preset = wanted && $$('[name="plan"]', checkout).find(r => r.value === wanted);
    if (preset) preset.checked = true;
    checkout.addEventListener('change', update);
    byId('apply').addEventListener('click', () => {
      const code = byId('coupon').value.trim().toUpperCase();
      rate = code === 'TALK20' ? 0.2 : 0;
      byId('coupon-msg').textContent = rate ? 'کد تخفیف ۲۰٪ اعمال شد (نمایشی).' : 'این کد معتبر نیست.';
      update();
    });
    update();
  }

  // Test gateway and result pages: ?for=wallet means a wallet charge, otherwise a plan purchase
  const query = new URLSearchParams(location.search);
  if (location.search) $$('a[data-keep]').forEach(a => { a.href = a.getAttribute('href') + location.search; });
  $$('[data-for]').forEach(el => { el.hidden = el.dataset.for !== (query.get('for') || 'plan'); });
  $$('[data-amount]').forEach(el => { el.textContent = money(Number(query.get('amount')) || 0); });

  // Meeting room (simulated): side panels, screen share, record, camera, leave
  const room = byId('room');
  if (room) {
    const openers = $$('[data-panel]', room);
    let last;
    const show = key => {
      openers.forEach(b => b.setAttribute('aria-expanded', b.dataset.panel === key));
      $$('.side-panel', room).forEach(p => { p.hidden = p.id !== `p-${key}`; });
    };
    openers.forEach(b => b.addEventListener('click', () => {
      last = b;
      show(b.getAttribute('aria-expanded') === 'true' ? '' : b.dataset.panel);
    }));
    const close = () => { show(''); if (last) last.focus(); };
    $$('[data-close]', room).forEach(b => b.addEventListener('click', close));
    room.addEventListener('keydown', e => { if (e.key === 'Escape' && $('.side-panel:not([hidden])', room)) close(); });
    // runs after the delegated aria-pressed flip above
    room.addEventListener('click', e => {
      const b = e.target.closest('[data-ctrl]');
      if (b) setTimeout(() => {
        const on = b.getAttribute('aria-pressed') === 'true';
        if (b.id === 't-share') byId('screen').hidden = !on;
        if (b.id === 't-rec') byId('rec').hidden = !on;
        if (b.id === 't-cam') byId('me').classList.toggle('camera-off', !on);
      });
    });
    byId('end').addEventListener('click', () => {
      byId('leave').addEventListener('hidden.bs.modal', () => {
        room.style.display = 'none';
        const ended = byId('ended');
        ended.hidden = false;
        $('h1', ended).focus();
      }, { once: true });
    });
  }

  // Meeting clock
  $$('[data-clock]').forEach(el => {
    let s = Number(el.dataset.clock);
    setInterval(() => {
      s += 1;
      el.textContent = [Math.floor(s / 60), s % 60].map(n => fa(n).padStart(2, '۰')).join(':');
    }, 1000);
  });

  window.tkToast = toast;
})();
