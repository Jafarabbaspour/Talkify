// Every form on the site and user panel shows its own Persian errors instead of the browser's bubbles,
// and does not submit while one is left. Needs jQuery, jquery.validate, additional-methods and unobtrusive.
// Opt a form out with the no-validation attribute (same as the admin side).
(function ($) {
  const fa = (text) => text.replace(/\d/g, d => '۰۱۲۳۴۵۶۷۸۹'[d]);
  const format = (text) => (params) => fa($.validator.format(text, params));

  $.extend($.validator.messages, {
    required: 'این فیلد الزامی است.',
    email: 'ایمیل درست نیست.',
    url: 'نشانی درست نیست.',
    number: 'یک عدد وارد کنید.',
    digits: 'فقط رقم وارد کنید.',
    date: 'تاریخ درست نیست.',
    dateISO: 'تاریخ درست نیست.',
    equalTo: 'دو مقدار یکسان نیست.',
    pattern: 'قالب این مقدار درست نیست.',
    extension: 'این نوع پرونده پذیرفته نیست.',
    accept: 'این نوع پرونده پذیرفته نیست.',
    minlength: format('دست‌کم {0} نویسه بنویسید.'),
    maxlength: format('حداکثر {0} نویسه بنویسید.'),
    rangelength: format('بین {0} تا {1} نویسه بنویسید.'),
    min: format('مقدار باید دست‌کم {0} باشد.'),
    max: format('مقدار باید حداکثر {0} باشد.'),
    range: format('مقدار باید بین {0} و {1} باشد.'),
    step: format('مقدار باید مضربی از {0} باشد.')
  });

  // where the message goes: the view's own slot if it has one, else right after the control
  function place(error, element) {
    const form = element.closest('form');
    const slot = form.find(`[data-valmsg-for="${element.attr('name')}"]`);
    if (slot.length) return void slot.empty().append(error);

    const described = document.getElementById(`${element.attr('id')}-err`);
    if (described) return void $(described).removeAttr('hidden').empty().append(error);

    const group = element.is(':radio, :checkbox')
        ? element.closest('.choices, .form-check, .gateways, label')
        : element.closest('.input-group');
    error.insertAfter(group.length ? group : element);
  }

  $(function () {
    // unobtrusive has already parsed the data-val forms (it registered its ready handler first)
    $('form:not([no-validation])').has('input:not([type=hidden]), select, textarea').each(function () {
      const validator = $(this).validate();
      Object.assign(validator.settings, {
        errorElement: 'span',
        errorClass: 'is-invalid',
        errorPlacement: place,
        success: null
      });
    });
  });
})(window.jQuery);
