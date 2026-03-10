using Microsoft.ML.Data;

namespace SL_TourismGuide.ML
{
    public class TransportData
    {
        // CSV columns order:
        // From,To,DistanceKm,TrafficLevel,TicketCostLevel,BestMode,EstTimeMin

        [LoadColumn(2)]
        public float DistanceKm { get; set; }

        [LoadColumn(3)]
        public float TrafficLevel { get; set; }

        [LoadColumn(4)]
        public float TicketCostLevel { get; set; }

        [LoadColumn(5)]
        public string BestMode { get; set; } = "";

        [LoadColumn(6)]
        public float EstTimeMin { get; set; }
    }

    public class TransportModePrediction
    {
        [ColumnName("PredictedLabel")]
        public string BestMode { get; set; } = "";
    }

    public class TransportTimePrediction
    {
        [ColumnName("Score")]
        public float EstTimeMin { get; set; }
    }
}