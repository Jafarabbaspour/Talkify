console.log("toastrOption.js loaded");
console.log("before showToaster");

function showToaster(message, type, title = null) {
    console.log("showToaster defined");
}

console.log(typeof showToaster);

toastr.options.newestOnTop = false;
toastr.options.progressBar = true;
toastr.options.positionClass = "toast-bottom-right";
toastr.options.showMethod = 'fadeIn';
toastr.options.hideMethod = 'fadeOut';
toastr.options.closeMethod = 'fadeOut';
toastr.options.timeOut = 1800;
toastr.options.extendedTimeOut = 600;
toastr.options.rtl = true;