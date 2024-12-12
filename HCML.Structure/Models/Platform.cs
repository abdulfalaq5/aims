using HCML.Utility;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class Platform
    {
        public int PlatformId { get; set; }

        [MaxLength(200)]
        public string Name { get; set; }
        
        public int? EquipmentId { get; set; }

        // Option
        [MaxLength(350)]
        public string PlatformType { get; set; }

        // Option
        [MaxLength(350)]
        public string PlatformFunction { get; set; }

        public int YearBuild { get; set; }
        public int YearOperation { get; set; }
        public int AreaId { get; set; }
        [MaxLength(150)]
        public string Coordinate { get; set; }
        public int DesignLife { get; set; }
        public int ServiceLife { get; set; }
        public int YearRequalification { get; set; }
        public int ServiceLifeExtension { get; set; }
        public int NextRequalification { get; set; }
        // Option
        [MaxLength(250)]
        public string BracingCombination { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal LowestDeckElevation { get; set; }
        public int NoOfLegs { get; set; }
        public int NoPiles { get; set; }
        // Option
        [MaxLength(250)]
        public string GroutedPiles { get; set; }
        //public decimal SeismicZone { get; set; }
        [Column(TypeName = "decimal(12,3)")]
        public decimal OilProduction { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal GasProduction { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal GasLift { get; set; }

        // Option
        [MaxLength(250)]
        public string CathodicProtection { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal SubStructreWeight { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TopsideWeight { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal EquipmentWeight { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal PileWeight { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal ScourDepth { get; set; }

        [MaxLength(1000)]
        public string ImageUrl { get; set; }


        // TODO : add platform general datas

        public ICollection<DesignWaterDepth> WaterDepth { get; set; }
        public ICollection<DesignWaveRecord> WaveRecord { get; set; }
        public ICollection<DesignWindRecord> WindRecord { get; set; }
        public ICollection<DesignSeismicData> SeismicData { get; set; }
        public ICollection<CurrentData> CurrentData { get; set; }
        // public ICollection<PileCapacityData> PileCapacityData { get; set; }
         public ICollection<CorrosionAllowanceData> CorrosionAllowanceData { get; set; }
        public ICollection<InspectionData> InspectionDatas { get; set; }
        public ICollection<MarineGrowthData> MarineGrowthDatas { get; set; }
        
        [Column(TypeName ="TEXT")]
        [MaxLength(350)]
        public string ScourDepthRemarks { get; set; }
        
        [Column(TypeName ="TEXT")]
        [MaxLength(550)]
        public string OverviewRemarks { get; set; }
        
        [Column(TypeName ="TEXT")]
        [MaxLength(550)]
        public string ConsequenceRemarks { get; set; }
        
        [Column(TypeName ="TEXT")]
        [MaxLength(550)]
        public string ReportFilesRemarks { get; set; }
        
        [Column(TypeName ="TEXT")]
        [MaxLength(550)]
        public string DesignRemarks { get; set; }

        #region structureanalysis
        public ICollection<PileCapacityAnalysis> PileCapacityAnalysis { get; set; } = new List<PileCapacityAnalysis>();
        public ICollection<WaveInDeck> WaveInDeck { get; set; }= new List<WaveInDeck>();
        public ICollection<FatiqueLifeAnalysis> FatiqueLifeAnalysis { get; set; }= new List<FatiqueLifeAnalysis>();
        public ICollection<PlatformWeightChange> PlatformWeightChange { get; set; }= new List<PlatformWeightChange>();
        
        [Column(TypeName ="TEXT")]
        [MaxLength(450)]
        public string StructureAnalysisRemarks { get; set; }
        #endregion

        #region consequences_of_failure
        /// Health
        // [MaxLength(250)]
        // public string HealthImpact { get; set; }
        // [MaxLength(550)]
        // public string HealthImpactDescription { get; set; }

        // /// Life Safety
        // public int NumOfWorkforceAffected { get; set; }
        // public int NumOfPublicAffected { get; set; }
        
        // people cof
        public int NumOfPeopleOnBoard { get; set; }

        [MaxLength(350)]
        public string NumOfPeopleOnBoardDescription { get; set; }


        // [MaxLength(250)]
        // public string SafetyImpact { get; set; }
        // [MaxLength(550)]
        // public string SafetyImpactDescription { get; set; }

        /// Environment
        //public double OilProduction { get; set; }
        [Column(TypeName = "decimal(12,3)")]
        public decimal SpillPeriod { get; set; }

        [Column(TypeName = "decimal(12,3)")]
        public decimal TotalOilSpill { get; set; }
        [MaxLength(250)]
        public string EnvironmentalImpact { get; set; }

        [MaxLength(550)]
        public string EnvironmentalDescription { get; set; }


        /// Asset
        public ICollection<PlatformDependency> PlatformDependencies { get; set; } = new List<PlatformDependency>();


        [Column(TypeName = "decimal(25,3)")]
        public decimal TotalProduction { get; set; }

        [Column(TypeName = "decimal(25,3)")]
        public decimal TotalProductionLoss { get; set; }

        [Column(TypeName = "decimal(25,3)")]
        public decimal TotalFacility { get; set; }

        [Column(TypeName = "decimal(25,3)")]
        public decimal TotalFacilityLoss { get; set; }

        //[Column(TypeName = "decimal(12,3)")]
        //public decimal TotalFinancialLoss { get; set; }

        //[MaxLength(250)]
        //public string FinancialLossImpact { get; set; }

        [MaxLength(150)]
        public string FuncLoc { get; set; }

        [MaxLength(250)]
        public string ProductionLossImpact { get; set; }


        public int ReplacementPeriod { get; set; }

        [MaxLength(250)]
        public string BusinessReputationImpact { get; set; }
        [MaxLength(550)]
        public string BusinessReputationImpactDescription { get; set; }
        #endregion

        public ICollection<AssesmentData> AssesmentData { get; set; }
        public ICollection<ReportFile> ReportFiles { get; set; }
        public ICollection<AnomalyRegister> AnomalyRegisters { get; set; }
        public ICollection<Crane> Cranes { get; set; }

        public decimal GetOriginalWeight()
        {
            var OriginalPlatformWeight = TopsideWeight + SubStructreWeight + PileWeight + EquipmentWeight;
            return OriginalPlatformWeight;
        }
        public decimal GetOriginalWeightMT()
        {
            var OriginalPlatformWeight = GetOriginalWeight();
            var OriginalPlatformWeightMT = ConversionUtility.Kips_TO_MT(OriginalPlatformWeight);
            return OriginalPlatformWeightMT;
        }
    }

}