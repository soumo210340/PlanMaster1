using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PlanMaster.Models
{
    public class EmiViewModel
    {
        public int? PlanId { get; set; }
        public IList<LoanPlan> Plans { get; set; }

        [Range(typeof(decimal), "0.01", "99999999999")]
        [Display(Name = "Loan amount")]
        public decimal? LoanAmount { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Loan date")]
        public DateTime LoanDate { get; set; }

        public decimal? EmiAmount { get; set; }
        public IList<EmiScheduleRow> Schedule { get; set; }
    }
}
