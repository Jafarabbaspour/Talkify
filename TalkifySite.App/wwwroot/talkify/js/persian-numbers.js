// Persian digits everywhere (site and user panel).
//  - text on the page: every number in the page text is shown with Persian digits (script does it, no class needed;
//    opt out with data-no-persian on an element)
//  - input.persian-number: the digits you type turn Persian while you type
//  - input.persian-number-formatted: amounts, also grouped by 3 while you type (۳,۰۰۰,۰۰۰)
//  - on submit the digits of those inputs are sent as plain ASCII (09121234567, 3000000), then shown Persian again
(function () {
  // the footer can include this file twice
  if (window.persianNumbers) return;

  const toEnglish = (value) => String(value)
      .replace(/[۰-۹]/g, d => String(d.charCodeAt(0) - 1776))
      .replace(/[٠-٩]/g, d => String(d.charCodeAt(0) - 1632));

  const toPersian = (value) => String(value)
      .replace(/[0-9]/g, d => String.fromCharCode(d.charCodeAt(0) + 1728));

  // plain digits without thousands separators: what the server and scripts want
  const ascii = (value) => toEnglish(value).replace(/[,٬]/g, '').replace(/٫/g, '.');

  // قالب‌بندی عدد با جداکننده هزارگان
  function formatNumber(value) {
    const englishValue = toEnglish(value);

    const parts = englishValue.split(/[.٫]/);
    const integerPart = parts[0].replace(/,/g, '').replace(/\D/g, '');
    const decimalPart = parts.length > 1
        ? parts.slice(1).join('').replace(/\D/g, '')
        : '';

    let formatted = integerPart.replace(/\B(?=(\d{3})+(?!\d))/g, ',');

    if (decimalPart) {
      formatted += '.' + decimalPart;
    }

    return toPersian(formatted);
  }

  // قالب‌بندی ورودی هنگام تایپ
  function formatFormattedInput(input) {
    const start = input.selectionStart ?? input.value.length;
    const end = input.selectionEnd ?? start;
    const original = input.value;

    // inputmode="decimal" boxes (amounts in billion toman: 1.5) keep one decimal point
    const decimal = input.inputMode === 'decimal';
    const significant = decimal ? /[0-9.]/g : /[0-9]/g;
    const english = toEnglish(original).replace(/٫/g, '.');

    const digitsBeforeStart = (english.slice(0, start).match(significant) || []).length;
    const digitsBeforeEnd = (english.slice(0, end).match(significant) || []).length;

    const dot = decimal ? english.indexOf('.') : -1;
    const integerDigits = (dot === -1 ? english : english.slice(0, dot)).replace(/\D/g, '');
    const decimalDigits = dot === -1 ? '' : english.slice(dot + 1).replace(/\D/g, '');

    const formatted = toPersian(
        integerDigits.replace(/\B(?=(\d{3})+(?!\d))/g, ',') + (dot === -1 ? '' : '.' + decimalDigits)
    );

    if (formatted === original) return;

    input.value = formatted;

    function getPosition(count) {
      if (count === 0) return 0;

      let seen = 0;

      for (let i = 0; i < formatted.length; i++) {
        if (/[۰-۹.]/.test(formatted[i]) && (decimal || formatted[i] !== '.')) {
          seen++;
        }

        if (seen === count) {
          return i + 1;
        }
      }

      return formatted.length;
    }

    if (input.type !== 'number') {
      input.setSelectionRange(
          getPosition(digitsBeforeStart),
          getPosition(digitsBeforeEnd)
      );
    }
  }

  // تبدیل ورودی معمولی به اعداد فارسی
  function formatPersianInput(input) {
    const start = input.selectionStart ?? input.value.length;
    const end = input.selectionEnd ?? start;
    const converted = toPersian(toEnglish(input.value));

    // nothing to convert (letters, Persian text): leave the value and the cursor alone
    if (converted === input.value) return;

    input.value = converted;

    // one character is replaced by one character, so the cursor keeps its place
    if (input.type !== 'number') {
      input.setSelectionRange(start, end);
    }
  }

  const FIELD = 'input.persian-number, input.persian-number-formatted, textarea.persian-number, textarea.persian-number-formatted';

  const isFormatted = (field) => field.classList.contains('persian-number-formatted');

  // value of a field after its class rule is applied (no cursor handling)
  const formatFieldValue = (field) => {
    field.value = isFormatted(field) ? formatNumber(field.value) : toPersian(toEnglish(field.value));
  };

  // places where digits must stay as they are: code, editors, scripts, opted out elements
  const SKIP_TEXT = 'script, style, noscript, template, textarea, code, pre, [contenteditable], .ck, [data-no-persian], .mono, a[href^="http"], option:not([value])';

  // numbers in the text of `root`: 12 → ۱۲, 3,000 → ۳,۰۰۰
  function convertText(root) {
    const walker = document.createTreeWalker(root, NodeFilter.SHOW_TEXT, {
      acceptNode: (node) => /[0-9٠-٩]/.test(node.nodeValue) && node.parentElement && !node.parentElement.closest(SKIP_TEXT)
          ? NodeFilter.FILTER_ACCEPT
          : NodeFilter.FILTER_REJECT
    });

    const nodes = [];
    while (walker.nextNode()) nodes.push(walker.currentNode);
    nodes.forEach(node => { node.nodeValue = toPersian(toEnglish(node.nodeValue)); });
  }

  // تبدیل مقادیر از قبل رندرشده در HTML (root: the whole page, or content that was just added)
  function formatExistingElements(root = document) {
    const inRoot = (selector) => [
      ...(root.matches?.(selector) ? [root] : []),
      ...root.querySelectorAll(selector)
    ];

    // عناصر دارای قالب‌بندی هزارگان
    inRoot('.persian-number-formatted').forEach(element => {
      if (element instanceof HTMLInputElement || element instanceof HTMLTextAreaElement) {
        element.value = formatNumber(element.value);
        return;
      }

      const walker = document.createTreeWalker(element, NodeFilter.SHOW_TEXT);
      const nodes = [];
      while (walker.nextNode()) nodes.push(walker.currentNode);

      nodes.forEach(node => {
        node.nodeValue = node.nodeValue.replace(
            /[0-9۰-۹][0-9۰-۹,]*(?:[.٫][0-9۰-۹]+)?/g,
            number => formatNumber(number)
        );
      });
    });

    // عناصر دارای تبدیل ساده به اعداد فارسی
    inRoot('.persian-number:not(.persian-number-formatted)').forEach(element => {
      if (element instanceof HTMLInputElement || element instanceof HTMLTextAreaElement) {
        element.value = toPersian(toEnglish(element.value));
      }
    });

    // every other number in the page text
    convertText(root === document ? document.body : root);
  }

  // مدیریت تایپ و Paste
  document.addEventListener('input', function (event) {
    const input = event.target;

    if (!(input instanceof HTMLInputElement || input instanceof HTMLTextAreaElement)) return;
    if (input.disabled || input.readOnly) return;

    if (isFormatted(input)) {
      formatFormattedInput(input);
    } else if (input.classList.contains('persian-number')) {
      formatPersianInput(input);
    }
  });

  // the form sends plain ASCII digits and no separators, whoever reads it (server, FormData, GET query),
  // then the fields are shown Persian again. window + capture: runs before every other submit script
  // (form-validation.js, ajax helpers), which then see the same values the server gets.
  const normalizeForm = (form) => {
    const fields = [...form.elements].filter(element => element.matches?.(FIELD));
    fields.forEach(field => { field.value = isFormatted(field) ? ascii(field.value) : toEnglish(field.value); });
    window.setTimeout(() => fields.forEach(formatFieldValue), 0);
  };

  window.addEventListener('submit', (event) => {
    if (event.target instanceof HTMLFormElement) normalizeForm(event.target);
  }, true);

  // نمایش اعداد محتوای داینامیک (پنجره‌های لود‌شده، لیست‌های ajax، چت، شمارنده‌ها)
  function start() {
    formatExistingElements();

    new MutationObserver((records) => {
      records.forEach((record) => record.addedNodes.forEach((node) => {
        if (node.nodeType === Node.ELEMENT_NODE) {
          formatExistingElements(node);
        } else if (node.nodeType === Node.TEXT_NODE && node.parentElement) {
          if (!node.parentElement.closest(SKIP_TEXT)) node.nodeValue = toPersian(toEnglish(node.nodeValue));
        }
      }));
    }).observe(document.body, { childList: true, subtree: true });
  }

  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', start);
  } else {
    start();
  }

  // the client-side rules read ascii digits: "۰۹۱۲..." must not be reported as a wrong number while typing
  const validator = window.jQuery?.validator;
  if (validator) {
    ['regex', 'number', 'digits', 'range', 'min', 'max', 'step'].forEach((name) => {
      const rule = validator.methods[name];
      if (!rule) return;
      validator.methods[name] = function (value, element, params) {
        return rule.call(this, element.matches(FIELD) ? ascii(value) : value, element, params);
      };
    });
  }

  // امکان اجرای مجدد پس از اضافه شدن محتوای داینامیک
  window.formatPersianNumbers = formatExistingElements;

  // for scripts that read a value or compare text: persianNumbers.ascii("۱۲٬۰۰۰") → "12000"
  window.persianNumbers = { toEnglish, toPersian, ascii, format: formatNumber, normalizeForm };
})();
