<!-- paging  -->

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
<!-- end paging  -->

function SubmitFormByBlogCategory(id) {
    $("#CategoryId").val(id);
    document.getElementById("filter-search").submit();
}
