using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Reflection.Metadata;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using Serilog;

namespace HCML.Mechanical.ViewModels
{
    public class ComponentPofViewModel
    {
        private CalculatePof _pofCalculation;
        public ComponentPofViewModel(MechanicalComponentViewModel model)
        {
            ResetViewModel(model);
            // pofCalculation = new CalculatePof();
        }
        private readonly ILogger logger;
        public ComponentPofViewModel()
        {
            logger = Log.ForContext<ComponentPofViewModel>();
        }
        [Key]
        public int ID { get; set; }
        [Required]
        public int StaticComponentID { get; set; }

        //public MechanicalComponentViewModel StaticComponent { get; set; }
        #region expected_damage_mechanism
        public bool InternalThinning { get; set; }
        public bool ExternalThinning { get; set; }
        public bool MechanicalFatique { get; set; }
        public bool Cracking { get; set; }
        #endregion

        private void ResetViewModel(MechanicalComponentViewModel model)
        {
            ComponentViewModel = model;
            _pofCalculation = new CalculatePof(model);
        }

        [Display(Name = "Generic Failure Frequency")]
        public decimal GFF { get; set; }

        public void SetComponentViewModel(MechanicalComponentViewModel model) { ResetViewModel(model); }

        public MechanicalComponentViewModel ComponentViewModel { get; private set; }

        [Display(Name = "Component Age")]
        public string ComponentAge
        {
            get
            {
                if (ComponentViewModel == null)
                    return "0";
                else if (ComponentViewModel.RBIDate.HasValue)
                {
                    double age = (ComponentViewModel.RBIDate.Value - ComponentViewModel.StartDate).TotalDays / 365;
                    return age.ToString("#.##", CultureInfo.CreateSpecificCulture("en-US"));
                }
                else
                {
                    return "0";
                }
            }
        }

        [Display(Name = "Generic Failure Frequency")]
        public decimal GeneralFailureFrequency
        {
            get
            {
                if (ComponentViewModel == null)
                    return 0M;
                return CalculatePof.GenericFailureFrequency(ComponentViewModel.ComponentCategory);
            }
        }

        #region INTERNAL_THINNING

        [MaxLength(100)]
        [Display(Name = "Internal Thinning Mechanism")]
        public string Internal_Thinning_Mechanism { get; set; }

        [MaxLength(100)]
        [Display(Name = "CR Method")]
        public string Internal_Thinning_CRMethod { get; set; }

        [Display(Name = "Calculated / Estimated CR (mpy)")]
        public decimal Internal_Thinning_CalculatedCR { get; set; }

        [Display(Name = "Last Inspection Date")]
        public DateTime Internal_Thinning_LastInspectionDate { get; set; }

        [Display(Name = "No. Of Inspection")]
        public int Internal_Thinning_NoOfInspection { get; set; }

        [Display(Name = "Inspection Effectiveness")]
        [MaxLength(10)]
        public string Internal_Thinning_InspectionEffectiveness { get; set; }

        [Display(Name = "Measured Thickness")]
        [DisplayFormat(DataFormatString = "{0:N2}")]
        public decimal Internal_Thinning_MeasuredThickness { get; set; }

        
        // [Display(Name = "Minimum Internal Thinning Inspection Recommendation")]
        [Display(Name = "Min. No. Of Inspection")]
        public int Internal_Thinning_Min_NoOfInspection { get; set; }
        
        [Display(Name = "Min. Inspection Effectiveness")]
        public string Internal_Thinning_Min_InspectionEffectiveness { get; set; }
        #endregion

        #region EXTERNAL_THINNING

        [MaxLength(100)]
        [Display(Name = "Governing External Thinning Mechanism")]
        public string External_Thinning_GoverningExternalThinningMechanism
        {
            get
            {
                try
                {

                    if (ComponentViewModel == null)
                        return "";
                    return ComponentCategories.GetExternalThinningGoverningExternalThinningMechanism(ComponentViewModel.ExternalThinning, ComponentViewModel.Insulation, ComponentViewModel.Cladding, ComponentViewModel.MaterialSpec);
                }
                catch (Exception e)
                {
                    logger.Error("Error :", e);
                }
                return string.Empty;
            }
        }

        //private string GetExternalThinningGoverningExternalThinningMechanism(bool externalthinning,bool insulation,bool cladding,string materialspec)
        //{
        //    if(materialspec==null)
        //        throw new ArgumentNullException($"Parameter {nameof(materialspec)} kosong atau null.");
        //    if (externalthinning == false)
        //        return "N/A";
        //    else if (materialspec.Equals("CS", StringComparison.OrdinalIgnoreCase))
        //    {
        //        if (insulation == false)
        //            return "Atmospheric Corrosion";
        //        else
        //            return "CUI";
        //    }
        //    else if (cladding == true)
        //    {
        //        if (insulation == false)
        //            return "Atmospheric Corrosion";
        //        else
        //            return "CUI";
        //    }
        //    else
        //    {
        //        return "N/A";
        //    }
        //}

        [Display(Name = "Painting Condition")]
        [MaxLength(100)]
        public string External_Thinning_PaintingCondition { get; set; }

        [Display(Name = "Climate Factor")]
        public decimal External_Thinning_ClimateFactor { get; set; }
        [MaxLength(100)]
        [Display(Name = "CR Method")]
        public string External_Thinning_CRMethod { get; set; }
        [Display(Name = "Insulation Condition")]
        [MaxLength(100)]
        public string External_Thinning_InsulationCondition { get; set; }

        [Display(Name = "Measured External CR")]
        public decimal External_Thinning_MeasuredExternalCR { get; set; }

        [Display(Name = "Estimated External CR")]
        public decimal External_Thinning_EstimatedExternalCR { get; set; }

        [Display(Name = "No Of Inspection")]
        public decimal External_Thinning_NoofInspection { get; set; }

        [Display(Name = "Inspection Effectiveness")]
        [MaxLength(100)]
        public string External_Thinning_InspectionEffectiveness { get; set; }

        [Display(Name = "Min. No. Of Inspection")]
        public int External_Thinning_Min_NoOfInspection { get; set; }
        
        [Display(Name = "Min. Inspection Effectiveness")]
        public string External_Thinning_Min_InspectionEffectiveness { get; set; }
        #endregion


        #region CRACKING
        [Display(Name = "No Of Inspection")]
        public int Cracking_NoofInspection { get; set; }
        [MaxLength(100)]
        [Display(Name = "Inspection Effectiveness")]
        public string Cracking_InspectionEffectiveness { get; set; }
        [Display(Name = "Last Inspection Date")]
        public DateTime Cracking_LastInspectionDate { get; set; }
        
        [Display(Name = "Min. No. Of Inspection")]
        public int Cracking_Min_NoOfInspection { get; set; }
        
        [Display(Name = "Min. Inspection Effectiveness")]
        public string Cracking_Min_InspectionEffectiveness { get; set; }
        
        #endregion
        #region FATIQUE
        [MaxLength(100)]
        [Display(Name = "Pipe Support Quality")]
        public string PipeSupportQuality { get; set; }

        #endregion
    }
}
