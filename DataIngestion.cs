using AutoLendingRiskManagement.Models;
using System;
using System.Collections.Generic;

namespace AutoLendingRiskManagement
{
    public class DataIngestion
    {
        // Generate static data for 10,00,000 accounts
        public List<LoanData> GenerateStaticData(int count = 1000000)
        {
            var baseRecords = new List<LoanData>
            {
                // Low-risk profile
                new LoanData { CreditScore = 750, Income = 80000, LoanAmount = 15000, LoanTermMonths = 36, DebtToIncomeRatio = 0.2f, EmploymentYears = 10, HasCollateral = 1, PreviousDefault = 0, VehicleAge = 1, InterestRate = 4.5f, WillDefault = false },
                // Medium-risk profile
                new LoanData { CreditScore = 650, Income = 60000, LoanAmount = 20000, LoanTermMonths = 48, DebtToIncomeRatio = 0.4f, EmploymentYears = 5, HasCollateral = 1, PreviousDefault = 0, VehicleAge = 3, InterestRate = 6.0f, WillDefault = false },
                // High-risk profile
                new LoanData { CreditScore = 550, Income = 40000, LoanAmount = 25000, LoanTermMonths = 60, DebtToIncomeRatio = 0.6f, EmploymentYears = 2, HasCollateral = 0, PreviousDefault = 1, VehicleAge = 5, InterestRate = 8.5f, WillDefault = true },
                // Low-risk, high income
                new LoanData { CreditScore = 800, Income = 120000, LoanAmount = 30000, LoanTermMonths = 24, DebtToIncomeRatio = 0.15f, EmploymentYears = 15, HasCollateral = 1, PreviousDefault = 0, VehicleAge = 0, InterestRate = 3.5f, WillDefault = false },
                // Medium-risk, short employment
                new LoanData { CreditScore = 620, Income = 55000, LoanAmount = 18000, LoanTermMonths = 36, DebtToIncomeRatio = 0.5f, EmploymentYears = 1, HasCollateral = 0, PreviousDefault = 0, VehicleAge = 4, InterestRate = 7.0f, WillDefault = true },
                // High-risk, high loan amount
                new LoanData { CreditScore = 500, Income = 35000, LoanAmount = 40000, LoanTermMonths = 72, DebtToIncomeRatio = 0.7f, EmploymentYears = 3, HasCollateral = 0, PreviousDefault = 1, VehicleAge = 6, InterestRate = 9.0f, WillDefault = true },
                // Low-risk, long term
                new LoanData { CreditScore = 780, Income = 90000, LoanAmount = 22000, LoanTermMonths = 60, DebtToIncomeRatio = 0.25f, EmploymentYears = 12, HasCollateral = 1, PreviousDefault = 0, VehicleAge = 2, InterestRate = 5.0f, WillDefault = false },
                // Medium-risk, average profile
                new LoanData { CreditScore = 670, Income = 65000, LoanAmount = 19000, LoanTermMonths = 48, DebtToIncomeRatio = 0.35f, EmploymentYears = 6, HasCollateral = 1, PreviousDefault = 0, VehicleAge = 3, InterestRate = 6.5f, WillDefault = false },
                // High-risk, low income
                new LoanData { CreditScore = 520, Income = 30000, LoanAmount = 23000, LoanTermMonths = 48, DebtToIncomeRatio = 0.65f, EmploymentYears = 4, HasCollateral = 0, PreviousDefault = 1, VehicleAge = 7, InterestRate = 8.0f, WillDefault = true },
                // Low-risk, high collateral
                new LoanData { CreditScore = 790, Income = 100000, LoanAmount = 17000, LoanTermMonths = 36, DebtToIncomeRatio = 0.2f, EmploymentYears = 8, HasCollateral = 1, PreviousDefault = 0, VehicleAge = 1, InterestRate = 4.0f, WillDefault = false }
            };

            var data = new List<LoanData>();
            //while(true)
            for (int i = 0; i < count; i++)
            {
                // Cycle through base records and apply slight deterministic variations
                var baseRecord = baseRecords[i % baseRecords.Count];
                var variation = (float)((i % 10) * 0.01); // Small variation to add diversity
                var loan = new LoanData
                {
                    CreditScore = Math.Max(300, Math.Min(550, baseRecord.CreditScore + variation * 10)),
                    Income = baseRecord.Income + variation * 1000,
                    LoanAmount = baseRecord.LoanAmount + variation * 500,
                    LoanTermMonths = baseRecord.LoanTermMonths + (i % 3),
                    DebtToIncomeRatio = Math.Max(0, Math.Min(1, baseRecord.DebtToIncomeRatio + variation * 0.05f)),
                    EmploymentYears = Math.Max(0, baseRecord.EmploymentYears + variation),
                    HasCollateral = baseRecord.HasCollateral,
                    PreviousDefault = baseRecord.PreviousDefault,
                    VehicleAge = Math.Max(0, baseRecord.VehicleAge + variation),
                    InterestRate = Math.Max(3, Math.Min(15, baseRecord.InterestRate + variation)),
                    WillDefault = baseRecord.WillDefault
                };

                // Adjust WillDefault based on deterministic risk logic
                double riskScore = (850 - loan.CreditScore) / 550.0 + loan.DebtToIncomeRatio + (loan.PreviousDefault);
                loan.WillDefault = riskScore > 0.7; // Fixed threshold for determinism
                data.Add(loan);
            }

            return data;
        }
    }
}
