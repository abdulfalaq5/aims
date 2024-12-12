using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Mechanical.Models
{
    public class PSVComponent{
        
        [Key]
        public int PSVComponentID { get; set; }

        public int AreaID { get; set; }
        public int? EquipmentId { get; set; }



        [MaxLength(50)]
        public string Area { get; set; }


        [MaxLength(100)]
        public string SiteName { get;set;}
        

        [MaxLength(100)]
        public string FacilityName { get; set; }
        
        
        [MaxLength(100)]
        public string PSVNo{ get; set; }


        [MaxLength(150)]
        public string FuncLoc { get; set; }

        public bool ProtectedEquipment { get; set; }

        [MaxLength(150)]
        public string ProtectedEquipmentAssetID { get; set; }

        [MaxLength(50)]
        public string ConditionIfNoProtectionEquipmentIsAvailable { get; set; }

        [MaxLength(50)]
        public string PSVType { get; set; }

          [MaxLength(50)]
        public string FailToOpen { get; set; }


          [MaxLength(50)]
        public string Leak { get; set; }

        public bool SoftSeatDesign{get;set;}

        [MaxLength(100)]
        public string PSVOverpressureCase{get;set;}

        [MaxLength(100)]
        public string DischargeLocation{get;set;}

        [Display(Name = "Inlet Size (in.)")]
        [Column(TypeName ="decimal(12,3)")]
        public decimal InletSize { get; set; }

        [Display(Name = "Outlet Size (in.)")]
        [Column(TypeName ="decimal(12,3)")]
        public decimal OutletSize { get; set; }

        [Display(Name = "Rated Capacity (mmscfd)")]
        [Column(TypeName ="decimal(12,3)")]
        public decimal RatedCapacity { get; set; }


        #region environment_condition_modifier


        [Column(TypeName ="decimal(12,3)")]
        [Display(Name="Temperature Op (deg. F)")]
        public decimal TemperatureOp{get;set;}

        [Column(TypeName ="decimal(12,3)")]
        [Display(Name="Operating Pressure (psig)")]
        public decimal OperatingPressure{get;set;}

        [Column(TypeName ="decimal(12,3)")]
        [Display(Name="Set Pressure (psig)")]
        public decimal SetPressure{get;set;}

        [Display(Name="Operating Ratio >90% for spring loaded/>95% for pilot?")]
        public bool OperatingRatio{get;set;}

        [Display(Name="Installed Piping Vibration")]
        public bool InstalledPipingVibration{get;set;}


        [Display(Name="Pulsating/Cyclical Service?")]
        public bool PulsatingCyclicalService{get;set;}

        [Display(Name="History Of Excessive Actuation in Service?")]
        public bool HistoryOfExcessiveActuationService{get;set;}

        [Display(Name="History Of Chatter?")]
        public bool HistoryOfChatter{get;set;}

        #endregion

        #region InspectionHistory

        [Display(Name="Installation Date (mm/dd/yyyy)")]
        public DateTime InstallationDate{get;set;}

        [Display(Name="Testing Date (mm/dd/yyyy)")]
        public DateTime TestingDate{get;set;}

        [Display(Name="RBI Date (mm/dd/yyyy)")]
        public DateTime RbiDate{get;set;}

        [Display(Name="Plan Date (mm/dd/yyyy)")]
        public DateTime PlanDate{get;set;}

        [Display(Name="Test Type")]
        [MaxLength(50)]
        public string TestType{get;set;}

        [Display(Name="Inspection Effectiveness")]
        [MaxLength(100)]
        public string InspectionEffectiveness{get;set;}


        [Display(Name="Pressure Test Results")]
        [MaxLength(20)]
        public string PressureTestResults{get;set;}
        

        [Display(Name="Over Pressure (psig)")]
        [Column(TypeName="decimal(12,3)")]
        public decimal Overpressure{get;set;}


        [Display(Name="Leak Test Results")]
        [MaxLength(20)]
        public string LeakTestResults{get;set;}

        public bool Overhauled{get;set;}

        #endregion

        [Column(TypeName ="decimal(12,3)")]
        public decimal POFTarget
        {
            get;
            set;
        }

    }
}
