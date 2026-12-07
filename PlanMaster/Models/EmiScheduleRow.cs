using System;

namespace PlanMaster.Models
{
    public class EmiScheduleRow
    {
        public int InstallmentNumber { get; set; }
        public DateTime DueDate { get; set; }
        public decimal Amount { get; set; }
        
        // Added constructor for initialization from LoanPlan
        public EmiScheduleRow(int installmentNumber, DateTime dueDate, decimal amount)
        {
            InstallmentNumber = installmentNumber;
            DueDate = dueDate;
            Amount = amount;
        }
    }
}
