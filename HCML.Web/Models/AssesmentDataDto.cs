using HCML.Structure.Criteria;
using HCML.Structure.ViewModels;

namespace HCML.Web.Models
{
    public class AssesmentDataDto: AssesmentDataViewModel
    {
        public PlatformCharacteristicCriteria? PlatformCharacteristic { get; set; }
        public PlatformPresentConditionCriteria? PlatformPresentCondition { get; set; }
        public LoadingSusceptibilityCriteria? PlatformLoadingSusceptibility { get; set; }

        public ConsequenceCriteria? ConsequenceCriteria { get; set; }

        public decimal TotalLOFScore
        {
            get
            {
                if (PlatformCharacteristic == null || PlatformPresentCondition == null || PlatformLoadingSusceptibility == null)
                    return 0;
                return PlatformCharacteristic.TotalScore + PlatformPresentCondition.TotalScore + PlatformLoadingSusceptibility.TotalScore;
            }
        }
        public string WorstCOFScore
        {
            get
            {
                if (ConsequenceCriteria == null)
                    return "";
                return ConsequenceCriteria.MinCofScore;
            }
        }
    }
}