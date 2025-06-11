using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HCML.Proto.Base;

namespace HCML.Structure.Models
{
    public class Crane{
        [Key]
        public int ID { get; set; }
        [MaxLength(100)]
        public string ItemNo{get;set;}
            
        [MaxLength(100)]
        public string SerialNo{get;set;}

        [Display(Name = "Platform  ")]
        public int? PlatformId { get; set; }

        public Platform Platform { get; set; }

        [MaxLength(150)]
        public string FuncLoc { get; set; }
        
        public int? EquipmentId { get; set; }

        [MaxLength(100)]
        public string ModelNo{get;set;}
                        
        [MaxLength(200)]
        public string UnitType{get;set;}
        [Column(TypeName = ("decimal(12,3)"))]
        public decimal BoomLength { get; set; }
        [MaxLength(250)]
        public string Manufacturer{get;set;}
                        
        public int YearBuilt { get; set; }
        public int LastInspectionYear{ get; set; }


        public int OperatedSince { get; set; }
                        
        [MaxLength(250)]
        public string EngineManufacturer{get;set;}
        [MaxLength(250)]
        public string EngineNumber{get;set;}
                        
        [MaxLength(450)]
        public string Location{get;set;}
                        
        [MaxLength(250)]
        public string TypeOfInstallation{get;set;}
                        
        public bool HazardousInventory { get; set; }
                        
        [MaxLength(450)]
        public string EnvironmentalData{get;set;}

        #region wind_speed

        [Column(TypeName = "decimal(12,3)")]
        public decimal WindSpeedManufacturerDesign { get; set; }
        [Column(TypeName = "decimal(12,3)")]
        public decimal? WindSpeedReratedDesign { get; set; }
        [Column(TypeName = "decimal(12,3)")]
        public decimal WindSpeedActualSiteData { get; set; }

        #endregion

        #region significant_wave_height

        [Column(TypeName = "decimal(12,3)")]
        public decimal WaveHeightManufacturerDesign { get; set; }
        [Column(TypeName = "decimal(12,3)")]
        public decimal? WaveHeightReratedDesign { get; set; }
        [Column(TypeName = "decimal(12,3)")]
        public decimal WaveHeightActualSiteData { get; set; }
                        

        #endregion

        #region offboard

        [MaxLength(450)]
        public string OffBoardDynamicFactor { get; set; }
        [Column(TypeName = "decimal(12,3)")]
        public decimal MinOffboard { get; set; }
        [Column(TypeName = "decimal(12,3)")]
        public decimal MaxOffboard { get; set; }

        #endregion
        [Column(TypeName = "decimal(12,3)")]
        public decimal CraneWeight { get; set; }
                        
        [Column(TypeName = "decimal(12,3)")]
        public decimal CalculatedFatiqueDamage { get; set; }
                        
        [Column(TypeName = "decimal(12,3)")]
        public decimal PeakGroundAccelaration { get; set; }

        #region crane_critical_component_inspection

        public virtual ICollection<CraneCriticalComponentInspection> CriticalComponentInspections { get; set; }
        public virtual  ICollection<CraneReportFile> ReportFiles { get; set; }

        public virtual ICollection<CraneRbiResult> CraneRbiResults { get; set; }

        #endregion
        [MaxLength(250)]
        public string CraneCapacity { get; set; }
        public bool UseAsPersonalTransfer { get; set; }
        [Column(TypeName = "decimal(12,3)")]
        public decimal Price { get; set; }


        #region cof
        [MaxLength(150)]
        public string PeopleDesc { get; set; }
        [MaxLength(150)]
        public string AssetProductionDesc { get; set; }
        [MaxLength(150)]
        public string EnvironmentDesc { get; set; }
        [MaxLength(150)]
        public string ReputationDesc { get; set; }

        #endregion



                        
                        
    }
    
    public class CraneCriticalComponentInspection
    {
        [Key] public int ID { get; set; }
        
        public int CraneId { get; set; }
        public virtual Crane Crane { get; set; }
        
        [MaxLength(150)] public string ComponentName { get; set; }
        
        [MaxLength(250)]
        public string WallThickness { get; set; }
        
        [MaxLength(250)]
        public string Condition { get; set; }
        
        [MaxLength(250)]
        public string Note { get; set; }


    }
    
    public class CraneReportFile
    {

        public int ID { get; set; }
        
        [MaxLength(350)]
        [Required]
        public string Title { get; set; }

        public int Year { get; set; }

        [MaxLength(250)]
        [Required]
        public string ReportCategory { get; set; }

        [MaxLength(500)]
        [Required]
        public string DownloadUrl { get; set; }

        public int CraneId { get; set; }
        
        public virtual Crane Crane { get; set; }


    }

    public class CraneMethodology : IAudited
    {
        [Key]
        public int ID { get; set; }
        
        [MaxLength(300)]
        public string Name { get; set; }
        
        public int SafeWorkingLoad { get; set; }
        public int DynamicCoeficient { get; set; }
        public int EnvironmentalData { get; set; }
        
        public int FatiqueDamage { get; set; }
        public int WallThickness { get; set; }
        public int CriticalComponent { get; set; }
        
        public int SeismicZone { get; set; }
        public int TypeOfInstallation { get; set; }
        public int HazardousInventory { get; set; }

        public virtual  List<CraneMethodologyScore> CraneMethodologyScore { get; set; }
        //public virtual  List<CraneRbiResult> RbiResults { get; set; }

        public virtual List<CraneRbiRun> RbiRuns { get;set;}

        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }
    }
    
    public class CraneMethodologyScore
    {
        [Key] public int ID { get; set; }
        
        [Column(TypeName = "decimal(12,3)")]
        public decimal? Upper { get; set; }
        
        [Column(TypeName = "decimal(12,3)")]
        public decimal? Lower { get; set; }
        public int Bin { get; set; }

        [MaxLength(350)]
        public string Description { get; set; } 
        [MaxLength(5)]
        public string BinLetter { get; set; }

        [MaxLength(100)]
        public string AssesmentType { get; set; }
        
        public int CraneMethodologyId { get; set; }
        public virtual CraneMethodology CraneMethodology { get; set; }
    }

    public class CraneRbiRun
    {
        [Key]
        public int ID { get; set; }
        [MaxLength(250)]
        public string Title { get; set; }
        public int CraneMethodologyID { get; set; }      

        public virtual CraneMethodology Methodology { get; set; }
        public virtual ICollection<CraneRbiResult> CraneRbiResults { get; set; }

        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
    }

    public class CraneRbiResult
    {
        [Key] 
        public int ID { get; set; }

        public int CraneRbiRunID { get; set; }

        public virtual CraneRbiRun CraneRbiRun { get; set; }

        public int CraneID { get; set; }
        public virtual Crane Crane { get; set; }

        public int SafeWorkingLoad { get; set; }
        public int DynamicCoeficient { get; set; }
        public int EnvironmentalData { get; set; }
        
        public int FatiqueDamage { get; set; }
        public int WallThickness { get; set; }
        public int CriticalComponent { get; set; }
        
        public int SeismicZone { get; set; }
        public int TypeOfInstallation { get; set; }
        public int HazardousInventory { get; set; }

        [MaxLength(100)]
        public string PeopleDesc { get; set; }
        [MaxLength(10)]
        public string PeopleCategory { get; set; }
        
        [MaxLength(100)]
        public string AssetDesc { get; set; }
        [MaxLength(10)]
        public string AssetCategory { get; set; }
        
        [MaxLength(100)]
        public string EnvironmentDesc { get; set; }
        [MaxLength(10)]
        public string EnvironmentCategory { get; set; }
        
        [MaxLength(100)]
        public string ReputationDesc { get; set; }
        [MaxLength(10)]
        public string ReputationCategory { get; set; }


        #region score_result
        public int ScoreLofBin { get; set; }

        [MaxLength(350)]
        public string ScoreLofDescription { get; set; }

        [MaxLength(5)]
        public string ScoreCofBinLetter { get; set; }
        [MaxLength(350)]
        public string ScoreCofDescription
        {
            get; set;
        }
        #endregion
        public int LastInspectionYear { get; set; }

        public bool IsActive{get;set;}

        public ICollection<CraneRbiResultInspectionDetails> CraneRbiResultInspectionDetails { get;set;}

    }

    public sealed class CraneRbiResultInspectionDetails
    {
        public int ID { get; set; }
        public string InspectionLevel { get; set; }

        public int CraneRbiResultID { get;set;}
        public CraneRbiResult CraneRbiResult { get; set; }

        public string InspectionInterval { get;set;}

    }
}