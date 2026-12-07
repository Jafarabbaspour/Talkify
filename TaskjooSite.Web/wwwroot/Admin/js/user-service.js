class User {
    static userIds = [];
    constructor(id) {
        this.id = id;
    }

    // unused
    static GetById(id) {
        return User.userIds.find(s => s.id === id);
    }

    static AddToList(id) {
        User.userIds.push(new User(id));
    }

    static GetAllIdsSplitByComma() {
        return User.userIds.map(s => s.id).join(",");
    }

    static SaveChanges() {
        $("#UserIds").val(this.GetAllIdsSplitByComma());
    }

    static SaveChangesAndHideModal() {
        this.SaveChanges();
        $("#modal-center-lg").modal("hide");
    }

    static FillFromModel() {
        try {
            this.userIds = [];
            const userIdsSeperatedByComma = $("#UserIds").val();
            const userIds = userIdsSeperatedByComma.trim().split(",").map(userId => Number(userId));
            for (let id of userIds) {
                if (id > 0) {
                    User.AddToList(id);
                }
            }
        } catch (ex) {
            console.error(ex, "failed to add user id")
        }
    }

    static Add(event, id) {
        this.AddToList(id);
        let targetElement = $(event.target).is("a") ? $(event.target) : $(event.target.parentNode);

        targetElement
            .removeClass("text-success")
            .addClass("text-danger")
            .attr("onclick", `User.Remove(event , ${id})`)
            .html('<i class="fa-solid fa-square-minus" style="font-size:24px;"></i>');
    }

    static Remove(event, id) {
        const index = User.userIds.findIndex(s => s.id === id);
        if (index !== -1) {
            User.userIds.splice(index, 1);
            let targetElement = $(event.target).is("a") ? $(event.target) : $(event.target.parentNode);

            targetElement
                .removeClass("text-danger")
                .addClass("text-success")
                .attr("onclick", `User.Add(event , ${id})`)
                .html('<i class="fa-regular fa-square-plus" style="font-size:24px"></i>');

        } else {
            console.error("err: index out of range ... ");
        }
    }

    static UpdateTable() {
        $("#user-body tr td").each(function () {
            for (let user of User.userIds) {
                if ($(this).attr("id") === `user-${user.id}`) {
                    $(this).find(".add-btn")
                        .removeClass("text-success")
                        .addClass("text-danger")
                        .attr("onclick", `User.Remove(event , ${user.id})`)
                        .html('<i class="fa-solid fa-square-minus" style="font-size:24px;"></i>');
                }
            }
        });
    }

}


$(() => {
    User.FillFromModel();
})