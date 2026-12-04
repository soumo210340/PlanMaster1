using System.ComponentModel.DataAnnotations;

namespace PlanMaster.Models
{
    public class LoanPlan
    
    {
        public int PlanId { get; set; }
        [Required, StringLength(80)]
        [Display(Name = "Plan name")]
        public string PlanName { get; set; }
        [Range(1, 600)]
        [Display(Name = "Tenure (months)")]
        public int TenureMonths { get; set; }
        [Range(typeof(decimal), "0.01", "100")]
        [Display(Name = "ROI (% per year)")]
        public decimal AnnualRate { get; set; }
    }
}
