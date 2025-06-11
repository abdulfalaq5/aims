using System;

namespace HCML.Structure.Models
{
    public class RiskSummaryDto
    {
        public string PlatformName { get; set; }
        public decimal WaterDepth { get; set; }
        public int ServiceYears { get; set; }
        public int NumOfLegs { get; set; }
        public int YearDesign { get; set; }
        public int YearOperation { get { return DateTime.Now.Year - YearDesign; } }
        public string LOFSummary { get; set; }
        public string COFSummary { get; set; }
        public string PlatformRisk { get; set; }
        public int InspectionPlan { get; set; }
        public int AreaId { get; set; }
        public string AreaName { get; set; }
        public int NextRequal { get; set; }
        public int LastInspectionYear { get; set; }

        private int _AssesmentDataID;
        public int AssesmentDataID
        {
            get { return _AssesmentDataID; }
             set
            {
                _AssesmentDataID = value;
            }
        }
        public decimal DesignScore { get; set; }
        public decimal ConditionScore { get; set; }
        public decimal LoadingScore { get; set; }
        public decimal TotalLofScore { get { return DesignScore + ConditionScore + LoadingScore; } }
        // public decimal HealthScore { get; set; }
        public string EnvironmentalScore { get; set; }
        // public decimal SafetyScore { get; set; }
        public string ProductionScore { get; set; }
        // public decimal FacilityScore { get; set; }
        public string PeopleScore { get; set; }

        public string BusinessReputationScore { get; set; }
        public string LastInspectionLevel { get; set; }
        public bool L1 { get; set; }
        public bool L2 { get; set; }
        public bool L3 { get; set; }
        public bool L4 { get; set; }
        public string FinalInspectionLevel
        {
            get
            {
                string res = "";
                if (L1 && L2)
                    res += "L1,L2";
                if (L3)
                    res += ",L3";
                if (L4)
                    res += ",L4";
                return res;
            }
        }

        public int PlatformId { get; set; }

        public AssesmentDataInspectionDetail[] AssesmentDataInspectionDetails { get;set;}
    }
}