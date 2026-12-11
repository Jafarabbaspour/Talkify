class PlanItem {
    static planItemIds = [];
    constructor(id) {
        this.id = id;
    }

    // unused
    static GetById(id) {
        return PlanItem.planItemIds.find(s => s.id === id);
    }

    static AddToList(id) {
        PlanItem.planItemIds.push(new PlanItem(id));
    }

    static GetAllIdsSplitByComma() {
        return PlanItem.planItemIds.map(s => s.id).join(",");
    }

    static SaveChanges() {
        $("#PlanItemIds").val(this.GetAllIdsSplitByComma());
    }

    static SaveChangesAndHideModal() {
        this.SaveChanges();
        $("#modal-center-lg").modal("hide");
    }

    static FillFromModel() {
        try {
            this.planItemIds = [];
            const planItemIdsSeperatedByComma = $("#PlanItemIds").val();
            const planItemIds = planItemIdsSeperatedByComma.trim().split(",").map(planItemId => Number(planItemId));
            for (let id of planItemIds) {
                if (id > 0) {
                    PlanItem.AddToList(id);
                }
            }
        } catch (ex) {
            console.error(ex, "failed to add planItem id")
        }
    }

    static Add(event, id) {
        this.AddToList(id);
        let targetElement = $(event.target).is("a") ? $(event.target) : $(event.target.parentNode);

        targetElement
            .removeClass("text-success")
            .addClass("text-danger")
            .attr("onclick", `PlanItem.Remove(event , ${id})`)
            .html('<i class="fa-solid fa-square-minus" style="font-size:24px;"></i>');
    }

    static Remove(event, id) {
        const index = PlanItem.planItemIds.findIndex(s => s.id === id);
        if (index !== -1) {
            PlanItem.planItemIds.splice(index, 1);
            let targetElement = $(event.target).is("a") ? $(event.target) : $(event.target.parentNode);

            targetElement
                .removeClass("text-danger")
                .addClass("text-success")
                .attr("onclick", `PlanItem.Add(event , ${id})`)
                .html('<i class="fa-regular fa-square-plus" style="font-size:24px"></i>');

        } else {
            console.error("err: index out of range ... ");
        }
    }

    static UpdateTable() {
        $("#planItem-body tr td").each(function () {
            for (let planItem of PlanItem.planItemIds) {
                if ($(this).attr("id") === `planItem-${planItem.id}`) {
                    $(this).find(".add-btn")
                        .removeClass("text-success")
                        .addClass("text-danger")
                        .attr("onclick", `PlanItem.Remove(event , ${planItem.id})`)
                        .html('<i class="fa-solid fa-square-minus" style="font-size:24px;"></i>');
                }
            }
        });
    }

}


$(() => {
    PlanItem.FillFromModel();
})