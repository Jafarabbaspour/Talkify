class Plan {
    static planIds = [];
    constructor(id) {
        this.id = id;
    }

    // unused
    static GetById(id) {
        return Plan.planIds.find(s => s.id === id);
    }

    static AddToList(id) {
        Plan.planIds.push(new Plan(id));
    }

    static GetAllIdsSplitByComma() {
        return Plan.planIds.map(s => s.id).join(",");
    }

    static SaveChanges() {
        $("#PlanIds").val(this.GetAllIdsSplitByComma());
    }

    static SaveChangesAndHideModal() {
        this.SaveChanges();
        // the plan-type icon of this discount works only while it has plans
        const hasPlans = Plan.planIds.length > 0;
        $(`[data-plan-items-for="${$("#DiscountId").val()}"]`)
            .toggleClass("disabled-link", !hasPlans)
            .attr("aria-disabled", hasPlans ? "false" : "true");
        $("#modal-center-lg").modal("hide");
    }

    static FillFromModel() {
        try {
            this.planIds = [];
            const planIdsSeperatedByComma = $("#PlanIds").val();
            const planIds = planIdsSeperatedByComma.trim().split(",").map(planId => Number(planId));
            for (let id of planIds) {
                if (id > 0) {
                    Plan.AddToList(id);
                }
            }
        } catch (ex) {
            console.error(ex, "failed to add plan id")
        }
    }

    static Add(event, id) {
        this.AddToList(id);
        let targetElement = $(event.target).is("a") ? $(event.target) : $(event.target.parentNode);

        targetElement
            .removeClass("text-success")
            .addClass("text-danger")
            .attr("onclick", `Plan.Remove(event , ${id})`)
            .html('<i class="fa-solid fa-square-minus" style="font-size:24px;"></i>');
    }

    static Remove(event, id) {
        const index = Plan.planIds.findIndex(s => s.id === id);
        if (index !== -1) {
            Plan.planIds.splice(index, 1);
            let targetElement = $(event.target).is("a") ? $(event.target) : $(event.target.parentNode);

            targetElement
                .removeClass("text-danger")
                .addClass("text-success")
                .attr("onclick", `Plan.Add(event , ${id})`)
                .html('<i class="fa-regular fa-square-plus" style="font-size:24px"></i>');

        } else {
            console.error("err: index out of range ... ");
        }
    }

    static UpdateTable() {
        $("#plan-body tr td").each(function () {
            for (let plan of Plan.planIds) {
                if ($(this).attr("id") === `plan-${plan.id}`) {
                    $(this).find(".add-btn")
                        .removeClass("text-success")
                        .addClass("text-danger")
                        .attr("onclick", `Plan.Remove(event , ${plan.id})`)
                        .html('<i class="fa-solid fa-square-minus" style="font-size:24px;"></i>');
                }
            }
        });
    }

}


$(() => {
    Plan.FillFromModel();
})