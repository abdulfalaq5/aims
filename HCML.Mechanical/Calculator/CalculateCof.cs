using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.Models;
using HCML.Mechanical.ViewModels;

namespace HCML.Mechanical.Calculator
{
    public class CalculateCof
    {
        private readonly MechanicalComponentViewModel _componentViewModel;
        public CalculateCof(MechanicalComponentViewModel componentViewModel)
        {
            this._componentViewModel = componentViewModel;
        }
        #region flamability
        public int Nf
        {
            get
            {
                int res = 0;
                var nf = MEDropdownlist.HSECOFFluidFlamability.FirstOrDefault(d => d.Item1 == _componentViewModel.HSE_COF_FluidCategory_Flammability);
                if (nf != null)
                    res = nf.Item2;
                return res;
            }
        }

        [Display(Name = "People Flammability COF ($)")]
        public decimal HseFlammabilityCof
        {
            get
            {
                //=VLOOKUP(U6,'Dropdown List'!$D$18:$H$23,MATCH(Q6,'Dropdown List'!$D$18:$H$18,0),FALSE)
                decimal res = 0;
                var cof = MEDropdownlist.FlammabilityCofs.FirstOrDefault(d=> d.FluidReleaseQty==ReleasedQuantityScore && d.Flammability==Flamability);
                if(cof!=null)
                    res=cof.CofValue;

                return res;
            }
        }

        [Display(Name= "Released Quantity Score")]
        public decimal ReleasedQuantityScore
        {
            get
            {
                decimal res;
                if (SelectedMass < 22)
                    res = 1;
                else if (SelectedMass < 220)
                    res = 2;
                else if (SelectedMass < 2200)
                    res = 3;
                else if (SelectedMass < 22000)
                    res = 4;
                else
                    res = 5;
                return res;
            }
        }

        [Display(Name = "Selected Mass (lbs)")]
        [DisplayFormat(DataFormatString = "{0:N4}")]
        public decimal SelectedMass
        {
            get
            {
                var r = new[] { _componentViewModel.InventoryMass, ComponentMass };
                return r.Max();
            }
        }


        [Display(Name = "Component Mass (lbs)")]
        [DisplayFormat(DataFormatString = "{0:N4}")]
        public decimal ComponentMass
        {
            get
            {
                decimal molecullarWeight = 0;
                if (_componentViewModel.FluidHmbData is null)
                    return molecullarWeight;
                var fluidMolecularWeight = HcFluidPropertiesTable.Properties.FirstOrDefault(d => d.Component == _componentViewModel.FluidHmbData.RepFluid);
                if (fluidMolecularWeight != null)
                    molecullarWeight = fluidMolecularWeight.MolecullarWeight;
                decimal res = _componentViewModel.VolumeofEquipment * (molecullarWeight * 1);
                return res;
            }
        }
        public decimal Flamability
        {
            get
            {
                decimal res = 0;
                if (Nf < 2)
                    res = 1;
                else if (_componentViewModel.OperatingTemperature < FlashPointTemperature)
                    res = 2;
                else if (_componentViewModel.OperatingTemperature < AutoIgnitionTemperature)
                    res = 3;
                else
                    res = 4;

                return res;
            }
        }
        [Display(Name = "Auto Ignition Temperature (Deg. F)")]
        public decimal AutoIgnitionTemperature
        {
            get
            {
                decimal res = 0;
                if (_componentViewModel.HcFluidProperty != null)
                    res = _componentViewModel.HcFluidProperty.AutoIgnitionPoint;
                return res;
            }
        }

        [Display(Name = "Flash Point Temperature (Deg. F)")]
        public decimal FlashPointTemperature
        {
            get
            {
                decimal res = 0;
                if (_componentViewModel.HcFluidProperty != null)
                    res = _componentViewModel.HcFluidProperty.FlashPoint;
                return res;
            }
        }
        #endregion

        #region toxicity
        public decimal Nh
        {
            get
            {
                //=VLOOKUP(W6,'Dropdown List'!$J$3:$K$8,2,FALSE)
                decimal res=0;
                var toxicityIndex = MEDropdownlist.HSECOFFluidToxicity.FirstOrDefault(d=> d.Item1==_componentViewModel.HSE_COF_FluidCategory_Toxicity);
                if(toxicityIndex!=null)
                    res=toxicityIndex.Item2;
                return res;
            }
        }

        [Display(Name ="Toxicity Properties")]
        public decimal ToxicityProperties
        {
            get
            {
                decimal res=0;
                if(Nh<=1)
                    res=1;
                else if(Nh==2)
                {
                    if(_componentViewModel.FluidHmbData.H2S<0.01M)
                        res=2;
                    else
                        res=3;
                }
                else if (Nh == 3)
                {
                    if(_componentViewModel.FluidHmbData.H2S<0.01M)
                        res=2;
                    else
                        res=4;
                }
                else
                    res=5;
                return res;
            }
        }

        [Display(Name ="Toxicity Concentration")]
        public decimal ToxicityConcentration
        {
            get
            {
                decimal res=0;
                if(_componentViewModel.FluidHmbData.H2S<0.1M)
                    res=1;
                else if(_componentViewModel.FluidHmbData.H2S<1M)
                    res=2;
                else if(_componentViewModel.FluidHmbData.H2S<10M)
                    res=3;
                else
                    res=4;
                return res;
            }
        }
        [Display(Name ="People Toxicity COF ($)")]
        public decimal HseToxicityCof
        {
            get
            {
                decimal res=0;
                var toxicCof = MEDropdownlist.ToxicityCofs.FirstOrDefault(d=> d.ToxicityLevel==ToxicityProperties && d.ToxicityConcentration==ToxicityConcentration);
                if(toxicCof!=null)
                    res=toxicCof.CofValue;
                return res;
            }
        }
        #endregion

        #region VCE
        [Display(Name = "Boiling Point (Deg. F)")]
        public decimal BoilingPoint
        {
            get
            {
                decimal res = 0;
                var fluidproperties = HcFluidPropertiesTable.Properties.FirstOrDefault(d=> d.Component==_componentViewModel.FluidHmbData.RepFluid);
                if (fluidproperties != null)
                    res=fluidproperties.BoilingPoint;

                return res;
            }
        }

        [Display(Name = "VCE Potential")]
        public string VcePotential
        {
            get
            {
                string res = "Low";
                if (_componentViewModel.FluidHmbData.Phase.Equals("Gas", StringComparison.OrdinalIgnoreCase))
                    res = "Low";
                else if(_componentViewModel.FluidHmbData.Phase.Equals("Liquid", StringComparison.OrdinalIgnoreCase))
                {
                    if (_componentViewModel.OperatingTemperature < BoilingPoint)
                        res = "Low";
                    else if (BoilingPoint < 50)
                        res = "High";
                    else
                        res = "Medium";
                }
                return res;

            }
        }
        [Display(Name = "Fluid Release Quantity Score")]
        public decimal FluidReleaseQuantityScore
        {
            get
            {
                //=IF(T6<220;1;IF(T6<2200;2;3))
                decimal res = 0;
                if (SelectedMass < 220)
                    res = 1;
                else if (SelectedMass < 2200)
                    res = 2;
                else
                    res = 3;
                return res;
            }

        }

        [Display(Name = "VCE COF ($)")]
        public decimal HseVceCof
        {
            get
            {
                //=VLOOKUP(AD6;'Dropdown List'!$Q$14:$T$17;@MATCH(AC6;'Dropdown List'!$Q$14:$T$14;0);FALSE)
                decimal res = 0;
                var cof = MEDropdownlist.VceCofs.FirstOrDefault(d =>
                    d.VceFluidReleaseQuantity == ReleasedQuantityScore && d.VcePotential == VcePotential);
                if (cof != null)
                    res = cof.CofValue;
                return res;
            }
        }



        #endregion

        [Display(Name ="Total People COF ($)")]
        [DisplayFormat(DataFormatString ="{0:N2}")]
        public decimal TotalHseCof
        {
            get
            {
                // Formula: COF people = People Density x Consequence Area (m²) x Unit Cost
                // Unit cost = max( HseFlammabilityCof, HseToxicityCof, HseVceCof )
                decimal[] re = new[] { HseFlammabilityCof, HseToxicityCof, HseVceCof };
                decimal res = _componentViewModel.PopulationDensityFactor
                            * _componentViewModel.ConsequenceArea
                            * re.Max();
                return res;
            }
        }

        #region environment_cof

        [Display(Name = "Environment Potential")]
        public string EnvironmentPotential
        {
            get
            {
                string res = "Low";
                if (Nf == 4)
                    res = "Low";
                else if(Nh==1)
                    if (BoilingPoint < 200)
                        res = "Low";
                    else
                        res = "Medium";
                else
                    res = "High";

                return res;
            }
        }

        [Display(Name = "Environmental Release Quantity Score")]
        public decimal EnvironmentReleaseQuantityScore
        {
            get
            {
                decimal res = 0;
                if (SelectedMass < 44)
                    res = 1;
                else if (SelectedMass < 440 )
                    res = 2;
                else if (SelectedMass < 22000) 
                    res = 3;
                else if (SelectedMass < 220000)
                    res = 4;
                else 
                    res=5;
                return res;
            }
        }

        [Display(Name = "Environment COF")]
        public decimal EnvironmentCof
        {
            get
            {
                decimal res = 0;
                var cof = MEDropdownlist.EnvironmentCofs.FirstOrDefault(d =>
                    d.EnvReleaseScore == EnvironmentReleaseQuantityScore
                    && d.EnvPotential == EnvironmentPotential);
                if (cof != null)
                    res = cof.CofValue;
                return res;
            }
        }

        #endregion

        #region economic_cof

        [Display(Name = "Economic COF ($)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal EconomicCof
        {
            get
            {
                decimal res = (_componentViewModel.DaysToRepair * (_componentViewModel.DailyProductionLost??0) +
                              _componentViewModel.RepairCost);
                return res;
            }
        }

        #endregion

        [Display(Name = "Total COF ($)")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal TotalCof
        {
            get
            {
                decimal res = TotalHseCof + EnvironmentCof + EconomicCof;
                return res;
            }
        }

        [Display(Name="Consequence Rating")]
        public string Rating
        {
            get
            {
               return MechanicalMatrix.CofRating(TotalCof);
                // string res="E";
                // if(TotalCof<10000M)
                //     res="E";
                // else if(TotalCof>=10000M && TotalCof <100000M)
                //     res="D";
                // else if(TotalCof>=100000M  && TotalCof<500000M)
                //     res="C";
                // else if(TotalCof>=500000M && TotalCof<10000000M)
                //     res="B";
                // else if(TotalCof>=10000000)
                //     res="A";
                // return res;

            }
        }

    }
}