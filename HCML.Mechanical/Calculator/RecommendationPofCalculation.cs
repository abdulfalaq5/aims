using System.ComponentModel.DataAnnotations;
using System.Linq;
using HCML.Mechanical.ViewModels;

namespace HCML.Mechanical.Calculator
{
    public class RecommendationPofCalculation
    {
        private readonly MechanicalComponentViewModel _component;
        private readonly MechanicalFatiguePofCalculation _mechanicalFatiquePof;
        public RecommendationPofCalculation(MechanicalComponentViewModel component)
        {
            _component=component;
            _mechanicalFatiquePof = new MechanicalFatiguePofCalculation(component);
        }


        [Display(Name = "Probability Rating")]
        public int ProbabilityRatingPlanDate
        {
            get
            {
                int res = 0;
                if (TotalPofPlanDate < 0.0001M)
                    res = 1;
                else if (TotalPofPlanDate >= 0.0001M && TotalPofPlanDate < 0.001M)
                    res = 2;
                else if (TotalPofPlanDate >= 0.001M && TotalPofPlanDate < 0.01M)
                    res = 3;
                else if (TotalPofPlanDate >= 0.01M && TotalPofPlanDate < 0.1M)
                    res = 4;
                else if (TotalPofPlanDate >= 0.1M && TotalPofPlanDate < 1)
                    res = 5;
                return res;
            }
        }

        [Display(Name = "Total POF (Plan Date with Inspection)")]
        [DisplayFormat(DataFormatString = "{0:N7}")]
        public decimal TotalPofPlanDate
        {
            get
            {
                decimal res=0;
                res= TotalDfPlanDateWithInspection * CalculatePof.GenericFailureFrequency(_component.ComponentCategory);
                return res;
            }
        }
        [Display(Name = "Total DF (Plan Date with Inspection)")]
        public decimal TotalDfPlanDateWithInspection
        {
            get
            {
                decimal res=0;
                if(InternalThinningPof.ThinningType=="General")
                    res=  InternalThinningPof.TotalDfPlanDateWithInspectionVal+ ExternalThinningPof.TotalDfPlanDateWithInspectionVal+
                                          CrackingPof.TotalDfPlanDateWithInspectionVal + _mechanicalFatiquePof.TotalDfFatiqueVal ;
                else
                {
                    decimal[] df = new[] {ExternalThinningPof.TotalDfPlanDateWithInspectionVal, InternalThinningPof.TotalDfPlanDateWithInspectionVal};

                    res= df.Max()+CrackingPof.TotalDfPlanDateWithInspectionVal+_mechanicalFatiquePof.TotalDfFatiqueVal;
                }
                return res;
            }
        }

        public CrackingPofCalculation CrackingPof
        {
            get
            {
                if(_component.ActiveInspection!=null)
                    return new CrackingPofCalculation(_component, _component.ActiveInspection.CrackingInspectionEffVal);
                return new CrackingPofCalculation(_component);
            }
        }

        public ExternalThinningPofCalculation ExternalThinningPof
        {
            get
            {
                if(_component.ActiveInspection!=null)
                    return new ExternalThinningPofCalculation(_component, _component.ActiveInspection.ExternalInspectionEffVal);
                return new ExternalThinningPofCalculation(_component);

            }
        }

        public InternalThinningPofCalculation InternalThinningPof
        {
            get
            {
                if(_component.ActiveInspection!=null)
                    return new InternalThinningPofCalculation(_component, _component.ActiveInspection.InternalInspectionEffVal);

                return new InternalThinningPofCalculation(_component);
            }
        }
    }
}