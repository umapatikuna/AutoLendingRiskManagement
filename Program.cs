using System;
using System.Linq;
using AutoLendingRiskManagement.Models;

namespace AutoLendingRiskManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            // Data Ingestion
            var ingestion = new DataIngestion();
            var data = ingestion.GenerateStaticData(10000);
            Console.WriteLine($"Generated {data.Count} loan records.");

            // Train Model
            var engine = new RiskPredictionEngine();
            engine.Train(data);

            // Example Prediction
            var sampleLoan = new LoanData
            {
                CreditScore = 850, //Calculated
                Income = 2000000,
                LoanAmount = 1400000,
                LoanTermMonths = 1,
                DebtToIncomeRatio = 0.3f,//Calculated- Home loan, Education loan
                EmploymentYears = 7,
                HasCollateral = 1,
                PreviousDefault = 0, //calculated
                VehicleAge = 5, 
                InterestRate = 8.5f
            };

            var prediction = engine.Predict(sampleLoan);
            Console.WriteLine($"Predicted Default: {prediction.PredictedDefault}, Probability: {prediction.Probability:P2}");
        }
    }
}