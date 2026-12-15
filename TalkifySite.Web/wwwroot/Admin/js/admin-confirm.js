function ConfirmDelete(element, requestUrl, formId = null) {
    Swal.fire({
        title: "حذف",
        text: "آیا از حذف مطمئن هستید ؟",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "تایید",
        cancelButtonText: "لغو",
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: requestUrl,
                type: "Get",
                beforeSend: function () {
                    open_waiting();
                },
                success: function (response) {
                    close_waiting();
                    let trElement = $(element).closest('tr');
                    let tdElement = $(element).closest("td");

                    trElement.addClass("removed");
                    tdElement.find('.removeAfterDelete')
                        .addClass("d-none");

                    $(element).html('<i class="fa-regular fa-trash-restore-alt" style="width: 24px; height: 24px;"></i>');
                    $(element).attr("data-bs-original-title", "بازگردانی")
                    $(element).attr("onclick", `ConfirmRecover(this, '${requestUrl}')`)

                    $(element)
                        .removeClass("text-danger")
                        .addClass("text-info");

                    if (formId) {
                        ajaxSubstitutionFormId(formId);
                    }
                    showToaster(response, "success");
                },
                error: function (xhr) {
                    close_waiting();
                    showToaster(response.message, "error");
                }
            });
        }
    });
}

function ConfirmRecover(element, requestUrl, formId = null) {
    Swal.fire({
        title: "بازگردانی",
        text: "آیا از بازگردانی مطمئن هستید ؟",
        showDenyButton: true,
        icon: 'warning',
        confirmButtonText: "تایید",
        denyButtonText: "لغو"
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: requestUrl,
                type: "get",
                beforeSend: function () {
                    open_waiting();
                },
                success: function (response) {
                    close_waiting();
                    
                    let trElement = $(element).closest('tr');
                    let tdElement = $(element).closest("td");

                    trElement.removeClass("removed");
                    tdElement.find('.removeAfterDelete')
                        .removeClass("d-none");

                    $(element).html('<i class="fa-regular fa-trash-can"></i>');

                    $(element).attr("data-bs-original-title", "حذف")
                    $(element).attr("onclick", `ConfirmDelete(this, '${requestUrl}')`)

                    $(element)
                        .removeClass("text-info")
                        .addClass("text-danger");

                    if (formId) {
                        ajaxSubstitutionFormId(formId);
                    }
                    showToaster(response, "success");
                        
                    close_waiting();
                },
                error: function (err) {
                    close_waiting();
                    showToaster(err.responseText, "error");
                }
            });
        }
    });
}

function ShowBlogInSoftwareFeaturesSectionInMainPage(element, requestUrl, formId = null) {

    Swal.fire({
        title: "نمایش در صفحه اصلی",
        text: "آیا از نمایش این مطلب در بخش امکانات سامانه صفحه اصلی مطمئن هستید؟",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "تایید",
        cancelButtonText: "لغو"
    }).then((result) => {

        if (!result.isConfirmed)
            return;

        $.ajax({
            url: requestUrl,
            type: "GET",

            beforeSend: function () {
                open_waiting();
            },

            success: function (response) {

                close_waiting();

                $(element).html('<i class="fa-solid fa-star" style="width:22px;height:22px;"></i>');

                $(element)
                    .removeClass("text-success")
                    .addClass("text-danger");

                $(element)
                    .attr("title", "حذف از بخش امکانات سامانه صفحه اصلی")
                    .attr("data-bs-original-title", "حذف از بخش امکانات سامانه صفحه اصلی");

                $(element).attr(
                    "onclick",
                    `RemoveBlogInSoftwareFeaturesSectionInMainPage(this,'${requestUrl}')`
                );

                if (formId)
                    ajaxSubstitutionFormId(formId);

                showToaster(response, "success");
            },

            error: function (err) {

                close_waiting();
                showToaster(err.responseText, "error");
            }
        });

    });

}

function RemoveBlogInSoftwareFeaturesSectionInMainPage(element, requestUrl, formId = null) {

    Swal.fire({
        title: "حذف از صفحه اصلی",
        text: "آیا از حذف این مطلب از بخش امکانات سامانه صفحه اصلی مطمئن هستید؟",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "تایید",
        cancelButtonText: "لغو"
    }).then((result) => {

        if (!result.isConfirmed)
            return;

        $.ajax({
            url: requestUrl,
            type: "GET",

            beforeSend: function () {
                open_waiting();
            },

            success: function (response) {

                close_waiting();

                $(element).html('<i class="fa-regular fa-star" style="width:22px;height:22px;"></i>');

                $(element)
                    .removeClass("text-danger")
                    .addClass("text-success");

                $(element)
                    .attr("title", "نمایش در بخش امکانات سامانه صفحه اصلی")
                    .attr("data-bs-original-title", "نمایش در بخش امکانات سامانه صفحه اصلی");

                $(element).attr(
                    "onclick",
                    `ShowBlogInSoftwareFeaturesSectionInMainPage(this,'${requestUrl}')`
                );

                if (formId)
                    ajaxSubstitutionFormId(formId);

                showToaster(response, "success");
            },

            error: function (err) {

                close_waiting();
                showToaster(err.responseText, "error");
            }
        });

    });

}

function ShowBlogInHelpDeskSectionInMainPage(element, requestUrl, formId = null) {

    Swal.fire({
        title: "نمایش در صفحه اصلی",
        text: "آیا از نمایش این مطلب در بخش راهنمای نرم افزار صفحه اصلی مطمئن هستید؟",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "تایید",
        cancelButtonText: "لغو"
    }).then((result) => {

        if (!result.isConfirmed)
            return;

        $.ajax({
            url: requestUrl,
            type: "GET",

            beforeSend: function () {
                open_waiting();
            },

            success: function (response) {

                close_waiting();

                $(element).html('<i class="fa-solid fa-check" style="width:22px;height:22px;"></i>');

                $(element)
                    .removeClass("text-success")
                    .addClass("text-danger");

                $(element)
                    .attr("title", "حذف از بخش راهنمای نرم افزار صفحه اصلی")
                    .attr("data-bs-original-title", "حذف از بخش راهنمای نرم افزار صفحه اصلی");

                $(element).attr(
                    "onclick",
                    `RemoveBlogInHelpDeskSectionInMainPage(this,'${requestUrl}')`
                );

                if (formId)
                    ajaxSubstitutionFormId(formId);

                showToaster(response, "success");
            },

            error: function (err) {

                close_waiting();
                showToaster(err.responseText, "error");
            }
        });

    });

}

function RemoveBlogInHelpDeskSectionInMainPage(element, requestUrl, formId = null) {

    Swal.fire({
        title: "حذف از صفحه اصلی",
        text: "آیا از حذف این مطلب از بخش راهنمای نرم افزار صفحه اصلی مطمئن هستید؟",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "تایید",
        cancelButtonText: "لغو"
    }).then((result) => {

        if (!result.isConfirmed)
            return;

        $.ajax({
            url: requestUrl,
            type: "GET",

            beforeSend: function () {
                open_waiting();
            },

            success: function (response) {

                close_waiting();

                $(element).html('<i class="fa-solid fa-x" style="width:22px;height:22px;"></i>');

                $(element)
                    .removeClass("text-danger")
                    .addClass("text-success");

                $(element)
                    .attr("title", "نمایش در بخش راهنمای نرم افزار صفحه اصلی")
                    .attr("data-bs-original-title", "نمایش در بخش راهنمای نرم افزار صفحه اصلی");

                $(element).attr(
                    "onclick",
                    `ShowBlogInHelpDeskSectionInMainPage(this,'${requestUrl}')`
                );

                if (formId)
                    ajaxSubstitutionFormId(formId);

                showToaster(response, "success");
            },

            error: function (err) {

                close_waiting();
                showToaster(err.responseText, "error");
            }
        });

    });

}

function ShowCustomersReviewInMainPage(element, requestUrl, formId = null) {

    Swal.fire({
        title: "نمایش در صفحه اصلی",
        text: "آیا از نمایش این مطلب در صفحه اصلی مطمئن هستید؟",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "تایید",
        cancelButtonText: "لغو"
    }).then((result) => {

        if (!result.isConfirmed)
            return;

        $.ajax({
            url: requestUrl,
            type: "GET",

            beforeSend: function () {
                open_waiting();
            },

            success: function (response) {

                close_waiting();

                $(element).html('<i class="fa-solid fa-star" style="width:22px;height:22px;"></i>');

                $(element)
                    .removeClass("text-success")
                    .addClass("text-danger");

                $(element)
                    .attr("title", "حذف از صفحه اصلی")
                    .attr("data-bs-original-title", "حذف از صفحه اصلی");

                $(element).attr(
                    "onclick",
                    `RemoveCustomersReviewInMainPage(this,'${requestUrl}')`
                );

                if (formId)
                    ajaxSubstitutionFormId(formId);

                showToaster(response, "success");
            },

            error: function (err) {

                close_waiting();
                showToaster(err.responseText, "error");
            }
        });

    });

}

function RemoveCustomersReviewInMainPage(element, requestUrl, formId = null) {

    Swal.fire({
        title: "حذف از صفحه اصلی",
        text: "آیا از حذف این مطلب از صفحه اصلی مطمئن هستید؟",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "تایید",
        cancelButtonText: "لغو"
    }).then((result) => {

        if (!result.isConfirmed)
            return;

        $.ajax({
            url: requestUrl,
            type: "GET",

            beforeSend: function () {
                open_waiting();
            },

            success: function (response) {

                close_waiting();

                $(element).html('<i class="fa-regular fa-star" style="width:22px;height:22px;"></i>');

                $(element)
                    .removeClass("text-danger")
                    .addClass("text-success");

                $(element)
                    .attr("title", "نمایش در صفحه اصلی")
                    .attr("data-bs-original-title", "نمایش در صفحه اصلی");

                $(element).attr(
                    "onclick",
                    `ShowCustomersReviewInMainPage(this,'${requestUrl}')`
                );

                if (formId)
                    ajaxSubstitutionFormId(formId);

                showToaster(response, "success");
            },

            error: function (err) {

                close_waiting();
                showToaster(err.responseText, "error");
            }
        });

    });

}
function SetDefaultGateway(requestUrl) {
    Swal.fire({
        title: "درگاه پیش فرض",
        text: "این درگاه پیش فرض شود؟",
        icon: "question",
        showCancelButton: true,
        confirmButtonText: "تایید",
        cancelButtonText: "لغو",
    }).then((result) => {
        if (!result.isConfirmed) return;

        $.ajax({
            url: requestUrl,
            type: "Post",
            data: {__RequestVerificationToken: $('input[name="__RequestVerificationToken"]').first().val()},
            beforeSend: function () {
                open_waiting();
            },
            success: function (response) {
                close_waiting();
                // reload the list: the old default loses its star too
                ajaxSubstitutionFormId("filter-search");
                showToaster(response, "success");
            },
            error: function (xhr) {
                close_waiting();
                showToaster(xhr.responseText, "error");
            }
        });
    });
}

function ConfirmHardDelete(element, requestUrl, formId = null) {    
    Swal.fire({
        title: "حذف",
        text: "آیا از حذف مطمئن هستید ؟",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "تایید",
        cancelButtonText: "لغو",
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: requestUrl,
                type: "Get",
                beforeSend: function () {
                    open_waiting();
                },
                success: function (response) {
                    close_waiting();
                    let trElement = $(element).closest('tr');
                    let tdElement = $(element).closest("td");

                    trElement.addClass("removed");
                    tdElement.find('.removeAfterDelete')
                        .addClass("d-none");
                    
                    $(element).remove();
                    if (formId) {
                        ajaxSubstitutionFormId(formId);
                    }
                    showToaster(response, "success");
                },
                error: function (xhr) {
                    close_waiting();
                    showToaster(response.message, "error");
                }
            });
        }
    });
}