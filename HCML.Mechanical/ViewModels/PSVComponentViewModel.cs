using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.Constant;
using HCML.Mechanical.Constants;
using HCML.Mechanical.Models;
using HCML.Proto;
using MathNet.Numerics.Distributions;
using Serilog;

namespace HCML.Mechanical.ViewModels
{
    public class PSVComponentViewModel
    {

        public PSVComponentViewModel()
        {
            logger = Log.ForContext<PSVComponentViewModel>();
        }
        [Key]
        public int PSVComponentID { get; set; }

        public int AreaID { get; set; }


        [MaxLength(50)]
        [Required]
        public string Area { get; set; }


        [MaxLength(100)]
        [Display(Name = "Site Name")]
        public string SiteName { get; set; }


        [MaxLength(100)]
        [Required]
        [Display(Name = "Facility Name")]
        public string FacilityName { get; set; }


        [MaxLength(100)]
        [Required]
        [Display(Name = "PSV No")]
        public string PSVNo { get; set; }


        [MaxLength(150)]
        [Required]
        [Display(Name = "Func. Location")]
        public string FuncLoc { get; set; }

        public int? EquipmentId { get; set; }

        [Display(Name = "Protected Equipment")]
        public bool ProtectedEquipment { get; set; }

        [MaxLength(150)]
        [Required]
        [Display(Name = "Protected Equipment (Asset ID)")]
        public string ProtectedEquipmentAssetID { get; set; }

        [MaxLength(50)]
        [Display(Name = "Condition If No Protection Equipment Is Available")]
        public string ConditionIfNoProtectionEquipmentIsAvailable { get; set; }

        [MaxLength(50)]
        [Display(Name = "PSV Type")]
        public string PSVType { get; set; }

        [MaxLength(50)]
        [Display(Name = "Fail to Open")]
        public string FailToOpen { get; set; }


        [MaxLength(50)]
        public string Leak { get; set; }

        [Display(Name = "Soft seat (O-ring) design")]
        public bool SoftSeatDesign { get; set; }

        [MaxLength(100)]
        [Display(Name = "PSV Overpressure Case")]
        public string PSVOverpressureCase { get; set; }

        [MaxLength(100)]
        [Display(Name = "Discharge Location")]
        public string DischargeLocation { get; set; }

        [Display(Name = "Inlet Size (in.)")]
        public decimal InletSize { get; set; }

        [Display(Name = "Outlet Size (in.)")]
        public decimal OutletSize { get; set; }

        [Display(Name = "Rated Capacity (mmscfd)")]
        public decimal RatedCapacity { get; set; }

        #region environment_condition_modifier


        [Display(Name = "Temperature Op (deg. F)")]
        public decimal TemperatureOp { get; set; }

        [Display(Name = "Operating Pressure (psig)")]
        public decimal OperatingPressure { get; set; }


        [Display(Name = "Set Pressure (psig)")]
        public decimal SetPressure { get; set; }

        [Display(Name = "Operating Ratio >90% for spring loaded/>95% for pilot?")]
        public bool OperatingRatio { get; set; }

        [Display(Name = "Installed Piping Vibration")]
        public bool InstalledPipingVibration { get; set; }


        [Display(Name = "Pulsating/Cyclical Service?")]
        public bool PulsatingCyclicalService { get; set; }

        [Display(Name = "History Of Excessive Actuation in Service?")]
        public bool HistoryOfExcessiveActuationService { get; set; }

        [Display(Name = "History Of Chatter?")]
        public bool HistoryOfChatter { get; set; }

        #endregion

        #region InspectionHistory

        [Display(Name = "Installation Date (mm/dd/yyyy)")]
        // [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime? InstallationDate { get; set; }

        [Display(Name = "Testing Date (mm/dd/yyyy)")]
        // [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime? TestingDate { get; set; }

        [Display(Name = "RBI Date (mm/dd/yyyy)")]
        // [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime? RbiDate { get; set; }

        [Display(Name = "Plan Date (mm/dd/yyyy)")]
        // [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}", ApplyFormatInEditMode = true)]
        [Required]
        public DateTime? PlanDate { get; set; }

        [Display(Name = "Test Type")]
        [MaxLength(50)]
        public string TestType { get; set; }

        [Display(Name = "Inspection Effectiveness")]
        [MaxLength(100)]
        public string InspectionEffectiveness { get; set; }


        [Display(Name = "Pressure Test Results")]
        [MaxLength(20)]
        public string PressureTestResults { get; set; }


        [Display(Name = "Over Pressure (psig)")]
        public decimal Overpressure { get; set; }


        [Display(Name = "Leak Test Results")]
        [MaxLength(20)]
        public string LeakTestResults { get; set; }

        public bool Overhauled { get; set; }

        #endregion
        public IPsvCalculation Calculation { get; set; }
        public void SetCalculation(IPsvCalculation calculation){
            Calculation= calculation;
        }
        

       

        private readonly ILogger logger;

        
    }

    public class ActivePsvComponentViewModel
    {
        [Key]
        public int PSVComponentID { get; set; }

        public int AreaID { get; set; }


        [MaxLength(50)]
        [Required]
        public string Area { get; set; }


        [MaxLength(100)]
        [Display(Name = "Site Name")]
        public string SiteName { get; set; }


        [MaxLength(100)]
        [Required]
        [Display(Name = "Facility Name")]
        public string FacilityName { get; set; }


        [MaxLength(100)]
        [Required]
        [Display(Name = "PSV No")]
        public string PSVNo { get; set; }


        [MaxLength(150)]
        [Required]
        [Display(Name = "Func. Location")]
        public string FuncLoc { get; set; }

        public int? EquipmentId { get; set; }
    }
}
