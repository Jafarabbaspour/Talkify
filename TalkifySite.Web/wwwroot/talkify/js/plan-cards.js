// Price cards: the user count picks which price rows show; the chosen row sets where "buy" goes.
document.querySelectorAll('[data-plan-card]').forEach(card => {
  const users = card.querySelector('[data-plan-users]');
  const buy = card.querySelector('[data-plan-buy]');
  if (!users || !buy) return;

  const sync = () => {
    card.querySelectorAll('[data-users]').forEach(rows => { rows.hidden = rows.dataset.users !== users.value; });
    const picked = card.querySelector('[data-users]:not([hidden]) input:checked');
    if (picked) buy.href = picked.dataset.href;
  };
  card.addEventListener('change', sync);
  sync(); // the browser may restore an earlier choice after "back"
});
