// The whiteboard of the live room. Strokes travel over LiveKit data messages; the server keeps nothing.
// LiveKit vouches for who sent a message, so every receiver checks the rules itself:
// the host opens, clears and decides who may write; others change only their own strokes.
window.meetingBoard = (room, { RoomEvent, code, isHost, onToggle, toast }) => {
  const byId = id => document.getElementById(id);
  const board = byId('board');
  const bar = board.querySelector('.board-bar');
  const paper = board.querySelector('.board-paper');
  const base = byId('board-base').getContext('2d');
  const top = byId('board-live').getContext('2d');
  const openBtn = byId('board-btn');
  const WIDTH = 1600, HEIGHT = 900;
  const COLORS = ['#111827', '#dc2626', '#15803d', '#ea580c', '#facc15'];
  const LINES = [3, 7, 14], FONTS = [28, 40, 64];
  const KINDS = ['pen', 'hl', 'line', 'rect', 'oval', 'text'];
  const FREE = ['pen', 'hl'];
  const MAX_NUMBERS = 1200; // one stroke, so a message stays far below LiveKit's size limit
  const MAX_STROKES = 3000;
  const storeKey = `tk-board-${code}`;

  let strokes = [];
  const live = new Map();
  let open = false, allow = false;
  let tool = 'pen', color = 0, size = 1;

  const isTeacher = p => !!p && p.identity.startsWith('h');
  const mayDraw = p => isTeacher(p) || (allow && !!p?.permissions?.canPublish && !!p?.permissions?.canPublishData);
  const canDraw = () => open && mayDraw(room.localParticipant);

  // ---- what arrives is data from another browser: keep only what has the right shape
  const clean = (m, by) => {
    if (!m || typeof m.n !== 'string' || !/^[a-z0-9]{1,16}$/.test(m.n) || !KINDS.includes(m.k)) return null;
    if (!Array.isArray(m.p) || m.p.length < 2 || m.p.length > MAX_NUMBERS || m.p.length % 2) return null;
    if (!FREE.includes(m.k) && m.k !== 'text' && m.p.length !== 4) return null;
    const p = m.p.map((v, i) => Math.max(0, Math.min(i % 2 ? HEIGHT : WIDTH, Math.round(Number(v)) || 0)));
    return { id: `${by}:${m.n}`, by, n: m.n, k: m.k, c: COLORS[m.c] ? m.c : 0, w: LINES[m.w] ? m.w : 1, p, s: m.k === 'text' ? String(m.s ?? '').slice(0, 200) : '' };
  };

  // ---- drawing
  const family = getComputedStyle(document.body).fontFamily;
  const draw = (g, s) => {
    g.save();
    g.strokeStyle = g.fillStyle = COLORS[s.c];
    g.lineCap = g.lineJoin = 'round';
    g.lineWidth = LINES[s.w] * (s.k === 'hl' ? 4 : 1);
    if (s.k === 'hl') g.globalAlpha = .35;
    const [x, y, x2, y2] = s.p;
    g.beginPath();
    if (s.k === 'text') {
      g.font = `${FONTS[s.w]}px ${family}`;
      g.direction = 'rtl'; g.textAlign = 'right'; g.textBaseline = 'top';
      g.fillText(s.s, x, y);
    } else if (s.k === 'rect') g.strokeRect(x, y, x2 - x, y2 - y);
    else if (s.k === 'oval') { g.ellipse((x + x2) / 2, (y + y2) / 2, Math.abs(x2 - x) / 2, Math.abs(y2 - y) / 2, 0, 0, Math.PI * 2); g.stroke(); }
    else {
      g.moveTo(x, y);
      if (s.p.length === 2) g.lineTo(x + .1, y);
      for (let i = 2; i < s.p.length; i += 2) g.lineTo(s.p[i], s.p[i + 1]);
      g.stroke();
    }
    g.restore();
  };
  const paint = () => { base.clearRect(0, 0, WIDTH, HEIGHT); strokes.forEach(s => draw(base, s)); };
  let frame = 0;
  const paintLive = () => {
    frame ||= requestAnimationFrame(() => { frame = 0; top.clearRect(0, 0, WIDTH, HEIGHT); live.forEach(s => draw(top, s)); });
  };

  // ---- the host's copy survives a reload of the host's tab
  const save = () => {
    if (!isHost) return;
    try { sessionStorage.setItem(storeKey, JSON.stringify({ open, allow, strokes })); } catch { /* full or blocked: the board still works */ }
  };
  const put = s => {
    const i = strokes.findIndex(x => x.id === s.id);
    if (i >= 0) strokes[i] = s; else if (strokes.length < MAX_STROKES) strokes.push(s);
  };
  const remove = id => { strokes = strokes.filter(x => x.id !== id); paint(); save(); };
  const wipe = () => { strokes = []; live.clear(); paint(); paintLive(); save(); };

  // a saved or received board: strokes already here but missing there are newer, so they stay
  const restore = state => {
    if (!state || !Array.isArray(state.strokes)) return;
    const theirs = state.strokes.slice(0, MAX_STROKES).map(s => clean(s, String(s?.by ?? ''))).filter(Boolean);
    const ids = new Set(theirs.map(s => s.id));
    strokes = [...theirs, ...strokes.filter(s => !ids.has(s.id))];
    open = !!state.open; allow = !!state.allow;
    paint();
    refresh();
  };

  // ---- layout and toolbar
  const refresh = () => {
    const changed = board.hidden === open;
    board.hidden = !open;
    board.parentElement.classList.toggle('boarding', open);
    openBtn?.setAttribute('aria-pressed', open);
    const may = canDraw();
    bar.querySelectorAll('[data-draw]').forEach(el => { el.hidden = !may; });
    paper.classList.toggle('drawing', may);
    byId('board-allow')?.setAttribute('aria-pressed', allow);
    if (!may) cancel();
    if (changed) onToggle();
  };

  const send = msg => room.localParticipant
    .publishData(new TextEncoder().encode(JSON.stringify(msg)), { reliable: true, topic: 'wb' })
    .catch(e => console.warn(e));
  const sendBoard = to => room.localParticipant
    .sendText(JSON.stringify({ open, allow, strokes }), { topic: 'wb-snap', destinationIdentities: to })
    .catch(e => console.warn(e));

  // ---- my own hand
  let current = null, pending = [], timer = 0;
  const newId = () => `${Date.now().toString(36)}${Math.random().toString(36).slice(2, 6)}`;
  const point = e => {
    const r = paper.getBoundingClientRect();
    return [Math.round(Math.max(0, Math.min(1, (e.clientX - r.left) / r.width)) * WIDTH),
            Math.round(Math.max(0, Math.min(1, (e.clientY - r.top) / r.height)) * HEIGHT)];
  };
  const flush = () => {
    clearTimeout(timer); timer = 0;
    if (!current) return;
    const p = FREE.includes(current.k) ? pending.splice(0) : current.p;
    if (p.length) send({ op: 'seg', n: current.n, k: current.k, c: current.c, w: current.w, p });
  };
  const commit = s => {
    live.delete(s.id); put(s); draw(base, s); paintLive(); save();
    send({ op: 'end', n: s.n, k: s.k, c: s.c, w: s.w, p: s.p, s: s.s });
  };
  const finish = () => {
    if (!current) return;
    const s = current;
    current = null; pending = []; clearTimeout(timer); timer = 0;
    commit(s);
  };
  const cancel = () => {
    if (current) live.delete(current.id);
    current = null; pending = []; clearTimeout(timer); timer = 0;
    paper.querySelector('input')?.remove();
    paintLive();
  };
  const start = (p, k = tool) => {
    const n = newId(), me = room.localParticipant.identity;
    current = { id: `${me}:${n}`, by: me, n, k, c: color, w: size, p: FREE.includes(k) ? [...p] : [...p, ...p], s: '' };
    pending = [...p];
    live.set(current.id, current);
    paintLive();
  };

  // ---- eraser: takes away a whole stroke
  const near = (x, y, ax, ay, bx, by, d) => {
    const dx = bx - ax, dy = by - ay;
    const t = dx || dy ? Math.max(0, Math.min(1, ((x - ax) * dx + (y - ay) * dy) / (dx * dx + dy * dy))) : 0;
    return Math.hypot(x - ax - t * dx, y - ay - t * dy) <= d;
  };
  const hits = (s, x, y) => {
    const d = 12 + LINES[s.w] * (s.k === 'hl' ? 2 : .5);
    const [ax, ay, bx, by] = s.p;
    if (s.k === 'text') {
      base.font = `${FONTS[s.w]}px ${family}`;
      const w = base.measureText(s.s).width;
      return x >= ax - w - d && x <= ax + d && y >= ay - d && y <= ay + FONTS[s.w] + d;
    }
    if (s.k === 'rect') return near(x, y, ax, ay, bx, ay, d) || near(x, y, bx, ay, bx, by, d) || near(x, y, bx, by, ax, by, d) || near(x, y, ax, by, ax, ay, d);
    if (s.k === 'oval') return Array.from({ length: 48 }, (_, i) => i / 48 * Math.PI * 2)
      .some(a => Math.hypot(x - (ax + bx) / 2 - Math.cos(a) * Math.abs(bx - ax) / 2, y - (ay + by) / 2 - Math.sin(a) * Math.abs(by - ay) / 2) <= d + 6);
    if (s.p.length === 2) return Math.hypot(x - ax, y - ay) <= d;
    for (let i = 0; i + 3 < s.p.length; i += 2) if (near(x, y, s.p[i], s.p[i + 1], s.p[i + 2], s.p[i + 3], d)) return true;
    return false;
  };
  const erase = ([x, y]) => {
    const me = room.localParticipant.identity;
    const found = [...strokes].reverse().find(s => (isHost || s.by === me) && hits(s, x, y));
    if (found) { remove(found.id); send({ op: 'del', id: found.id }); }
  };

  // ---- typed text
  const typeAt = ([x, y]) => {
    const input = document.createElement('input');
    input.className = 'board-text';
    input.maxLength = 200;
    input.dir = 'rtl';
    input.setAttribute('aria-label', 'متن روی تخته');
    input.style.right = `${(WIDTH - x) / WIDTH * 100}%`;
    input.style.top = `${y / HEIGHT * 100}%`;
    input.style.color = COLORS[color];
    const style = { c: color, w: size };
    const done = keep => {
      if (!input.isConnected) return;
      const text = input.value.trim();
      input.remove();
      if (keep && text && canDraw()) {
        const n = newId(), me = room.localParticipant.identity;
        commit({ id: `${me}:${n}`, by: me, n, k: 'text', ...style, p: [x, y], s: text });
      }
    };
    input.addEventListener('keydown', e => {
      e.stopPropagation();
      if (e.key === 'Enter') done(true);
      if (e.key === 'Escape') done(false);
    });
    input.addEventListener('blur', () => done(true));
    paper.append(input);
    input.focus();
  };

  let erasing = false;
  paper.addEventListener('pointerdown', e => {
    if (e.target.tagName !== 'CANVAS' || !canDraw() || !e.isPrimary || e.button > 0) return;
    e.preventDefault();
    const typing = paper.querySelector('input');
    if (typing) return typing.blur();
    const p = point(e);
    if (tool === 'text') return typeAt(p);
    paper.setPointerCapture(e.pointerId);
    if (tool === 'eraser') { erasing = true; return erase(p); }
    start(p);
    timer = setTimeout(flush, 60);
  });
  paper.addEventListener('pointermove', e => {
    if (erasing) return erase(point(e));
    if (!current) return;
    const p = point(e);
    if (!FREE.includes(current.k)) current.p.splice(2, 2, ...p);
    else {
      current.p.push(...p); pending.push(...p);
      // a very long line goes on as a second stroke
      if (current.p.length >= MAX_NUMBERS) { finish(); start(p); }
    }
    paintLive();
    timer ||= setTimeout(flush, 60);
  });
  ['pointerup', 'pointercancel'].forEach(name => paper.addEventListener(name, () => { erasing = false; finish(); }));

  // ---- toolbar
  const pick = (attr, apply) => bar.querySelectorAll(`[${attr}]`).forEach(b => b.addEventListener('click', () => {
    bar.querySelectorAll(`[${attr}]`).forEach(x => x.setAttribute('aria-pressed', x === b));
    apply(b.getAttribute(attr));
  }));
  pick('data-tool', v => { tool = v; });
  pick('data-color', v => { color = Number(v); });
  pick('data-size', v => { size = Number(v); });
  byId('board-undo').addEventListener('click', () => {
    const mine = [...strokes].reverse().find(s => s.by === room.localParticipant.identity);
    if (mine && canDraw()) { remove(mine.id); send({ op: 'del', id: mine.id }); }
  });
  byId('board-clear')?.addEventListener('click', () => {
    if (strokes.length && confirm('همه نوشته‌های تخته پاک شود؟')) { wipe(); send({ op: 'clear' }); }
  });
  byId('board-save').addEventListener('click', () => {
    const c = document.createElement('canvas');
    c.width = WIDTH; c.height = HEIGHT;
    const g = c.getContext('2d');
    g.fillStyle = '#fff'; g.fillRect(0, 0, WIDTH, HEIGHT);
    g.drawImage(base.canvas, 0, 0);
    c.toBlob(blob => {
      const a = document.createElement('a');
      a.href = URL.createObjectURL(blob);
      a.download = `whiteboard-${code}.png`;
      a.click();
      setTimeout(() => URL.revokeObjectURL(a.href), 1000);
    });
  });
  const announce = () => { refresh(); save(); send({ op: 'ui', open, allow }); };
  // the second button is the same switch inside the phone's more menu
  [openBtn, document.querySelector('[data-live-alias="board"]')].forEach(b => b?.addEventListener('click', () => { open = !open; announce(); }));
  byId('board-allow')?.addEventListener('click', () => { allow = !allow; if (!allow) { live.clear(); paintLive(); } announce(); });

  // ---- what others do
  room
    .on(RoomEvent.DataReceived, (data, from, kind, topic) => {
      if (topic !== 'wb' || !from) return;
      let m;
      try { m = JSON.parse(new TextDecoder().decode(data)); } catch { return; }
      if (!m) return;
      if (m.op === 'ui' || m.op === 'clear') {
        if (!isTeacher(from)) return;
        if (m.op === 'clear') return wipe();
        const opened = !open && !!m.open;
        open = !!m.open; allow = !!m.allow;
        if (!allow) { live.clear(); paintLive(); }
        refresh();
        if (opened) toast('تخته سفید باز شد.');
        return;
      }
      if (!mayDraw(from)) return;
      if (m.op === 'del') {
        const id = String(m.id);
        if (isTeacher(from) || id.startsWith(`${from.identity}:`)) { remove(id); save(); }
        return;
      }
      const s = clean(m, from.identity);
      if (!s) return;
      if (m.op === 'seg') {
        const before = live.get(s.id);
        if (before && FREE.includes(s.k)) before.p.push(...s.p.slice(0, MAX_NUMBERS - before.p.length));
        else live.set(s.id, s);
        paintLive();
      } else if (m.op === 'end') {
        live.delete(s.id); put(s); paint(); paintLive(); save();
      }
    })
    .on(RoomEvent.ParticipantActive, p => { if (isHost && (open || strokes.length)) sendBoard([p.identity]); })
    .on(RoomEvent.ParticipantPermissionsChanged, () => refresh())
    .on(RoomEvent.ParticipantDisconnected, p => { [...live.values()].forEach(s => { if (s.by === p.identity) live.delete(s.id); }); paintLive(); });

  room.registerTextStreamHandler('wb-snap', async (reader, from) => {
    if (!String(from?.identity).startsWith('h')) return;
    try { restore(JSON.parse(await reader.readAll())); } catch (e) { console.warn(e); }
  });

  return {
    // call after the room is connected
    connected: () => {
      if (isHost) try { restore(JSON.parse(sessionStorage.getItem(storeKey))); } catch { /* start empty */ }
      refresh();
      if (isHost && (open || strokes.length) && room.remoteParticipants.size) sendBoard([...room.remoteParticipants.keys()]);
    }
  };
};
