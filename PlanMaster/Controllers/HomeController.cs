using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.Mvc;
using PlanMaster.Data;
using PlanMaster.Models;

namespace PlanMaster.Controllers
{
    public class HomeController : Controller
    {
        private readonly PlanRepository repository = new PlanRepository();

        [HttpGet]
        public ActionResult Index()
        {
            return View(new LoanPlan());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SavePlan(LoanPlan plan)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Enter a plan name, a tenure from 1 to 600 months, and an annual ROI from 0.01% to 100%.";
                return RedirectToAction("Index");
            }

            try
            {
                repository.SavePlan(plan);
            }
            catch (SqlException exception) when (exception.Number == 2601 || exception.Number == 2627)
            {
                var existingPlan = repository.GetAllPlans().FirstOrDefault(item =>
                    string.Equals(item.PlanName, plan.PlanName.Trim(), StringComparison.OrdinalIgnoreCase));

                if (existingPlan != null)
                {
                    TempData["Message"] = "That plan name is already saved. The existing plan has been selected for EMI calculation.";
                    return RedirectToAction("GenerateEmi", new { planId = existingPlan.PlanId });
                }

                TempData["Error"] = "A plan with this name already exists. Choose a different plan name.";
                return View("Index", plan);
            }
            catch (Exception)
            {
                TempData["Error"] = "Could not save the plan. Check the database connection and ensure the plan name is unique.";
                return View("Index", plan);
            }

            var savedPlan = repository.GetAllPlans().FirstOrDefault(item =>
                string.Equals(item.PlanName, plan.PlanName.Trim(), StringComparison.Ordinal));

            if (savedPlan == null)
            {
                TempData["Error"] = "The plan was saved, but it could not be loaded for EMI calculation.";
                return RedirectToAction("Index");
            }

            TempData["Message"] = "Plan saved successfully.";
            return RedirectToAction("GenerateEmi", new { planId = savedPlan.PlanId });
        }

        [HttpGet]
        public ActionResult GenerateEmi(int? planId)
        {
            var model = CreateEmiViewModel();
            model.PlanId = planId;

            if (planId.HasValue && !model.Plans.Any(plan => plan.PlanId == planId.Value))
            {
                ModelState.AddModelError("", "The selected plan could not be found. Choose a saved plan.");
                model.PlanId = null;
            }

            return View("Emi", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Calculate(EmiViewModel model, string action)
        {
            model.Plans = repository.GetAllPlans();
            model.Schedule = new List<EmiScheduleRow>();

            var plan = model.PlanId.HasValue
                ? model.Plans.FirstOrDefault(item => item.PlanId == model.PlanId.Value)
                : null;

            if (plan == null || !model.LoanAmount.HasValue || model.LoanAmount.Value <= 0 || model.LoanDate == default(DateTime))
            {
                ModelState.AddModelError("", "Select a plan and enter a valid loan amount and date.");
                return View("Emi", model);
            }

            var months = plan.TenureMonths;
            var principal = model.LoanAmount.Value;
            var totalInterest = principal * (plan.AnnualRate / 100m) * (months / 12m);
            model.EmiAmount = Math.Round(
                (principal + totalInterest) / months,
                2,
                MidpointRounding.AwayFromZero);

            if (action == "schedule")
            {
                for (var installment = 1; installment <= months; installment++)
                {
                    model.Schedule.Add(new EmiScheduleRow
                    {
                        InstallmentNumber = installment,
                        DueDate = model.LoanDate.AddMonths(installment),
                        Amount = model.EmiAmount.Value
                    });
                }
            }

            return View("Emi", model);
        }

        [HttpGet]
        public ActionResult GetAllPlans()
        {
            return View("PlansList", repository.GetAllPlans());
        }

        private EmiViewModel CreateEmiViewModel()
        {
            return new EmiViewModel
            {
                Plans = repository.GetAllPlans(),
                LoanDate = DateTime.Today,
                Schedule = new List<EmiScheduleRow>()
            };
        
        }
    }
}
