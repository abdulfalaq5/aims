using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.ViewModels;
using Serilog;

namespace HCML.Mechanical.Calculator
{
    public class InternalThinningPofCalculation : IPofCalculation
    {
        // public InternalThinningPofCalculation()
        // {
        //
        // }
        public InternalThinningPofCalculation(in MechanicalComponentViewModel mechanicalComponentViewModel, string inspectionEffe = null)
        {
            _componentViewModel=mechanicalComponentViewModel;
            InspectionEffectiveness = inspectionEffe;
            logger = Log.ForContext<InternalThinningPofCalculation>();
        }
        private readonly ILogger logger;
        private MechanicalComponentViewModel _componentViewModel;// { get; set; }
        public void SetComponentViewModel(MechanicalComponentViewModel model)
        {
            _componentViewModel = model;
        }
        public string ThinningType
        {
            get
            {
                if (_componentViewModel.Internal_Thinning_Mechanism == "Acid Sour Water Corrosion")
                    return "General";
                else
                    return "Local";
            }
        }

        [Display(Name = "Retirement Date")]
        public DateTime RetirementDate
        {
            get
            {
                try { 
                var additionalDate =
                    ((_componentViewModel.FurnishedThickness - _componentViewModel.MinimumThickness) /
                     _componentViewModel.Internal_Thinning_CalculatedCR) * 365000 / 2;
                 var maxedDate =  _componentViewModel.StartDate.AddDays(decimal.ToInt32(additionalDate));
                 var dates = new[] {_componentViewModel.StartDate, maxedDate};
                 return dates.Max();
                }
                catch(Exception ex)
                {
                    logger.Error(ex,"Error : "+ex.Message);
                }
                return DateTime.MinValue;

            }
        }
        private decimal ArtCalculation()
        {
            decimal thickness = 0M,cr=0M;

            // =S6*(IF($Z6="Measured",AE6,AG6)/(IF($Z6="Measured",$AC6,$AA6)*1000))
            // =20*(IF($Z52="Measured",AE52,AG52)
            //  /
            //  (IF($Z52="Measured",$AC52,$AA52)*1000)
            // )
            if (_componentViewModel.Internal_Thinning_CRMethod == CrMethodType.Measured)
            {
                thickness = _componentViewModel.Internal_Thinning_MeasuredThickness;
                cr = _componentViewModel.Internal_Thinning_MeasuredCR;
            }
            else
            {
                thickness = _componentViewModel.FurnishedThickness;
                cr = _componentViewModel.Internal_Thinning_CalculatedCR;
            }

            if (thickness == 0)
                return 0;
            try
            {
                decimal result = (cr / (thickness * 1000M));
                return result;
            }
            catch (Exception e)
            {
                logger.Error(e, "Error :" + e.Message);

            }
            return 0;
        }

        [Display(Name ="ART (RBI Date)")]
        public decimal ArtRbiDateVal { get { return ArtRbiDate(); } }

        private decimal ArtRbiDate()
        {

            try
            {
                decimal componentAge = 0M;
                if (decimal.TryParse(_componentViewModel.ComponentAge, out componentAge))
                {
                    decimal result = componentAge * ArtCalculation();
                    return result;
                }

                return 0;
            }
            catch (Exception e)
            {
                logger.Error(e,"Error "+e.Message);
            }
            return 0;
        }


        [Display(Name = "ART (Plan Date)")]
        [DisplayFormat(DataFormatString = "{0:N7}")]
        public decimal ArtPlanDateVal { get { return ArtPlanDate(); } }
        private decimal ArtPlanDate()
        {
            try
            {
                decimal result = 20.0M * ArtCalculation();
                logger.Information($"nameof(ArtPlanDate) : {result}");
                return result;
            }
            catch (Exception e)
            {
                logger.Error(e,"Error "+ e.Message);
            }
            return 0;
        }

        [Display(Name = "Total DF (RBI Date)")]
        public decimal TotalDfRbiDateVal { get { return TotalDfRbiDate(); } }
        private string _inspectionEffectiveness;
        public string InspectionEffectiveness { get
            {
                if(_inspectionEffectiveness is null)
                    return _componentViewModel.Internal_Thinning_InspectionEffectiveness + _componentViewModel.Internal_Thinning_NoOfInspection;
                return _inspectionEffectiveness;
            }
            private set { _inspectionEffectiveness=value; }
            }
        private decimal TotalDfRbiDate()
        {
            try
            {
                //string effectNoOfInspection =
                //                              ComponentViewModel.Internal_Thinning_InspectionEffectiveness+ComponentViewModel.Internal_Thinning_NoOfInspection ;

                decimal artrbi = ArtRbiDate();
                var inspectionDf =
                    InspectionArtDf.InspectionThinningDfs.FirstOrDefault(d => artrbi < d.ArtMax && artrbi >= d.ArtMin);

                decimal result = 0M;

                if(inspectionDf!=null)
                    result =  inspectionDf.GetValue(inspectionDf, InspectionEffectiveness);

                return result;
            }
            catch (Exception e)
            {
                logger.Error(e,"Error "+ e.Message);
            }
            return 0;
        }
        [Display(Name = "Total DF (Plan Date With Inspection)")]
        public decimal TotalDfPlanDateWithInspectionVal => TotalDfPlanDateWithInspection();

        [Display(Name = "Total DF (Plan Date)")]
        public decimal TotalDfPlanDateVal => TotalDfPlanDate();

        private decimal TotalDfPlanDate()
        {
            try
            {
                //string effectNoOfInspection = ComponentViewModel.Internal_Thinning_InspectionEffectiveness +
                //                              ComponentViewModel.Internal_Thinning_NoOfInspection;

                decimal artrbi = ArtPlanDate();
                var inspectionDf =
                    InspectionArtDf.InspectionThinningDfs.FirstOrDefault(d => artrbi < d.ArtMax && artrbi >= d.ArtMin);

                decimal result = 0M;

                if(inspectionDf!=null)
                    result =  inspectionDf.GetValue(inspectionDf, InspectionEffectiveness);
                return result;
            }
            catch (Exception e)
            {
                logger.Error(e,"Error "+ e.Message);
            }
            return 0;
        }
        private decimal TotalDfPlanDateWithInspection()
        {
            try
            {
                var inspectionEff = $"{_componentViewModel.Internal_Thinning_Min_InspectionEffectiveness}{_componentViewModel.Internal_Thinning_Min_NoOfInspection}";
                var vals = new List<decimal>();
                vals.Add(TotalDfPlanDateVal);
                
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
                // if(inspectionDf!=null)
                //     result =  inspectionDf.GetValue(inspectionDf, InspectionEffectiveness);
                // return result;
            }
            catch (Exception e)
            {
                logger.Error(e,"Error "+ e.Message);
            }
            return 0;
        }
    }
}