// Load in <head> so the theme is applied before first paint.
(() => {
  const root = document.documentElement;
  const system = matchMedia('(prefers-color-scheme: dark)');
  const saved = () => { try { return localStorage.getItem('tk-theme'); } catch { return null; } };
  const apply = theme => root.setAttribute('data-bs-theme', theme);

  try { root.classList.toggle('side-mini', localStorage.getItem('tk-side') === 'mini'); } catch { /* storage blocked */ }
  apply(saved() || (system.matches ? 'dark' : 'light'));
  system.addEventListener('change', e => { if (!saved()) apply(e.matches ? 'dark' : 'light'); });

  document.addEventListener('click', e => {
    if (!e.target.closest('[data-theme-toggle]')) return;
    const next = root.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
    apply(next);
    try { localStorage.setItem('tk-theme', next); } catch { /* private mode: theme still switches */ }
  });
})();
