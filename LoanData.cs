using Microsoft.ML.Data;

namespace AutoLendingRiskManagement.Models
{
    public class LoanData
    {
        [LoadColumn(0)] public float CreditScore { get; set; }      // e.g., 300-850
        [LoadColumn(1)] public float Income { get; set; }           // Annual income in USD
        [LoadColumn(2)] public float LoanAmount { get; set; }       // Loan amount in USD
        [LoadColumn(3)] public float LoanTermMonths { get; set; }   // Loan duration
        [LoadColumn(4)] public float DebtToIncomeRatio { get; set; }// DTI ratio (0-1)
        [LoadColumn(5)] public float EmploymentYears { get; set; }  // Years employed
        [LoadColumn(6)] public Single HasCollateral { get; set; }     // 1 if yes, 0 if no
        [LoadColumn(7)] public Single PreviousDefault { get; set; }   // 1 if yes, 0 if no
        [LoadColumn(8)] public float VehicleAge { get; set; }       // Age of vehicle in years
        [LoadColumn(9)] public float InterestRate { get; set; }     // Annual interest rate %

        [LoadColumn(10)]
        [ColumnName("Label")]
        public bool WillDefault { get; set; }  // Target: true if risky (default), false otherwise
    }

    public class LoanPrediction
    {
        [ColumnName("PredictedLabel")]
        public bool PredictedDefault { get; set; }

        public float Probability { get; set; }
        public float Score { get; set; }
    }
}