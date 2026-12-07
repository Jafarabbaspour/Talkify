class PlanItemOption {
    static planItemOptionIds = [];
    constructor(id) {
        this.id = id;
    }

    // unused
    static GetById(id) {
        return PlanItemOption.planItemOptionIds.find(s => s.id === id);
    }

    static AddToList(id) {
        PlanItemOption.planItemOptionIds.push(new PlanItemOption(id));
    }

    static GetAllIdsSplitByComma() {
        return PlanItemOption.planItemOptionIds.map(s => s.id).join(",");
    }

    static SaveChanges() {
        $("#PlanItemOptionIds").val(this.GetAllIdsSplitByComma());
    }

    static SaveChangesAndHideModal() {
        this.SaveChanges();
        $("#modal-center-lg").modal("hide");
    }

    static FillFromModel() {
        try {
            this.planItemOptionIds = [];
            const planItemOptionIdsSeperatedByComma = $("#PlanItemOptionIds").val();
            const planItemOptionIds = planItemOptionIdsSeperatedByComma.trim().split(",").map(planItemOptionId => Number(planItemOptionId));
            for (let id of planItemOptionIds) {
                if (id > 0) {
                    PlanItemOption.AddToList(id);
                }
            }
        } catch (ex) {
            console.error(ex, "failed to add planItemOption id")
        }
    }

    static Add(event, id) {
        this.AddToList(id);
        let targetElement = $(event.target).is("a") ? $(event.target) : $(event.target.parentNode);

        targetElement
            .removeClass("text-success")
            .addClass("text-danger")
            .attr("onclick", `PlanItemOption.Remove(event , ${id})`)
            .html('<i class="fa-solid fa-square-minus" style="font-size:24px;"></i>');
    }

    static Remove(event, id) {
        const index = PlanItemOption.planItemOptionIds.findIndex(s => s.id === id);
        if (index !== -1) {
            PlanItemOption.planItemOptionIds.splice(index, 1);
            let targetElement = $(event.target).is("a") ? $(event.target) : $(event.target.parentNode);

            targetElement
                .removeClass("text-danger")
                .addClass("text-success")
                .attr("onclick", `PlanItemOption.Add(event , ${id})`)
                .html('<i class="fa-regular fa-square-plus" style="font-size:24px"></i>');

        } else {
            console.error("err: index out of range ... ");
        }
    }

    static UpdateTable() {
        $("#planItemOption-body tr td").each(function () {
            for (let planItemOption of PlanItemOption.planItemOptionIds) {
                if ($(this).attr("id") === `planItemOption-${planItemOption.id}`) {
                    $(this).find(".add-btn")
                        .removeClass("text-success")
                        .addClass("text-danger")
                        .attr("onclick", `PlanItemOption.Remove(event , ${planItemOption.id})`)
                        .html('<i class="fa-solid fa-square-minus" style="font-size:24px;"></i>');
                }
            }
        });
    }

}


$(() => {
    PlanItemOption.FillFromModel();
})