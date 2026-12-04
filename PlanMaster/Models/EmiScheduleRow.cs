using System;

namespace PlanMaster.Models
{
    public class EmiScheduleRow
    {
        public int InstallmentNumber { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Amount { get; set; }
    }
}
