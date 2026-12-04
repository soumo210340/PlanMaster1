(function () {
    "use strict";

    var planSelect = document.getElementById("PlanId");
    if (!planSelect) {
        return;
    }

    var tenureField = document.getElementById("tenureDisplay");
    var rateField = document.getElementById("rateDisplay");

    function updatePlanDetails() {
        var selectedOption = planSelect.options[planSelect.selectedIndex];
        tenureField.value = selectedOption.getAttribute("data-tenure") || "";
        rateField.value = selectedOption.getAttribute("data-rate") || "";
    }

    planSelect.addEventListener("change", updatePlanDetails);
    updatePlanDetails();
    tenureField.addEventListener("input", function () {
        var selectedOption = planSelect.options[planSelect.selectedIndex];
        selectedOption.setAttribute("data-tenure", tenureField.value);
    });
}());
