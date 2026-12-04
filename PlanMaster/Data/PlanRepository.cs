using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using PlanMaster.Models;

namespace PlanMaster.Data
{
    public class PlanRepository
    {
        private readonly string connectionString =
            ConfigurationManager.ConnectionStrings["PlanMaster"].ConnectionString;

        public void SavePlan(LoanPlan plan)
        {
            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.Plan_Save", connection))
            {
                command.CommandType = CommandType.StoredProcedure;

                command.Parameters.Add("@PlanName", SqlDbType.NVarChar, 80)
                    .Value = plan.PlanName.Trim();

                command.Parameters.Add("@TenureMonths", SqlDbType.Int)
                    .Value = plan.TenureMonths;

                var rateParameter = command.Parameters.Add("@AnnualRate", SqlDbType.Decimal);
                rateParameter.Precision = 6;
                rateParameter.Scale = 3;
                rateParameter.Value = plan.AnnualRate;

                connection.Open();
                command.ExecuteNonQuery();
            }
        }

        public List<LoanPlan> GetAllPlans()
        {
            var plans = new List<LoanPlan>();

            using (var connection = new SqlConnection(connectionString))
            using (var command = new SqlCommand("dbo.Plan_GetAll", connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var plan = new LoanPlan
                        {
                            PlanId = reader.GetInt32(reader.GetOrdinal("PlanId")),
                            PlanName = reader.GetString(reader.GetOrdinal("PlanName")),
                            TenureMonths = reader.GetInt32(reader.GetOrdinal("TenureMonths")),
                            AnnualRate = reader.GetDecimal(reader.GetOrdinal("AnnualRate"))
                        };

                        plans.Add(plan);
                    }
                }
            }

            return plans;
        }
    }
}
