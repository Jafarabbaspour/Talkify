function formatFloatingLabel() {
    $('.floating-labels .form-control').on('focus blur', function (e) {
        $(this).parents('.form-group').toggleClass('focused', (e.type === 'focus' || this.value.length > 0));
    }).trigger('blur');
}

function formatFloatingLabelByFilter(filter = null) {
    $(filter).on('focus blur', function (e) {
        $(this).parents('.form-group').toggleClass('focused', (e.type === 'focus' || this.value.length > 0));
    }).trigger('blur');
}

function selectItemFromModal(idValue, displayName, data) {
    $(`[data-select-display="${data}"]`).val(displayName);
    $(`[data-select-input="${data}"]`).val(idValue);
    $(`[data-select-input="${data}"]`).trigger("change");
    formatFloatingLabel()
}

function initialMaps() {
    $("[map]").each(function () {
        let lat = $(this).attr("lat");
        let lng = $(this).attr("lng");
        let element = $(this).get(0);

        // Initialize the map
        if (lat == null || lng == null || lat == 0 || lng == 0) {
            var map = L.map(element).setView([35.700, 51.35], 13);
        } else {
            var map = L.map(element).setView([lat, lng], 13);
        }

        L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
            maxZoom: 18,
        }).addTo(map);

        var marker = null;

        if (lat == null || lng == null) {
            marker = null;
        } else {
            marker = L.marker([lat, lng]).addTo(map);
        }

        map.on('click', function (e) {
            if (marker) {
                map.removeLayer(marker);
            }

            marker = L.marker(e.latlng).addTo(map);

            document.getElementById('latitude').value = e.latlng.lat;
            document.getElementById('longitude').value = e.latlng.lng;

        });

        // Resize the map to ensure it fits the container properly
        setTimeout(function () {
            map.invalidateSize();
        }, 10);
    })
}

$(() => {
    formatFloatingLabel();
    initialMaps();
    initialTagify();


    $('.price').on('input', function () {
        let value = $(this).val();
        value = value.replace(/[^0-9,]/g, '');
        value = value.replace(/,/g, '');
        value = value.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        $(this).val(value);
    });

    $('.negative-price').on('input', function () {
        let value = $(this).val();
        value = value.replace(/(?!^-)[^0-9,]/g, '');
        value = value.replace(/,/g, '');
        value = value.replace(/\B(?=(\d{3})+(?!\d))/g, ',');
        $(this).val(value);
    });
    
    //#region Change Order Status
    
    let orderStatus = $("#OrderStatus");
    let orderStatusValue = orderStatus.val();
    orderStatus.data("oldValue", orderStatusValue);
    $("#OrderStatus").on("change", function () {
        $(this).closest("form").submit();
    })
    //#endregion
    
    $(`input[type="number"]`).change(function () {
        formatFloatingLabel();
    })
})

function initialTagify(){
    $("[tagify]").each(function () {
        new Tagify($(this).get(0));
    })
}

function generateSlug(titleId, slugId) {
    let title = document.getElementById(titleId).value;
    let slugInput = document.getElementById(slugId);

    if (slugInput) {
        let slug = title.toLowerCase().trim().replace(/ /g, `-`);
        slugInput.value = slug;

        formatFloatingLabelByFilter(`#${slugId}`);
        $(`#${slugId}`).trigger("change");
    }
}

function onUpdateOrderStatusFailure() {
    $("#OrderStatus").val($("#OrderStatus").data("oldValue"));
    console.log($("#OrderStatus").val())
}

function onUpdateOrderStatusSuccess() {
    $("#OrderStatus").data("oldValue", $("#OrderStatus").val());
}


$(() => {
    lightbox.option({
        'wrapAround': true,
        'albumLabel': "تصویر %1 از %2",
        'resizeDuration': 200,
    })

})

function setCkeditorThemeForSite(theme) {
    const darkThemeCssLink = $("<link rel=\"stylesheet\" href=\"/Common/lib/ckeditor5/ckeditor5-site-dark.css\" id=\"ckeditor-dark\">");

    switch (theme) {
        case "dark":
            $("#ckeditor").after(darkThemeCssLink);
            break;
        case "light":
            $("#ckeditor-dark").remove();
            break;
    }
}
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


function FillPageId(id) {
    $("#Page").val(id);
    document.getElementById("filter-search").submit();
}
function FillPageIdByFromId(pageId, formId) {
    const form = $(`#${formId}`);
    form.find("[name='Page']").val(pageId);
    const elem = '<button class="d-none submit-hidden" type="submit"></button>';
    form.append(elem);
    form.find(".submit-hidden").click();
}


function toggleOnCheckBoxChanged(input, targetId) {
    if ($(input).is(':checked')) {
        $(targetId).show('slow');
    } else {
        $(targetId).hide('slow');
    }
}
function showOnSelectChange(select, targetId, targetIndex) {
    let value = $(select).val();
    if (value == targetIndex) {
        $(targetId).show('slow');
    } else {
        $(targetId).hide('slow');
    }
}

function countDown(element, onFinish = null, targetElementText = null) {
    let endDateAttr = element.attr("enddate");
    let endDate = new Date(endDateAttr).getTime();
    if (endDate) {
        var dateTimeNow = new Date().getTime();
        var remainingTime = endDate - dateTimeNow;

        if (remainingTime < 1) {
            if (onFinish)
                onFinish(element)

            return;
        }

        var minutes = Math.floor((remainingTime % (1000 * 60 * 60)) / (1000 * 60));
        var seconds = Math.floor((remainingTime % (1000 * 60)) / 1000);

        // Add leading zeros
        var displayMinutes = String(minutes).padStart(2, '0');
        var displaySeconds = String(seconds).padStart(2, '0');

        if (targetElementText)
            element.html(`${targetElementText}${displayMinutes}:${displaySeconds}`);
        else
            element.html(`${displayMinutes}:${displaySeconds}`);

        setTimeout(() => {
            countDown(element, onFinish, targetElementText)
        }, 1000)
    } else {
        console.error("You must set endDate attribute value !")
    }
}
function redirect(url, timeout = null) {
    if (timeout) {
        setTimeout(function () {
            window.location.href = url;
        }, Number(timeout));
    } else {
        window.location.href = url;
    }
}

function formatPriceInputs() {
    $("[price-input]").each(function() {
        const $input = $(this);
        $input.val(formatValue($input.val()));

        $input.on("input", function() {
            $input.val(formatValue($input.val()));
        });

        $input.on("change", function() {
            $input.val(formatValue($input.val()));
        });
    });
}
