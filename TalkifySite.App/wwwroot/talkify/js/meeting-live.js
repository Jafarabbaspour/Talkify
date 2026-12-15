// The live meeting room. Video, audio and screen share run through LiveKit; the server only issues the token
// (after its own checks) and keeps the waiting-room state. Needs vendor/livekit-client.umd.js.
(() => {
  const root = document.getElementById('live-room');
  if (!root) return;

  const code = root.dataset.code;
  const base = `/m/${code}`;
  const $ = (s, el = document) => el.querySelector(s);
  const $$ = (s, el = document) => [...el.querySelectorAll(s)];
  const byId = id => document.getElementById(id);
  const fa = n => Number(n).toLocaleString('fa-IR', { useGrouping: false });
  const af = $('input[name="__RequestVerificationToken"]')?.value;
  const post = (path, body = {}) => fetch(`${base}/${path}`, {
    method: 'POST',
    headers: { RequestVerificationToken: af, 'Content-Type': 'application/x-www-form-urlencoded' },
    body: new URLSearchParams(body)
  });

  const toast = text => {
    const el = document.createElement('div');
    el.className = 'toast';
    el.innerHTML = '<div class="toast-body"></div>';
    el.firstChild.textContent = text;
    byId('toasts').append(el);
    el.addEventListener('hidden.bs.toast', () => el.remove());
    new bootstrap.Toast(el, { delay: 4000 }).show();
  };
  const fatal = text => {
    byId('start').innerHTML = '<div class="live-fatal"><h2 class="h5"></h2><a class="btn btn-primary mt-3" href="">تلاش دوباره</a></div>';
    $('#start h2').textContent = text;
    $('#start a').setAttribute('href', base);
  };

  // ---- side panels (the same behaviour as the template room)
  const openers = $$('[data-panel]', root);
  const show = key => {
    openers.forEach(b => b.setAttribute('aria-expanded', b.dataset.panel === key));
    $$('.side-panel', root).forEach(p => { p.hidden = p.id !== `p-${key}`; });
    if (key === 'chat') { unread = 0; byId('unread').hidden = true; byId('msg')?.focus(); }
  };
  let unread = 0;
  openers.forEach(b => b.addEventListener('click', () => show(b.getAttribute('aria-expanded') === 'true' ? '' : b.dataset.panel)));
  $$('[data-close]', root).forEach(b => b.addEventListener('click', () => show('')));
  root.addEventListener('keydown', e => { if (e.key === 'Escape') show(''); });
  $$('[data-copy]').forEach(b => b.addEventListener('click', () =>
    navigator.clipboard?.writeText(b.dataset.copy).then(() => toast('لینک کپی شد.'), () => toast(b.dataset.copy))));

  const L = window.LivekitClient;
  if (!L) { fatal('کتابخانه ویدیو بارگذاری نشد. فایل livekit-client.umd.js را در wwwroot/talkify/js/vendor بگذارید.'); return; }
  const { Room, RoomEvent, Track } = L;

  let room;
  let leaving = false;
  const tiles = new Map();
  const isHost = root.dataset.host === 'true';
  const isViewer = root.dataset.viewer === 'true';
  // webinar: the stage belongs to the teacher; attendees appear only while they are allowed to speak
  const isWebinar = root.dataset.webinar === 'true';
  const isTeacher = p => p.identity.startsWith('h');
  const onStage = p => !isWebinar || isTeacher(p) || !!p.permissions?.canPublish;

  // ---- tiles
  const nameOf = p => (p.isLocal ? `${p.name || 'شما'} (شما)` : p.name || 'مهمان');
  const tileFor = p => {
    let t = tiles.get(p.identity);
    if (t) return t;
    const el = document.createElement('figure');
    el.className = 'tile';
    el.innerHTML = '<img class="avatar" src="/talkify/images/person-1.svg" alt=""><video autoplay playsinline muted></video><figcaption><span></span><svg class="ico" aria-hidden="true" hidden><use href="#i-mic"/></svg><span class="visually-hidden" hidden>بی‌صدا</span><span class="hand" hidden>دست بالا</span></figcaption>';
    byId('tiles').append(el);
    t = { el, video: $('video', el), name: $('figcaption span', el), mute: $('figcaption svg', el), muteText: $('.visually-hidden', el), hand: $('.hand', el) };
    t.video.hidden = true;
    if (p.isLocal) t.video.classList.add('mirror');
    tiles.set(p.identity, t);
    return t;
  };
  const placeTeacher = () => {
    const el = isWebinar && [...tiles].find(([id]) => id.startsWith('h'))?.[1].el;
    if (!el) return;
    el.classList.add('teacher');
    // while the board or a screen is shown the teacher's camera becomes the small circle in its corner
    const home = !byId('board').hidden ? byId('board') : byId('screen').hidden ? byId('tiles') : byId('screen');
    if (el.parentElement !== home) home.append(el);
  };
  const refreshTile = p => {
    if (!onStage(p)) return dropTile(p);
    const t = tileFor(p);
    t.name.textContent = nameOf(p);
    const cam = p.getTrackPublication(Track.Source.Camera);
    const on = !!(cam && cam.track && !cam.isMuted);
    if (on) cam.track.attach(t.video); else if (cam?.track) cam.track.detach(t.video);
    t.video.hidden = !on;
    t.el.classList.toggle('has-video', on);
    const silent = !p.isMicrophoneEnabled;
    t.mute.hidden = t.muteText.hidden = !silent;
    t.hand.hidden = p.attributes?.hand !== '1';
    byId('tiles').dataset.count = tiles.size;
    placeTeacher();
  };
  const dropTile = p => { tiles.get(p.identity)?.el.remove(); tiles.delete(p.identity); byId('tiles').dataset.count = tiles.size; };

  // ---- people panel
  const renderPeople = () => {
    const list = byId('people');
    list.replaceChildren();
    const all = [room.localParticipant, ...room.remoteParticipants.values()]
        .sort((a, b) => (b.attributes?.hand === '1') - (a.attributes?.hand === '1'));
    byId('count').textContent = fa(all.length);
    all.forEach(p => {
      const li = document.createElement('li');
      li.innerHTML = '<img class="face" src="/talkify/images/person-1.svg#face" width="36" height="36" alt=""><div class="grow"><strong></strong></div><span><svg class="ico" aria-hidden="true"><use href="#i-mic"/></svg><span class="visually-hidden"></span></span>';
      $('strong', li).textContent = nameOf(p);
      const mic = $('span', li);
      mic.className = p.isMicrophoneEnabled ? '' : 'off';
      $('.visually-hidden', li).textContent = p.isMicrophoneEnabled ? 'میکروفون روشن' : 'بی‌صدا';
      if (p.attributes?.hand === '1') $('strong', li).insertAdjacentHTML('afterend', ' <small class="text-warning">دست بالا</small>');
      if (isHost && !p.isLocal) {
        const id = Number(p.identity.slice(1));
        if (p.isMicrophoneEnabled) {
          li.insertAdjacentHTML('beforeend', '<button class="btn btn-outline-secondary btn-sm" type="button" data-mute>بی‌صدا</button>');
          $('[data-mute]', li).addEventListener('click', () => muteOnServer(id));
        }
        if (isWebinar) {
          const act = (label, path, body) => {
            const b = document.createElement('button');
            b.type = 'button';
            b.className = 'btn btn-outline-secondary btn-sm';
            b.textContent = label;
            b.addEventListener('click', () => hostAction(path, { id, ...body }));
            li.append(b);
          };
          const speaks = !!p.permissions?.canPublish;
          act(speaks ? 'گرفتن میکروفون' : 'اجازه صحبت', 'speak', { allow: !speaks });
          if (byId('chat-all') && !chatClosed) {
            const chats = !!p.permissions?.canPublishData;
            act(chats ? 'بستن گفتگو' : 'باز کردن گفتگو', 'chat', { blocked: chats });
          }
        }
        li.insertAdjacentHTML('beforeend', '<button class="btn btn-icon" type="button" aria-label="حذف از جلسه"><svg class="ico" aria-hidden="true"><use href="#i-x"/></svg></button>');
        const rm = $('button.btn-icon', li);
        rm.setAttribute('aria-label', `حذف ${nameOf(p)} از جلسه`);
        rm.addEventListener('click', async () => { if (confirm(`${nameOf(p)} از جلسه حذف شود؟`)) { await post('remove', { id }); } });
      }
      list.append(li);
    });
  };

  // ---- teacher: who may speak or write
  let chatClosed = root.dataset.chatClosed === 'true';
  const chatAll = byId('chat-all');
  const showChatAll = () => { if (chatAll) chatAll.textContent = chatClosed ? 'باز کردن گفتگوی همه' : 'بستن گفتگوی همه'; };
  showChatAll();
  const hostAction = async (path, body) => {
    const r = await post(path, body);
    if (!r.ok) toast((await r.json().catch(() => ({}))).message || 'انجام نشد.');
    return r.ok;
  };
  chatAll?.addEventListener('click', async () => {
    if (!await hostAction('chat', { blocked: !chatClosed })) return;
    chatClosed = !chatClosed;
    showChatAll(); renderPeople();
  });

  // ---- what I may do, as the server set it
  const applyRights = () => {
    const rights = room.localParticipant.permissions;
    if (!rights) return;
    if (isViewer) { controls.mic.hidden = controls.cam.hidden = !rights.canPublish; }
    const input = byId('msg');
    if (input) {
      input.disabled = $('#say button').disabled = !rights.canPublishData;
      input.placeholder = rights.canPublishData ? 'پیام بنویسید' : 'استاد گفتگوی شما را بسته است';
    }
  };

  // ---- controls
  const controls = { mic: $('[data-live="mic"]'), cam: $('[data-live="cam"]'), share: $('[data-live="share"]') };
  const refreshControls = () => {
    const lp = room.localParticipant;
    controls.mic?.setAttribute('aria-pressed', lp.isMicrophoneEnabled);
    controls.cam?.setAttribute('aria-pressed', lp.isCameraEnabled);
    controls.share?.setAttribute('aria-pressed', lp.isScreenShareEnabled);
    refreshTile(lp);
    renderPeople();
  };
  // shortcut: the plan's camera limit is checked in the browser only; two people switching on at the same
  // moment can both get through. Enforce it from LiveKit webhooks if plans are sold on this number.
  const cameraFull = () => {
    const max = Number(root.dataset.maxCameras);
    if (!max || room.localParticipant.isCameraEnabled) return false;
    if ([...room.remoteParticipants.values()].filter(p => p.isCameraEnabled).length < max) return false;
    toast(`طرح این جلسه حداکثر ${max} تصویر همزمان دارد.`);
    return true;
  };
  const toggle = async (what, fn) => {
    try { await fn(); } catch (e) { toast(what); console.warn(e); }
    refreshControls();
  };
  controls.mic?.addEventListener('click', () => toggle('میکروفون روشن نشد. اجازه مرورگر را بررسی کنید.', () => room.localParticipant.setMicrophoneEnabled(!room.localParticipant.isMicrophoneEnabled)));
  controls.cam?.addEventListener('click', () => cameraFull() || toggle('دوربین روشن نشد. اجازه مرورگر را بررسی کنید.', () => room.localParticipant.setCameraEnabled(!room.localParticipant.isCameraEnabled)));
  controls.share?.addEventListener('click', () => toggle('اشتراک صفحه شروع نشد.', () => room.localParticipant.setScreenShareEnabled(!room.localParticipant.isScreenShareEnabled)));

  // ---- raise hand (a participant attribute, so people who join later still see it)
  const handBtn = byId('hand-btn');
  handBtn?.addEventListener('click', async () => {
    const on = room.localParticipant.attributes?.hand !== '1';
    await room.localParticipant.setAttributes({ hand: on ? '1' : '' });
    showHand(on);
    refreshTile(room.localParticipant); renderPeople();
  });
  const showHand = on => {
    handBtn.setAttribute('aria-pressed', on);
    ($('span', handBtn) || handBtn).textContent = on ? 'پایین آوردن دست' : 'بلند کردن دست';
  };

  // ---- host: lock the meeting, mute
  const lockBtn = byId('lock-btn');
  const showLock = locked => {
    byId('lock-badge').hidden = !locked;
    if (lockBtn) { lockBtn.textContent = locked ? 'باز کردن قفل جلسه' : 'قفل کردن جلسه'; lockBtn.dataset.locked = locked; }
  };
  showLock(root.dataset.locked === 'true');
  lockBtn?.addEventListener('click', async () => {
    const r = await post('lock', { locked: lockBtn.dataset.locked !== 'true' });
    if (r.ok) { const { locked } = await r.json(); showLock(locked); toast(locked ? 'جلسه قفل شد؛ کسی نمی‌تواند وارد شود.' : 'قفل جلسه باز شد.'); }
  });
  const muteOnServer = async id => {
    const r = await post('mute', id ? { id } : {});
    toast(r.ok ? (id ? 'شرکت‌کننده بی‌صدا شد.' : 'همه بی‌صدا شدند.') : (await r.json().catch(() => ({}))).message || 'بی‌صدا کردن ممکن نشد.');
  };
  byId('mute-all')?.addEventListener('click', () => muteOnServer());

  // ---- settings: choose devices
  const deviceKinds = [['audioinput', 'dev-mic'], ['videoinput', 'dev-cam'], ['audiooutput', 'dev-spk']];
  const fillDevices = async () => {
    for (const [kind, id] of deviceKinds) {
      const sel = byId(id);
      const list = await Room.getLocalDevices(kind, false).catch(() => []);
      sel.replaceChildren(...list.map((d, i) => new Option(d.label || `دستگاه ${fa(i + 1)}`, d.deviceId)));
      if (kind === 'audiooutput') byId('spk-box').hidden = list.length === 0;
      const current = room.getActiveDevice?.(kind);
      if (current) sel.value = current;
    }
  };
  deviceKinds.forEach(([kind, id]) => byId(id).addEventListener('change', async e => {
    try { await room.switchActiveDevice(kind, e.target.value); } catch (err) { toast('تغییر دستگاه ممکن نشد.'); console.warn(err); }
  }));
  $('[data-panel="settings"]', root)?.addEventListener('click', () => { if (room) fillDevices(); });

  // ---- recording (the host's browser records this tab and uploads it; it stops if the host leaves)
  let rec = null;
  const recBtn = byId('rec-btn');
  const showRec = () => {
    const anyone = [room.localParticipant, ...room.remoteParticipants.values()].some(p => p.attributes?.rec === '1');
    byId('rec').hidden = !anyone;
  };
  const stopRecording = async () => {
    if (!rec) return;
    const r = rec; rec = null;
    recBtn?.setAttribute('aria-pressed', 'false');
    await new Promise(done => { r.recorder.onstop = done; r.recorder.state !== 'inactive' ? r.recorder.stop() : done(); });
    r.display.getTracks().forEach(t => t.stop());
    r.ctx.close();
    await r.chain;
    await post(`rec/${r.id}/finish`, { seconds: Math.round((Date.now() - r.t0) / 1000) });
    await room.localParticipant.setAttributes({ rec: '' });
    showRec();
    toast('ضبط ذخیره شد. در پنل کاربری، بخش «ضبط‌ها» است.');
  };
  const startRecording = async () => {
    if (rec) return stopRecording();
    if (!window.MediaRecorder || !navigator.mediaDevices?.getDisplayMedia) return toast('این مرورگر ضبط را پشتیبانی نمی‌کند. Chrome یا Edge را امتحان کنید.');
    let display;
    try {
      // In the picker choose "This tab" and tick "Share tab audio" so everybody's voice is recorded.
      display = await navigator.mediaDevices.getDisplayMedia({ video: { frameRate: 24 }, audio: true, preferCurrentTab: true, selfBrowserSurface: 'include' });
    } catch { return toast('ضبط شروع نشد.'); }
    const r = await post('rec/start');
    if (!r.ok) { display.getTracks().forEach(t => t.stop()); return toast((await r.json().catch(() => ({}))).message || 'ضبط شروع نشد.'); }
    const { id } = await r.json();

    const ctx = new AudioContext();
    const mix = ctx.createMediaStreamDestination();
    const feed = tracks => tracks.length && ctx.createMediaStreamSource(new MediaStream(tracks)).connect(mix);
    feed(display.getAudioTracks());
    const micTrack = room.localParticipant.getTrackPublication(Track.Source.Microphone)?.track?.mediaStreamTrack;
    if (micTrack) feed([micTrack]);

    const mime = ['video/webm;codecs=vp9,opus', 'video/webm;codecs=vp8,opus', 'video/webm'].find(m => MediaRecorder.isTypeSupported(m));
    const recorder = new MediaRecorder(new MediaStream([...display.getVideoTracks(), ...mix.stream.getAudioTracks()]), { mimeType: mime, videoBitsPerSecond: 2_000_000 });
    rec = { id, recorder, display, ctx, feed, t0: Date.now(), chain: Promise.resolve(), offset: 0 };
    recorder.ondataavailable = e => {
      if (!e.data.size || !rec) return;
      const cur = rec, blob = e.data, at = cur.offset;
      cur.offset += blob.size;
      cur.chain = cur.chain.then(async () => {
        const up = await fetch(`${base}/rec/${cur.id}/chunk?offset=${at}`, { method: 'POST', headers: { RequestVerificationToken: af, 'Content-Type': 'application/octet-stream' }, body: blob });
        if (!up.ok && rec === cur) { toast((await up.json().catch(() => ({}))).message || 'ارسال ضبط ناموفق بود؛ ضبط متوقف شد.'); stopRecording(); }
      });
    };
    display.getVideoTracks()[0].addEventListener('ended', () => stopRecording());
    recorder.start(5000);
    recBtn?.setAttribute('aria-pressed', 'true');
    await room.localParticipant.setAttributes({ rec: '1' });
    showRec();
    toast('ضبط شروع شد.');
  };
  recBtn?.addEventListener('click', startRecording);
  $('[data-live-alias="rec"]')?.addEventListener('click', startRecording);

  // ---- screen share
  const screen = byId('screen');
  const showShare = track => {
    track.attach(byId('screen-video'));
    screen.hidden = false;
    placeTeacher();
  };
  const hideShare = () => { screen.hidden = true; byId('presenting').hidden = true; placeTeacher(); };

  // ---- chat (LiveKit data messages; nothing is stored)
  const log = byId('log');
  const addMessage = (who, text, mine) => {
    if (!log) return;
    const li = document.createElement('li');
    li.className = mine ? 'mine' : '';
    li.innerHTML = '<small></small><p></p>';
    $('small', li).textContent = who;
    $('p', li).textContent = text;
    log.append(li);
    li.scrollIntoView({ block: 'nearest' });
  };
  byId('say')?.addEventListener('submit', async e => {
    e.preventDefault();
    const input = byId('msg');
    const text = input.value.trim().slice(0, 500);
    if (!text) return;
    await room.localParticipant.publishData(new TextEncoder().encode(JSON.stringify({ t: 'chat', m: text })), { reliable: true });
    addMessage('شما', text, true);
    input.value = '';
  });

  // ---- host: waiting room
  const pollWaiting = async () => {
    try {
      const r = await fetch(`${base}/waiting`, { headers: { Accept: 'application/json' } });
      const people = r.ok ? await r.json() : [];
      const list = byId('waiting');
      byId('waiting-box').hidden = people.length === 0;
      byId('waiting-count').textContent = fa(people.length);
      if (people.length > Number(list.dataset.n || 0)) toast('کسی منتظر ورود است.');
      list.dataset.n = people.length;
      list.replaceChildren();
      people.forEach(p => {
        const li = document.createElement('li');
        li.innerHTML = '<img class="face" src="/talkify/images/person-1.svg#face" width="36" height="36" alt=""><div class="grow"><strong></strong><small>مهمان</small></div><button class="btn btn-primary" type="button">پذیرش</button><button class="btn btn-outline-secondary" type="button">رد</button>';
        $('strong', li).textContent = p.name;
        const [yes, no] = $$('button', li);
        yes.addEventListener('click', async () => { await post('admit', { id: p.id, allow: true }); pollWaiting(); });
        no.addEventListener('click', async () => { await post('admit', { id: p.id, allow: false }); pollWaiting(); });
        list.append(li);
      });
    } catch { /* try again on the next tick */ }
  };

  // ---- leaving
  const goEnded = () => { leaving = true; location.href = `${base}/ended`; };
  byId('leave-me').addEventListener('click', async () => {
    leaving = true;
    await stopRecording();
    await post('leave');
    room?.disconnect();
    goEnded();
  });
  byId('end-all')?.addEventListener('click', async () => { leaving = true; await stopRecording(); await post('end'); room?.disconnect(); goEnded(); });
  addEventListener('pagehide', () => { if (!leaving) navigator.sendBeacon?.(`${base}/leave`, new URLSearchParams({ __RequestVerificationToken: af })); });

  // ---- start
  const start = async () => {
    const r = await post('token');
    if (r.status === 401) return (location.href = base);
    if (!r.ok) {
      const msg = (await r.json().catch(() => ({}))).message || 'ورود به جلسه ممکن نشد.';
      return /پایان/.test(msg) ? goEnded() : fatal(msg);
    }
    const { url, token, name, expiresAt } = await r.json();

    room = new Room({ adaptiveStream: true, dynacast: true });
    room
      .on(RoomEvent.ParticipantConnected, p => { refreshTile(p); renderPeople(); toast(`${nameOf(p)} وارد شد.`); })
      .on(RoomEvent.ParticipantDisconnected, p => { dropTile(p); renderPeople(); })
      .on(RoomEvent.TrackSubscribed, (track, pub, p) => {
        if (track.kind === Track.Kind.Audio) { document.body.append(track.attach()); return; }
        if (pub.source === Track.Source.ScreenShare) { showShare(track); byId('presenting').textContent = `${nameOf(p)} صفحه را نشان می‌دهد`; byId('presenting').hidden = false; return; }
        refreshTile(p);
      })
      .on(RoomEvent.TrackUnsubscribed, (track, pub, p) => {
        track.detach().forEach(el => el.remove());
        if (pub.source === Track.Source.ScreenShare) hideShare(); else refreshTile(p);
      })
      .on(RoomEvent.ParticipantAttributesChanged, (changed, p) => {
        refreshTile(p); renderPeople(); showRec();
        if (changed.hand === '1' && !p.isLocal) toast(`${nameOf(p)} دست خود را بالا برد.`);
      })
      .on(RoomEvent.LocalTrackPublished, pub => { if (pub.source === Track.Source.Microphone && rec) { const t = pub.track?.mediaStreamTrack; if (t) rec.feed([t]); } if (pub.source === Track.Source.ScreenShare) { showShare(pub.track); byId('presenting').textContent = 'شما صفحه را نشان می‌دهید'; byId('presenting').hidden = false; } refreshControls(); })
      .on(RoomEvent.LocalTrackUnpublished, pub => { if (pub.source === Track.Source.ScreenShare) hideShare(); refreshControls(); })
      .on(RoomEvent.TrackMuted, (pub, p) => { refreshTile(p); renderPeople(); })
      .on(RoomEvent.TrackUnmuted, (pub, p) => { refreshTile(p); renderPeople(); })
      .on(RoomEvent.ParticipantPermissionsChanged, async (before, p) => {
        refreshTile(p); renderPeople();
        if (!p.isLocal) return;
        applyRights();
        const may = !!p.permissions?.canPublish;
        if (isViewer && may !== !!before?.canPublish) {
          toast(may ? 'استاد اجازه صحبت داد. میکروفون یا دوربین را روشن کنید.' : 'اجازه صحبت شما برداشته شد.');
          if (may && p.attributes?.hand === '1') { await p.setAttributes({ hand: '' }); showHand(false); }
          refreshControls();
        }
      })
      .on(RoomEvent.ActiveSpeakersChanged, speakers => {
        const ids = new Set(speakers.map(s => s.identity));
        tiles.forEach((t, id) => t.el.classList.toggle('speaking', ids.has(id)));
      })
      .on(RoomEvent.DataReceived, (data, p) => {
        try {
          const msg = JSON.parse(new TextDecoder().decode(data));
          if (msg.t !== 'chat') return;
          addMessage(p ? nameOf(p) : 'میزبان', String(msg.m).slice(0, 500), false);
          if (byId('p-chat')?.hidden) { unread += 1; const b = byId('unread'); b.textContent = fa(unread); b.hidden = false; }
        } catch { /* not a chat message */ }
      })
      .on(RoomEvent.Disconnected, () => { if (!leaving) { toast('ارتباط شما با جلسه قطع شد.'); setTimeout(goEnded, 1500); } });

    // before connecting, so nothing sent to us on arrival is lost
    const board = window.meetingBoard(room, { RoomEvent, code, isHost, onToggle: placeTeacher, toast });

    try {
      await room.connect(url, token);
    } catch (e) {
      console.warn(e);
      return fatal(`اتصال به سرور جلسه برقرار نشد. اگر سرور LiveKit روشن است، VPN و افزونه‌های مسدودکننده WebRTC را خاموش کنید یا مرورگر دیگری را امتحان کنید. (${e?.message || e})`);
    }
    room.localParticipant.name ||= name;
    byId('start').remove();
    applyRights();
    refreshTile(room.localParticipant);
    board.connected();

    // The choice made in the lobby; a refused permission only costs that one device.
    let prefs = { mic: true, cam: false };
    try { prefs = JSON.parse(sessionStorage.getItem('tk-prefs')) || prefs; } catch { /* keep defaults */ }
    if (!isViewer && prefs.mic) await room.localParticipant.setMicrophoneEnabled(true).catch(() => toast('میکروفون روشن نشد.'));
    if (!isViewer && prefs.cam && !cameraFull()) await room.localParticipant.setCameraEnabled(true).catch(() => toast('دوربین روشن نشد.'));
    room.remoteParticipants.forEach(refreshTile);
    refreshControls();
    if (isHost) { pollWaiting(); setInterval(pollWaiting, 3000); }
    if (isHost && root.dataset.autorecord === 'true') toast('ضبط خودکار فعال است؛ برای شروع روی «ضبط» بزنید.');

    const t0 = Date.now();
    setInterval(() => {
      const s = Math.floor((Date.now() - t0) / 1000);
      byId('timer').textContent = [Math.floor(s / 60), s % 60].map(n => fa(n).padStart(2, '۰')).join(':');
    }, 1000);
    if (expiresAt) {
      const left = new Date(expiresAt) - Date.now() - 5 * 60 * 1000;
      if (left > 0) setTimeout(() => toast('۵ دقیقه به پایان زمان جلسه (محدودیت طرح) مانده است.'), left);
    }
  };
  start();
})();
