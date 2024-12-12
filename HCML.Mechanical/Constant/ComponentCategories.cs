using System;
using HCML.Mechanical.Constants;
using Serilog;

namespace HCML.Mechanical.Constant
{
    public sealed class ComponentCategories
    {
        public const string Column ="Column";
        public const string Filter ="Filter";
        public const string FinFanCooler = "Fin/Fan Cooler";
        public const string HeatExchangerShellSide = "Heat Exchanger (Shell Side)";
        public const string HeatExchangerTubeSide= "Heat Exchanger (Tube Side)";
        public const string Piping1Inch = "Piping 1\"";
        public const string Piping2Inch = "Piping 2\"";
        public const string Piping4Inch = "Piping 4\"";
        public const string Piping6Inch = "Piping 6\"";
        public const string Piping8Inch = "Piping 8\"";
        public const string Piping10Inch =  "Piping 10\"";
        public const string Piping12Inch =  "Piping 12\"";
        public const string Piping16Inch =  "Piping 16\"";
        public const string PipingMoreThan16Inch = "Piping > 16\"";
        public const string PressureVessel= "Pressure Vessel";
        public const string AtmosphericStorageTankFloor = "Atmospheric Storage Tank Floor";

        public const string AtmosphericCorrosion = "Atmospheric Corrosion";
        public const string CUI = "CUI";
        public const string NA = "N/A";
        private static readonly ILogger logger = Log.ForContext<ComponentCategories>();

        static ComponentCategories()
        {
            
        }
        public static decimal CalculateInternalMeasuredCr(decimal furnishedThickness,
            decimal measuredThickness,
            DateTime internalThinningInspectionDate,
            DateTime componentStartDate)
        {
            decimal thickness = furnishedThickness - measuredThickness;
            double dates = (internalThinningInspectionDate - componentStartDate).TotalDays ;
            try
            {
                var val = (thickness / Convert.ToDecimal(dates)* 365000M);
                return val;
            }
            catch (DivideByZeroException e)
            {
                logger.Debug("Error : [CalculateInternalMeasuredCr] divided by zero", e);
                return 0;
            }
            catch (Exception e)
            {
                logger.Debug("Error : ",e);
                throw;
            }
        }
        public static decimal InsulationCalculateExternalMeasuredCr(string insulationCondition, decimal climateFactor)
        {
            decimal insulationconditionscore = 0M, result = 0M;
            MEDropdownlist.InsulationCondition.TryGetValue(insulationCondition, out insulationconditionscore);
            result = insulationconditionscore * climateFactor;
            return result;
        }
        public static decimal PaintingCalculateExternalMeasuredCr(string paintingCondition, decimal climateFactor)
        {
            decimal paintingconditionscore =0M, result =0M;
            MEDropdownlist.PaintingCondition.TryGetValue(paintingCondition, out paintingconditionscore);
            result=paintingconditionscore*climateFactor;
            return result;
        }
        public static decimal GetExternalThiningGoverningMechanismId(string externalThinningGoverningExternalThinningMechanism)
        {
            decimal result = 3M;
            if (externalThinningGoverningExternalThinningMechanism == ComponentCategories.AtmosphericCorrosion)
                result = 1M;
            else if (externalThinningGoverningExternalThinningMechanism == ComponentCategories.CUI)
                result = 2M;
            return result;
        }
        public static string GetExternalThinningGoverningExternalThinningMechanism(bool externalthinning, bool insulation, bool cladding, string materialspec)
        {
            if (materialspec == null)
            {    
                throw new ArgumentNullException($"Parameter {nameof(materialspec)} kosong atau null.");
            }
            if (externalthinning == false)
                return NA;
            else if (materialspec.Equals("CS", StringComparison.OrdinalIgnoreCase))
            {
                if (insulation == false)
                    return AtmosphericCorrosion;
                else
                    return CUI;
            }
            else if (cladding == true)
            {
                if (insulation == false)
                    return AtmosphericCorrosion;
                else
                    return CUI;
            }
            else
            {
                return NA;
            }
        }
        public static decimal DaysToRepair(string componentCategory)
        {
            decimal val =0M;
            switch (componentCategory)
            {
                case ComponentCategories.Column:
                    val = 21;
                    break;
                case ComponentCategories.Filter:
                case ComponentCategories.FinFanCooler:
                    val = 3M;
                    break;
                case ComponentCategories.HeatExchangerShellSide:
                    val=10M;
                    break;
                case ComponentCategories.HeatExchangerTubeSide:
                    val = 0M;
                    break;
                case ComponentCategories.Piping1Inch:
                case ComponentCategories.Piping2Inch:
                    val = 1M;
                    break;
                case ComponentCategories.Piping4Inch:
                    val = 2M;
                    break;
                case ComponentCategories.Piping6Inch:
                case ComponentCategories.Piping8Inch:
                    val = 3M;
                    break;
                case ComponentCategories.Piping10Inch:
                case ComponentCategories.Piping12Inch:
                    val = 4M;
                    break;
                case ComponentCategories.Piping16Inch:
                    val = 5M;
                    break;
                case ComponentCategories.PipingMoreThan16Inch:
                    val = 7M;
                    break;
                case ComponentCategories.PressureVessel:
                    val = 10M;
                    break;
                case ComponentCategories.AtmosphericStorageTankFloor:
                    val = 50M; break;
                default:
                    val = 0;
                    break;
                    //throw new ArgumentNullException($"DaysToRepair salah, Component Category: {componentCategory} tidak ditemukan.");
            }
            return val;

        }

       public static decimal RepairCost(string componentCategory, string materialSpec, decimal diameter)
        {
            decimal val = 0M;
            decimal multiplier = 1M;
            switch (componentCategory)
            {
                case ComponentCategories.Column:
                    val = 100000M;
                    break;
                case ComponentCategories.Filter:
                    val = 10000M;
                    break;
                case ComponentCategories.FinFanCooler:
                case ComponentCategories.HeatExchangerShellSide:
                case ComponentCategories.HeatExchangerTubeSide:
                    val = 60000M;
                    break;
                case ComponentCategories.Piping1Inch:
                    val = 20M;
                    break;
                case ComponentCategories.Piping2Inch:
                    val = 40M;
                    break;
                case ComponentCategories.Piping4Inch:
                    val = 60M;
                    break;
                case ComponentCategories.Piping6Inch:
                    val = 120M;
                    break;
                case ComponentCategories.Piping8Inch:
                    val = 180M;
                    break;
                case ComponentCategories.Piping10Inch:
                    val = 240M;
                    break;
                case ComponentCategories.Piping12Inch:
                    val = 360M;
                    break;
                case ComponentCategories.Piping16Inch:
                    val = 500M;
                    break;
                case ComponentCategories.PipingMoreThan16Inch:
                    val = 700M;
                    break;
                case ComponentCategories.PressureVessel:
                    val = 40000M;
                    break;
                case ComponentCategories.AtmosphericStorageTankFloor:
                    val = 120000m; break;
                default:
                    break;
                    //throw new ArgumentNullException($"DaysToRepair salah, Component Category: {componentCategory} tidak ditemukan.");
            }

            if (materialSpec == MaterialSpec.CS)
                multiplier = 1M;
            else if (materialSpec == MaterialSpec.Alloy825)
            {
                if (diameter > 5M)
                    multiplier = 7M;
                else
                    multiplier = 26M;

            }
            else
                multiplier = 4.8M;

            return  val * multiplier;
        }
    }
}
