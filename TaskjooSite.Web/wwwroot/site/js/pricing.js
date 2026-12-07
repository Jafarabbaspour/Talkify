document.addEventListener("DOMContentLoaded", function () {
    const databaseTiers = [];

    const uniqueUserCounts = [...new Set(rawServerModel.flatMap(p => {
        const items = p.planItems || p.PlanItems || [];
        return items.map(i => {
            const count = i.countOfUsers !== undefined ? i.countOfUsers : i.CountOfUsers;
            return parseInt(count || 0);
        });
    }))].sort((a, b) => a - b);

    const durationMapping = {
        "OneMonth": "0", "0": "0",
        "ThreeMonth": "1", "1": "1",
        "SixMonth": "2", "2": "2",
        "OneYear": "3", "3": "3",
        "NoLimited": "4", "4": "4"
    };

    uniqueUserCounts.forEach(userCount => {
        const tierData = {
            userCount: userCount,
            prices: {},
            options: {},
            allocatedSpace: {},
            planTitles: {}
        };

        rawServerModel.forEach(plan => {
            const planId = String(plan.id !== undefined ? plan.id : plan.Id);
            tierData.planTitles[planId] = plan.title !== undefined ? plan.title : plan.Title;

            const items = plan.planItems || plan.PlanItems || [];

            const matchingItems = items.filter(i => {
                const count = i.countOfUsers !== undefined ? i.countOfUsers : i.CountOfUsers;
                return parseInt(count) === parseInt(userCount);
            });

            matchingItems.forEach(matchingItem => {
                if (!tierData.prices[planId]) tierData.prices[planId] = {};

                const rawLength = matchingItem.planLength !== undefined ? matchingItem.planLength : matchingItem.PlanLength;
                const lengthKey = durationMapping[String(rawLength)] || String(rawLength);

                const price = matchingItem.price !== undefined ? matchingItem.price : matchingItem.Price;
                const space = matchingItem.allocatedSpace !== undefined ? matchingItem.allocatedSpace : matchingItem.AllocatedSpace;
                const options = matchingItem.planItemOptions || matchingItem.PlanItemOptions || [];

                tierData.prices[planId][lengthKey] = price;
                tierData.options[planId] = options.map(o => o.name !== undefined ? o.name : o.Name);
                tierData.allocatedSpace[planId] = space;
            });
        });

        databaseTiers.push(tierData);
    });

    const tierSlider = document.getElementById("tierSlider");
    const currentUserTier = document.getElementById("currentUserTier");
    const compareSection = document.getElementById("compareSection");
    const compareTableHead = document.getElementById("compareTableHead");
    const compareTableBody = document.getElementById("compareTableBody");

    if (tierSlider && uniqueUserCounts.length > 0) {
        tierSlider.max = uniqueUserCounts.length - 1;
    }

    let selectedPlansForCompare = [];

    function updatePricingCard() {
        const currentTierIndex = parseInt(tierSlider.value || 0);
        const activeData = databaseTiers[currentTierIndex];
        if (!activeData) return;

        const selectedDurationActive = document.querySelector('input[name="duration"]:checked');
        const selectedDurationValue = selectedDurationActive ? selectedDurationActive.value : "OneMonth";
        const currentDurationKey = durationMapping[selectedDurationValue] || String(selectedDurationValue);

        currentUserTier.textContent = activeData.userCount.toLocaleString('fa-IR');

        rawServerModel.forEach(plan => {
            const planId = String(plan.id !== undefined ? plan.id : plan.Id);
            const isFree = plan.isFree !== undefined ? plan.isFree : plan.IsFree;

            const priceDisplay = document.getElementById(`price-display-${planId}`);
            const featuresList = document.getElementById(`features-list-${planId}`);
            const cardElement = document.querySelector(`.plan-card-container[data-plan-id="${planId}"]`);

            if (isFree) {
                if (cardElement) cardElement.classList.remove('d-none');
                if (featuresList) {
                    featuresList.innerHTML = '';
                    const items = plan.planItems || plan.PlanItems || [];
                    if (items.length > 0) {
                        const firstItem = items[0];
                        const options = firstItem.planItemOptions || firstItem.PlanItemOptions || [];
                        const space = firstItem.allocatedSpace !== undefined ? firstItem.allocatedSpace : firstItem.AllocatedSpace;

                        if (space) {
                            featuresList.innerHTML += `<li><span class="text-success ml-2">✔</span> فضای ذخیره‌سازی: ${space}</li>`;
                        }
                        options.forEach(o => {
                            featuresList.innerHTML += `<li><span class="text-success ml-2">✔</span> ${o.name || o.Name}</li>`;
                        });
                    }
                }
                return;
            }

            const planPrices = activeData.prices[planId];
            let finalPrice = null;

            if (planPrices) {
                if (planPrices[currentDurationKey] !== undefined) {
                    finalPrice = planPrices[currentDurationKey];
                } else if (planPrices[selectedDurationValue] !== undefined) {
                    finalPrice = planPrices[selectedDurationValue];
                }
            }

            if (finalPrice !== null) {
                if (cardElement) cardElement.classList.remove('d-none'); // نمایش کارت
                if (priceDisplay) priceDisplay.textContent = finalPrice.toLocaleString('fa-IR');

                if (featuresList) {
                    featuresList.innerHTML = '';
                    if (activeData.allocatedSpace[planId]) {
                        featuresList.innerHTML += `<li><span class="text-success ml-2">✔</span> فضای ذخیره‌سازی: ${activeData.allocatedSpace[planId]}</li>`;
                    }
                    const currentOptions = activeData.options[planId] || [];
                    currentOptions.forEach(feature => {
                        featuresList.innerHTML += `<li><span class="text-success ml-2">✔</span> ${feature}</li>`;
                    });
                }
            } else {
                if (cardElement) cardElement.classList.add('d-none');
            }
        });

        syncCompareTableData();
    }
    document.querySelectorAll(".compare-checkbox").forEach(checkbox => {
        checkbox.addEventListener("change", function () {
            const planId = String(this.dataset.planId);
            if (this.checked) {
                if (!selectedPlansForCompare.includes(planId)) selectedPlansForCompare.push(planId);
            } else {
                selectedPlansForCompare = selectedPlansForCompare.filter(id => id !== planId);
            }
            renderCompareTable();
        });
    });

    function syncCompareTableData() {
        if (selectedPlansForCompare.length > 0) renderCompareTable();
    }

    function renderCompareTable() {
        if (selectedPlansForCompare.length === 0) {
            compareSection.classList.add("d-none");
            return;
        }
        compareSection.classList.remove("d-none");

        const currentTierIndex = parseInt(tierSlider.value || 0);
        const activeData = databaseTiers[currentTierIndex];
        const selectedDurationActive = document.querySelector('input[name="duration"]:checked');
        const selectedDurationValue = selectedDurationActive ? selectedDurationActive.value : "OneMonth";
        const currentDurationKey = durationMapping[selectedDurationValue] || String(selectedDurationValue);

        compareTableHead.innerHTML = `<th style="width: 25%; text-align: right; background: #f8f9fa;">ویژگی‌های اصلی</th>`;

        selectedPlansForCompare.forEach(planId => {
            const plan = rawServerModel.find(p => String(p.id !== undefined ? p.id : p.Id) === planId);
            const isFree = plan ? (plan.isFree !== undefined ? plan.isFree : plan.IsFree) : false;
            let priceText = "رایگان";

            if (plan && !isFree) {
                let price = activeData.prices[planId]?.[currentDurationKey] ?? activeData.prices[planId]?.[selectedDurationValue];
                if (price === undefined && activeData.prices[planId]) {
                    const keys = Object.keys(activeData.prices[planId]);
                    if (keys.length > 0) price = activeData.prices[planId][keys[0]];
                }
                priceText = price !== undefined ? `${price.toLocaleString('fa-IR')} تومان` : "---";
            }

            const th = document.createElement("th");
            th.innerHTML = `
                <div class="font-weight-bold text-primary">${activeData.planTitles[planId] || ''}</div>
                <div class="small text-danger font-weight-bold mt-1">${priceText}</div>
                <div class="text-muted" style="font-size: 11px;">کاربر: ${activeData.userCount}</div>
            `;
            compareTableHead.appendChild(th);
        });

        compareTableBody.innerHTML = "";

        const trSpace = document.createElement("tr");
        trSpace.innerHTML = `<td style="text-align: right;" class="font-weight-500 bg-light-values">فضای ذخیره‌سازی</td>`;
        selectedPlansForCompare.forEach(planId => {
            const td = document.createElement("td");
            td.textContent = activeData.allocatedSpace[planId] || "---";
            td.className = "small font-weight-500";
            trSpace.appendChild(td);
        });
        compareTableBody.appendChild(trSpace);

        const allUniqueFeaturesInTier = [...new Set(selectedPlansForCompare.flatMap(planId => activeData.options[planId] || []))];

        allUniqueFeaturesInTier.forEach(featureName => {
            const tr = document.createElement("tr");
            const tdLabel = document.createElement("td");
            tdLabel.style.textAlign = "right";
            tdLabel.className = "font-weight-500 bg-light-values";
            tdLabel.textContent = featureName;
            tr.appendChild(tdLabel);

            selectedPlansForCompare.forEach(planId => {
                const tdValue = document.createElement("td");
                const hasFeature = activeData.options[planId]?.includes(featureName);
                tdValue.innerHTML = hasFeature ? `<span class="text-success font-weight-bold" style="font-size: 18px;">✔</span>` : `<span class="text-muted">--</span>`;
                tr.appendChild(tdValue);
            });
            compareTableBody.appendChild(tr);
        });
    }

    if (tierSlider) {
        tierSlider.addEventListener("input", function (e) {
            e.stopPropagation();
            updatePricingCard();
        });
    }

    document.querySelectorAll('input[name="duration"]').forEach(radio => {
        radio.addEventListener("change", function (e) {
            e.stopPropagation();
            updatePricingCard();
        });
    });

    updatePricingCard();
});