using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Trainers;
using AutoLendingRiskManagement.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace AutoLendingRiskManagement
{
    public class RiskPredictionEngine
    {
        private readonly MLContext _mlContext;
        private ITransformer _model;
        private readonly string _modelPath = "RiskModel.zip";

        public RiskPredictionEngine()
        {
            _mlContext = new MLContext(seed: 0);
        }

        // Train the model using Logistic Regression
        public void Train(List<LoanData> data)
        {
            IDataView dataView = _mlContext.Data.LoadFromEnumerable(data);

            // Pipeline: Normalize features -> Logistic Regression
            var pipeline = _mlContext.Transforms.Concatenate("Features", nameof(LoanData.CreditScore), nameof(LoanData.Income), nameof(LoanData.LoanAmount),
                nameof(LoanData.LoanTermMonths), nameof(LoanData.DebtToIncomeRatio), nameof(LoanData.EmploymentYears), nameof(LoanData.HasCollateral),
                nameof(LoanData.PreviousDefault), nameof(LoanData.VehicleAge), nameof(LoanData.InterestRate))
                .Append(_mlContext.Transforms.NormalizeMinMax("Features"))
                .Append(_mlContext.BinaryClassification.Trainers.LbfgsLogisticRegression(labelColumnName: "Label", featureColumnName: "Features"));

            _model = pipeline.Fit(dataView);

            // Evaluate (split data for simplicity; use cross-validation in production)
            var trainTestSplit = _mlContext.Data.TrainTestSplit(dataView, testFraction: 0.2);
            var predictions = _model.Transform(trainTestSplit.TestSet);
            var metrics = _mlContext.BinaryClassification.Evaluate(predictions, "Label");
            Console.WriteLine($"Accuracy: {metrics.Accuracy:P2}, AUC: {metrics.AreaUnderRocCurve:P2}");

            // Save model
            _mlContext.Model.Save(_model, dataView.Schema, _modelPath);
        }

        // Predict risk for a single loan
        public LoanPrediction Predict(LoanData loan)
        {
            if (_model == null)
            {
                var schema = _mlContext.Data.LoadFromEnumerable(new List<LoanData>()).Schema;
                _model = _mlContext.Model.Load(_modelPath, out var _);
            }

            var predictionEngine = _mlContext.Model.CreatePredictionEngine<LoanData, LoanPrediction>(_model);
            return predictionEngine.Predict(loan);
        }

        // Batch predict
        public IEnumerable<LoanPrediction> PredictBatch(IEnumerable<LoanData> loans)
        {
            if (_model == null)
            {
                var schema = _mlContext.Data.LoadFromEnumerable(new List<LoanData>()).Schema;
                _model = _mlContext.Model.Load(_modelPath, out var _);
            }

            IDataView dataView = _mlContext.Data.LoadFromEnumerable(loans);
            var predictions = _model.Transform(dataView);
            return _mlContext.Data.CreateEnumerable<LoanPrediction>(predictions, reuseRowObject: false);
        }
    }
}