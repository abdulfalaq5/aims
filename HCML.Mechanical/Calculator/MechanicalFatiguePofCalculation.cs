using HCML.Mechanical.Constants;
using HCML.Mechanical.ViewModels;
using System.ComponentModel.DataAnnotations;
using HCML.Mechanical.Constant;

namespace HCML.Mechanical.Calculator
{
    public class MechanicalFatiguePofCalculation
    {
        private MechanicalComponentViewModel _componentViewModel;// { set; private get; }

        public MechanicalFatiguePofCalculation(MechanicalComponentViewModel componentViewModel)
        {
            _componentViewModel = componentViewModel;
        }

        [Display(Name="Total DF Fatigue")]
        public decimal TotalDfFatiqueVal => TotalDfFatique();
        public decimal TotalDfFatique()
        {
            decimal res = 0M;
            if (_componentViewModel.ComponentType == MechanicalComponentType.PIPE &&
                _componentViewModel.MechanicalFatique == true)
            {
                if (_componentViewModel.Diameter <= 2.375M)
                {
                    if (_componentViewModel.PipeSupportQuality == "Bad")
                        res= 5000M;
                    else
                        res= 500M;
                }
                else if(_componentViewModel.Diameter<=4.5M)
                {
                    if (_componentViewModel.PipeSupportQuality == "Bad")
                        res= 50M;
                    else
                        res= 5M;
                }
            }
            else
            {
                res= 0M;
            }

            return res;
        }

        public void SetComponentViewModel(MechanicalComponentViewModel componentViewModel)
        {
            _componentViewModel = componentViewModel;
        }
    }
}