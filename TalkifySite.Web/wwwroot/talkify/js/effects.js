// Scroll reveal, count-up, cursor spotlight. Page stays complete without it.
(() => {
  const root = document.documentElement;
  const calm = matchMedia('(prefers-reduced-motion: reduce)').matches;
  const fa = n => n.toLocaleString('fa-IR');

  const count = el => {
    const target = Number(el.dataset.count);
    const start = performance.now();
    const step = now => {
      const p = calm ? 1 : Math.min((now - start) / 1400, 1);
      el.textContent = fa(Math.round(target * (1 - (1 - p) ** 3)));
      if (p < 1) requestAnimationFrame(step);
    };
    requestAnimationFrame(step);
  };

  const seen = new IntersectionObserver(entries => entries.forEach(({ isIntersecting, target }) => {
    if (!isIntersecting) return;
    seen.unobserve(target);
    target.classList.add('in');
    if (target.dataset.count) count(target);
  }), { threshold: .15 });
  document.querySelectorAll('.reveal, [data-count]').forEach(el => seen.observe(el));
  root.classList.add('js');

  document.querySelectorAll('.cell').forEach(cell => cell.addEventListener('pointermove', e => {
    const box = cell.getBoundingClientRect();
    cell.style.setProperty('--x', `${e.clientX - box.left}px`);
    cell.style.setProperty('--y', `${e.clientY - box.top}px`);
  }));

})();
