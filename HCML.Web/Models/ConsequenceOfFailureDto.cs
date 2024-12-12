using HCML.Structure.Impacts;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HCML.Web.Models
{
    public class ConsequenceOfFailureDto : ConsequenceOfFailureViewModel
    {

        public static SelectList BusinessReputationImpactOptions
        {
            get
            {
                var opts = new SelectList(BusinessReputationImpacts.GetBusinessReputationImpacts);
                return opts;
            }
        }
        public static SelectList EnvironmentalImpactOptions
        {
            get
            {
                var opts = new SelectList(EnvironmentalImpacts.GetEnvironmentalImpacts);
                return opts;
            }
        }

        public static SelectList ProductionLossImpactOptions
        {
            get
            {
                var opts = new SelectList(ProductionLossImpacts.GetProductionLossImpacts);
                return opts;
            }
        }
    }

}