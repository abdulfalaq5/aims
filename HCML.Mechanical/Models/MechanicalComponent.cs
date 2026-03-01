using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Mechanical.Models
{
    public class MechanicalComponent
    {
        [Key]
        public int StaticComponentID { get; set; }
        public int? AreaID { get; set; }

        [MaxLength(50)]
        public string Area { get; set; }


        [MaxLength(100)]
        public string SiteName { get;set;}
        [MaxLength(100)]
        public string SystemID { get; set; }
        [MaxLength(100)]
        public string FacilityName { get; set; }
        [MaxLength(100)]
        public string CC { get; set; }
        [MaxLength(100)]
        public string PipingTagNo{ get; set; }

        [MaxLength(100)]
        [Display(Name = "Piping ID")]
        public string PipingID { get; set; }

        [MaxLength(100)]
        public string EquipmentName{ get; set; }


        [MaxLength(150)]
        public string FuncLoc { get; set; }

        [MaxLength(100)]
        public string SAPNumber { get; set; }
        
        public int? EquipmentId { get; set; }

        [MaxLength(300)]
        public string Identifier { get; set; }
        [MaxLength(100)]
        public string ComponentType { get; set; }
        [MaxLength(100)]
        public string ComponentCategory { get; set; }
        [MaxLength(100)]
        public string PID { get; set; }
        
        [Column(TypeName ="datetime")]
        public DateTime StartDate { get; set; }

        [Column(TypeName ="datetime")]
        public DateTime? PlanDate { get; set; }

        [Column(TypeName ="datetime")]
        public DateTime? RBIDate { get; set; }

        #region operating

        [Column(TypeName ="decimal(12,3)")]
        public decimal OperatingTemperature { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal OperatingPressure { get; set; }
        #endregion

        #region Design

        [Column(TypeName ="decimal(12,3)")]
        public decimal DesignTemperature { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal DesignPressure { get; set; }

        public bool Insulation { get; set; }
        public bool Cladding { get; set; }
        public bool PWHT { get; set; }




        #endregion
        #region Geometry
        [Column(TypeName ="decimal(12,3)")]
        public decimal Diameter { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal Length { get; set; }


        #endregion
        #region Material
        [MaxLength(100)]
        public string MaterialSpec { get; set; }
        
        [Column(TypeName ="decimal(12,8)")]
        public decimal FurnishedThickness { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal MinimumThickness { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal CorrosionAllowance { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal Hardness { get; set; }
        [MaxLength(100)]
        public string Weld { get; set; }
        #endregion

        #region fluid
        [MaxLength(100)]
        public string FluidName { get; set; }
        [MaxLength(100)]
        public string HMB { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal ClContent { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal pH { get; set; }
        #endregion

        #region MaxInterval
        [Column(TypeName ="decimal(12,3)")]
        public decimal PipingServiceClass { get; set; }
        // [Column(TypeName ="decimal(12,3)")]
        // public decimal MaximumInspectionInterval { get; set; }
        // [MaxLength(100)]
        // public string MaximumInspectionIntervalScope { get; set; }

        #endregion

        #region COF


        [Column(TypeName ="decimal(12,3)")]
        public decimal DaysToRepair { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal? DailyProductionLost { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal RepairCost { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal PopulationDensityFactor
        {
            get;set;
        }

        /// <summary>Consequence Area (m²) — used in People COF calculation: COF_people = people_density x CA x cost</summary>
        [Column(TypeName ="decimal(12,3)")]
        public decimal ConsequenceArea { get; set; }
        #endregion

        #region POF
        #region expected_damage_mechanism
        public bool InternalThinning { get; set; }
        public bool ExternalThinning { get; set; }
        public bool MechanicalFatique { get; set; }
        public bool Cracking { get; set; }



        #endregion
        [MaxLength(100)]
        [Column(TypeName ="decimal(12,3)")]
        public decimal GFF { get; set; }

        #region INTERNAL_THINNING
        [MaxLength(100)]
        [Display(Name = "Internal Thinning Mechanism")]
        public string Internal_Thinning_Mechanism { get; set; }

        [MaxLength(100)]
        [Display(Name = "CR Method")]
        public string Internal_Thinning_CRMethod { get; set; }
        [Display(Name = "Calculated / Estimated CR (mpy)")]
        [Column(TypeName ="decimal(12,3)")]
        public decimal Internal_Thinning_CalculatedCR { get; set; }

        [Display(Name = "Last Inspection Date")]
        [Column(TypeName ="datetime")]
        public DateTime Internal_Thinning_LastInspectionDate { get; set; }

        [Display(Name = "No. Of Inspection")]
        public int Internal_Thinning_NoOfInspection { get; set; }

        [Display(Name = "Inspection Effectiveness")]
        [MaxLength(10)]
        public string Internal_Thinning_InspectionEffectiveness { get; set; }

        [Display(Name = "Measured Thickness")]
        [Column(TypeName ="decimal(12,8)")]
        public decimal Internal_Thinning_MeasuredThickness { get; set; }

        #endregion

        #region EXTERNAL_THINNING
        [MaxLength(100)]
        public string External_Thinning_GoverningExternalThinningMechanism	{get;set;}
        [MaxLength(100)]
        public string External_Thinning_PaintingCondition	{get;set;}
        [Column(TypeName ="decimal(12,3)")]
        public decimal External_Thinning_ClimateFactor	{get;set;}
        [MaxLength(100)]
        public string External_Thinning_CRMethod	{get;set;}
        [MaxLength(100)]
        public string External_Thinning_InsulationCondition	{get;set;}
        [Column(TypeName ="decimal(12,3)")]
        public decimal External_Thinning_MeasuredExternalCR	{get;set;}
        [Column(TypeName ="decimal(12,3)")]
        public decimal External_Thinning_EstimatedExternalCR	{get;set;}


        public int External_Thinning_NoofInspection	{get;set;}
        [MaxLength(100)]
        public string External_Thinning_InspectionEffectiveness{get;set;}

        #endregion

        #region CRACKING
        //[Column(TypeName ="decimal(12,3)")]
        public int  Cracking_NoofInspection	{get;set;}
        [MaxLength(100)]
        public string   Cracking_InspectionEffectiveness	{get;set;}
        
        [Column(TypeName ="datetime")]
        public DateTime? Cracking_LastInspectionDate{get;set;}

        #endregion
        #region FATIQUE
        [MaxLength(100)]
        public string    PipeSupportQuality{get;set;}

        #endregion
        #region HSE_COF
        [MaxLength(100)]
        public string HSE_COF_FluidCategory_Flammability {get;set;}
        [MaxLength(100)]
        public string HSE_COF_FluidCategory_Toxicity {get;set;}

        #endregion
        #region ECONOMIC_COF





        #endregion
        [Column(TypeName ="decimal(12,3)")]
        public decimal VolumeofEquipment	{get;set;}
        [Column(TypeName ="decimal(12,3)")]
        public decimal InventoryMass{get;set;}

        #endregion

        public ICollection<MechanicalComponentInspection> Inspections { get; set; }
        public bool MaxInspectionIntervalActivation { get; set; }

        [MaxLength(50)]
        public string RiskRankingRbiDate { get; set; }

        [MaxLength(50)]
        public string RiskRankingPlanDateWithInspection { get; set; }

        [MaxLength(50)]
        public string RiskRankingPlanDate { get; set; }

        #region MinInspectionEffectivenessRecommendation

        [Display(Name = "Min. Internal Thinning No. Of Inspection")]
        public int Internal_Thinning_Min_NoOfInspection { get; set; }
        
        [Display(Name = "Min. Internal Thinning Inspection Effectiveness")]
        [MaxLength(10)]
        public string Internal_Thinning_Min_InspectionEffectiveness { get; set; }
        
        [Display(Name = "Min. External Thinning No. Of Inspection")]
        public int External_Thinning_Min_NoOfInspection { get; set; }
        
        [Display(Name = "Min. Internal Thinning Inspection Effectiveness")]
        [MaxLength(10)]
        public string External_Thinning_Min_InspectionEffectiveness { get; set; }

        [Display(Name = "Min. Cracking Thinning No. Of Inspection")]
        public int Cracking_Min_NoOfInspection { get; set; }
        
        [Display(Name = "Min. Internal Thinning Inspection Effectiveness")]
        [MaxLength(10)]
        public string Cracking_Min_InspectionEffectiveness { get; set; }


        [Display(Name = "FSS Summary")]
        [MaxLength(50)]
        public string FSS_Summary { get; set; }

        #endregion
    }

   
}
