using Microsoft.ML;

namespace SL_TourismGuide.ML
{
    public class TransportMLService
    {
        private readonly MLContext _mlContext;

        private ITransformer? _modeModel;
        private PredictionEngine<TransportData, TransportModePrediction>? _modeEngine;

        private ITransformer? _timeModel;
        private PredictionEngine<TransportData, TransportTimePrediction>? _timeEngine;

        public TransportMLService()
        {
            _mlContext = new MLContext(seed: 1);
            TrainModels();
        }

        private void TrainModels()
        {
            var dataPath = Path.Combine(Directory.GetCurrentDirectory(),
                "wwwroot", "data", "sri_lanka_transport_ml_dataset.csv");

            var data = _mlContext.Data.LoadFromTextFile<TransportData>(
                dataPath, hasHeader: true, separatorChar: ',');

            // =========================
            // 1) CLASSIFICATION (Mode)
            // =========================
            var modePipeline =
                _mlContext.Transforms.Conversion.MapValueToKey("Label", nameof(TransportData.BestMode))
                .Append(_mlContext.Transforms.Concatenate("Features",
                    nameof(TransportData.DistanceKm),
                    nameof(TransportData.TrafficLevel),
                    nameof(TransportData.TicketCostLevel)))
                .Append(_mlContext.MulticlassClassification.Trainers.SdcaMaximumEntropy())
                .Append(_mlContext.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

            _modeModel = modePipeline.Fit(data);
            _modeEngine = _mlContext.Model.CreatePredictionEngine<TransportData, TransportModePrediction>(_modeModel);

            // =========================
            // 2) REGRESSION (Time)
            // =========================
            var timePipeline =
                _mlContext.Transforms.CopyColumns("Label", nameof(TransportData.EstTimeMin))
                .Append(_mlContext.Transforms.Concatenate("Features",
                    nameof(TransportData.DistanceKm),
                    nameof(TransportData.TrafficLevel),
                    nameof(TransportData.TicketCostLevel)))
                .Append(_mlContext.Regression.Trainers.FastTree());

            _timeModel = timePipeline.Fit(data);
            _timeEngine = _mlContext.Model.CreatePredictionEngine<TransportData, TransportTimePrediction>(_timeModel);
        }

        public (string mode, float estTimeMin) PredictAll(float distance, float traffic, float cost)
        {
            var input = new TransportData
            {
                DistanceKm = distance,
                TrafficLevel = traffic,
                TicketCostLevel = cost
            };

            var mode = _modeEngine!.Predict(input).BestMode;
            var time = _timeEngine!.Predict(input).EstTimeMin;

            // Keep safe range (optional)
            if (time < 10) time = 10;

            return (mode, time);
        }
    }
}