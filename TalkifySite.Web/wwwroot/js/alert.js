function showSweetAlert(message, icon) {
    if (icon === null || icon === undefined || icon === '') {
        icon = 'info';
    }
    $(() => {
        Swal.fire({
            icon: icon,
            title: message,
            confirmButtonText: "تایید"
        });
    })
}
function showToaster(message, type, title = null) {

    switch (type) {
        case 'warning': {
            toastr.warning(message, `<strong>${title ?? "هشدار"}</strong>`);
            break;
        }
        case 'info': {
            toastr.info(message, `<strong>${title ?? "اطلاع رسانی"}</strong>`);
            break;
        }
        case 'success': {
            toastr.success(message, `<strong>${title ?? "موفقیت آمیز"}</strong>`);
            break;
        }
        case 'error': {
            toastr.error(message, `<strong>${title ?? "خطا"}</strong>`);
            break;
        }
    }
}