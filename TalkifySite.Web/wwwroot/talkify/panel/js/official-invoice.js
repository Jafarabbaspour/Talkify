// Closing an official-invoice modal without its button files no request: say so.
document.addEventListener('submit', e => {
    const modal = e.target.closest('[data-official-modal]');
    if (modal) modal.dataset.sent = '1';
});
document.addEventListener('hidden.bs.modal', e => {
    if (e.target.matches('[data-official-modal]') && e.target.dataset.sent !== '1')
        toastr.warning('درخواست فاکتور رسمی ثبت نشد.');
});
