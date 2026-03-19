using System.Collections.Generic;

namespace Clinical.Models
{
    public class Variation
    {
        public string Id { get; set; }
        public bool HasVariation { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
    }

    public class ClinicalPathViewModel
    {
        public Patient Patient { get; set; }
        public List<Stage> Stages { get; set; } = new List<Stage>();
        public Stage CurrentStage { get; set; }
        public Variation Variation { get; set; }
        public string CurrentUser { get; set; }
        public string Department { get; set; }
        public double AverageHospitalDays { get; set; }
        public double PredictedDeviation { get; set; }
        public double CostReductionRate { get; set; }
    }
}