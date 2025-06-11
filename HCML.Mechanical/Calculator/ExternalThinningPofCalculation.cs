using HCML.Mechanical.Constants;
using HCML.Mechanical.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using HCML.Mechanical.Constant;

namespace HCML.Mechanical.Calculator
{


    public class ExternalThinningPofCalculation : IPofCalculation
    {
        public ExternalThinningPofCalculation()
        {

        }

        public ExternalThinningPofCalculation(MechanicalComponentViewModel mechanicalComponentViewModel, string inspEffect=null)
        {
            _componentViewModel = mechanicalComponentViewModel;
            _inspectionEffectiveness = inspEffect;
        }

        private MechanicalComponentViewModel _componentViewModel;//{ get; set; }
        public void SetComponentViewModel(MechanicalComponentViewModel model)
        {
            _componentViewModel = model;
        }
        [Display(Name ="ART (RBI Date)")]
        public decimal ArtRbiDateVal => ArtRbiDate();

        [Display(Name ="ART (Plan Date)")]
        public decimal ArtPlanDateVal => ArtPlanDate();

        [Display(Name = "Total DF (RBI Date)")]
        public decimal TotalDfRbiDateVal => TotalDfRbiDate();
        
        // [Display(Name = "Total DF (Plan Date With Inspection)")]
        // public decimal TotalDfPlanDateWithInspectionVal => TotalDfPlanDateWithInspection();

        [Display(Name = "Total DF (Plan Date)")]
        public decimal TotalDfPlanDateVal => TotalDfPlanDate();
        
        [Display(Name = "Total DF (Plan Date with Inspection)")]
        public decimal TotalDfPlanDateWithInspectionVal => TotalDfPlanDateWithInspection();

        private string _inspectionEffectiveness;
        public string InspectionEffectiveness
        {
            get
            {
                if (_inspectionEffectiveness is null)
                    return _componentViewModel.External_Thinning_InspectionEffectiveness + _componentViewModel.External_Thinning_NoofInspection;
                return _inspectionEffectiveness;
            }
            private set { _inspectionEffectiveness = value; }
        }

        private decimal ArtRbiDate()
        {
            //=S6*BE6/(AA6*1000)
            decimal componentAge;
            if (decimal.TryParse(_componentViewModel.ComponentAge, out componentAge) && _componentViewModel.FurnishedThickness>0)
            {
                var res = componentAge * ExternalCrUsed() / (_componentViewModel.FurnishedThickness * 1000M);// ComponentViewModel.External_Thinning_MeasuredExternalCR
                return res;
            }
            return 0M;
        }

        public decimal ExternalCrUsed()
        {
            decimal crMethodId = 3M, result = 0M;
            if (_componentViewModel.External_Thinning_CRMethod == CrMethodType.Measured)
                crMethodId = 1M;
            else if (_componentViewModel.External_Thinning_CRMethod == CrMethodType.Calculated)
                crMethodId = 2M;
            else
                crMethodId = 3M;

            if (_componentViewModel.GoverningThinningMechanismID == 1M)
            {
                if (crMethodId == 1M)
                    result = _componentViewModel.External_Thinning_MeasuredExternalCR;
                else if (crMethodId == 2M)
                    result = _componentViewModel.External_Thinning_PaintingCalculatedCR;
                else
                    result = _componentViewModel.External_Thinning_EstimatedExternalCR;

            }
            else if (_componentViewModel.GoverningThinningMechanismID == 2M)
            {
                if (crMethodId == 1M)
                    result = _componentViewModel.External_Thinning_MeasuredExternalCR;
                else if (crMethodId == 2M)
                    result = _componentViewModel.External_Thinning_InsulationCalculatedCR;
                else
                    result = _componentViewModel.External_Thinning_EstimatedExternalCR;
            }
            else
                result = 0M;
            return result;
        }

        private decimal ArtPlanDate()
        {
            if (_componentViewModel.FurnishedThickness <= 0)
                return 0;
            decimal res = 20M * ExternalCrUsed() / (_componentViewModel.FurnishedThickness * 1000M);// ComponentViewModel.External_Thinning_MeasuredExternalCR
            return res;
        }

        private decimal TotalDfRbiDate()
        {
            try
            {
                //string effectNoOfInspection =
                //                              ComponentViewModel.External_Thinning_InspectionEffectiveness + ComponentViewModel.External_Thinning_NoofInspection;

                decimal artrbi = ArtRbiDate();
                var inspectionDf =
                    InspectionArtDf.InspectionThinningDfs.FirstOrDefault(d => artrbi < d.ArtMax && artrbi >= d.ArtMin);

                decimal result = 0M;

                if (inspectionDf != null)
                    result = inspectionDf.GetValue(inspectionDf, InspectionEffectiveness);

                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        
        private decimal TotalDfPlanDateWithInspection()
        {
            try
            {
                //string effectNoOfInspection = ComponentViewModel.External_Thinning_InspectionEffectiveness +
                //                              ComponentViewModel.External_Thinning_NoofInspection;
                var inspectionEff = $"{_componentViewModel.External_Thinning_Min_InspectionEffectiveness}{_componentViewModel.External_Thinning_Min_NoOfInspection}";
                var vals = new List<decimal>();
                vals.Add(TotalDfPlanDateVal);
                
                // if (inspectionEff == InspectionEffectiveness)
                //     vals.Add(TotalDfPlanDateVal);
                // else
                // {
                // }

                decimal artrbi = ArtPlanDate();
                var inspectionDf =
                    InspectionArtDf.InspectionThinningDfs.FirstOrDefault(d => artrbi < d.ArtMax && artrbi >= d.ArtMin);

                decimal result = 0M;

                if (inspectionDf != null)
                    result = inspectionDf.GetValue(inspectionDf, inspectionEff);
                vals.Add(result);
                decimal res = vals.Min();
                return res;
                
                    // decimal artrbi = ArtPlanDate();
                    // var inspectionDf =
                    //     InspectionArtDf.InspectionThinningDfs.FirstOrDefault(d => artrbi < d.ArtMax && artrbi >= d.ArtMin);
                    //
                    // decimal result = 0M;
                    //
                    // if (inspectionDf != null)
                    //     result = inspectionDf.GetValue(inspectionDf, InspectionEffectiveness);
                    //return result;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }
        private decimal TotalDfPlanDate()
        {
            try
            {
                //string effectNoOfInspection = ComponentViewModel.External_Thinning_InspectionEffectiveness +
                //                              ComponentViewModel.External_Thinning_NoofInspection;

                decimal artrbi = ArtPlanDate();
                var inspectionDf =
                    InspectionArtDf.InspectionThinningDfs.FirstOrDefault(d => artrbi < d.ArtMax && artrbi >= d.ArtMin);

                decimal result = 0M;

                if (inspectionDf != null)
                    result = inspectionDf.GetValue(inspectionDf, InspectionEffectiveness);
                return result;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        // private decimal TotalDfPlanDateWithInspection()
        // {
        //     try
        //     {
        //         //string effectNoOfInspection = ComponentViewModel.External_Thinning_InspectionEffectiveness +
        //         //                              ComponentViewModel.External_Thinning_NoofInspection;
        //
        //         decimal artrbi = ArtPlanDate();
        //         var inspectionDf =
        //             InspectionArtDf.InspectionThinningDfs.FirstOrDefault(d => artrbi < d.ArtMax && artrbi >= d.ArtMin);
        //
        //         decimal result = 0M;
        //
        //         if (inspectionDf != null)
        //             result = inspectionDf.GetValue(inspectionDf, InspectionEffectiveness);
        //         return result;
        //     }
        //     catch (Exception e)
        //     {
        //         Console.WriteLine(e);
        //         throw;
        //     }
        // }
    }
}