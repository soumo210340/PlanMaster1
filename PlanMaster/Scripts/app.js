(function () {
    "use strict";

    // EMI Calculator page: sync selected plan's tenure & ROI into display inputs
    var planSelect = document.getElementById("PlanId");
    if (planSelect) {
        var tenureField = document.getElementById("tenureDisplay");
        var rateField = document.getElementById("rateDisplay");

        function updatePlanDetails() {
            var selectedOption = planSelect.options[planSelect.selectedIndex];
            if (!selectedOption) {
                tenureField.value = "";
                rateField.value = "";
                return;
            }
            tenureField.value = selectedOption.getAttribute("data-tenure") || "";
            rateField.value = selectedOption.getAttribute("data-rate") || "";
        }

        planSelect.addEventListener("change", updatePlanDetails);
        updatePlanDetails();
    }

    // Create Plan page: live draft preview card
    var nameInput = document.getElementById("PlanName");
    var tenureInput = document.getElementById("TenureMonths");
    var rateInput = document.getElementById("AnnualRate");
    var previewCard = document.getElementById("planPreviewCard");

    if (previewCard && nameInput && tenureInput && rateInput) {
        var previewPlanName = document.getElementById("previewPlanName");
        var previewTenure = document.getElementById("previewTenure");
        var previewRate = document.getElementById("previewRate");
        var previewYears = document.getElementById("previewYears");
        var previewSampleEmi = document.getElementById("previewSampleEmi");

        function formatDuration(months) {
            if (!months || months <= 0) {
                return "--";
            }
            var yrs = Math.floor(months / 12);
            var rem = months % 12;
            if (yrs === 0) {
                return rem + (rem === 1 ? " mo" : " mos");
            }
            if (rem === 0) {
                return yrs + (yrs === 1 ? " yr" : " yrs");
            }
            return yrs + "y " + rem + "m";
        }

        function updateDraftPreview() {
            var rawName = nameInput.value ? nameInput.value.trim() : "";
            var months = parseInt(tenureInput.value, 10);
            var rate = parseFloat(rateInput.value);

            var displayMonths = (!isNaN(months) && months > 0) ? months : 12;
            var displayRate = (!isNaN(rate) && rate > 0) ? rate : 18;

            previewPlanName.textContent = rawName || "Personal Loan";
            previewTenure.textContent = (!isNaN(months) && months > 0)
                ? (months + (months === 1 ? " month" : " months"))
                : "12 months";
            previewRate.textContent = ((!isNaN(rate) && rate > 0) ? rate : 18).toFixed(2) + "%";
            previewYears.textContent = formatDuration(displayMonths);

            // Mirrors HomeController.Calculate formula on 100,000 sample principal
            var principal = 100000;
            var totalInterest = principal * (displayRate / 100) * (displayMonths / 12);
            var emi = (principal + totalInterest) / displayMonths;
            previewSampleEmi.textContent = emi.toLocaleString(undefined, {
                minimumFractionDigits: 2,
                maximumFractionDigits: 2
            });
        }

        nameInput.addEventListener("input", updateDraftPreview);
        tenureInput.addEventListener("input", updateDraftPreview);
        rateInput.addEventListener("input", updateDraftPreview);
        updateDraftPreview();
    }
}());
