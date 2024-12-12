using st=HCML.Structure.Models;
using HCML.Utility;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using HCML.Structure.Impacts;

namespace HCML.Structure.ViewModels
{
    public class ConsequenceOfFailureViewModel
    {
        public bool IsEdit { get; set; }

        public int PlatformId { get; set; }
        public string PlatformName { get; set; }
        /// Health
        // [MaxLength(250)]
        // [Required]
        // public string HealthImpact { get; set; }
        // [MaxLength(550)]
        // [Required]
        // public string HealthImpactDescription { get; set; }

        /// Life Safety
        // public int NumOfWorkforceAffected { get; set; }
        // public int NumOfPublicAffected { get; set; }

        [Required]
        public int NumOfPeopleOnBoard { get; set; }
        
        public string NumOfPeopleOnBoardDescription { get; set; }


        // [MaxLength(250)]
        // //[Required]
        // public string SafetyImpact { get; set; }
        // [MaxLength(550)]
        // //[Required]
        // public string SafetyImpactDescription { get; set; }

        /// Environment
        //public double OilProduction { get; set; }
        public decimal OilProduction { get; set; }
        public decimal GasProduction { get; set; }
        public decimal GasProductionBOE { get { return ConversionUtility.MMSCFD_TO_BOE(GasProduction); } }

        public decimal SpillPeriod { get; set; }
        public decimal TotalOilSpill { get { return OilProduction * SpillPeriod; } }
        [MaxLength(250)]
        public string EnvironmentalImpact { get; set; }
        [MaxLength(250)]
        public string EnvironmentalDescription { get; set; }

        
        /// Asset
        public ICollection<st.PlatformDependency> PlatformDependencies { get; set; }

        public decimal TotalProduction { get { return OilProduction + ConversionUtility.MMSCFD_TO_BOE( GasProduction); } }
        [Display(Name ="Total production incl' dependancy (BOE per day)")]
        public decimal TotalProductionNDependencies { get; set; }

        public decimal TotalProductionLoss
        {
            get; set;
        }
        public decimal TotalFacility { get; set; }
        public decimal TotalFacilityLoss { get; set; }
        //public decimal TotalFinancialLoss { get; set; }

        [Display(Name = "Original Weight of platform (kips)")]
        public decimal OriginalPlatformWeight { get; set; }
        [Display(Name = "Original Weight of platform (MT)")]
        public decimal OriginalPlatformWeightMT
        {
            get
            {
                return ConversionUtility.Kips_TO_MT(OriginalPlatformWeight);
            }
        }

        [MaxLength(250)]
        public string FinancialLossImpact { get; set; }
        [MaxLength(250)]
        public string ProductionLossImpact { get; set; }

        [Display(Name = "Replacement period (Day)")]
        public int ReplacementPeriod { get; set; }

        [MaxLength(250)]
        [Required]
        [Display(Name = "Business Reputation Impact")]
        public string BusinessReputationImpact { get; set; }
        [MaxLength(550)]
        [Display(Name = "Description")]
        public string BusinessReputationImpactDescription { get; set; }



        // public static SelectList HealthImpactOptions
        // {
        //     get
        //     {
        //         var opts = new SelectList(HealthImpacts.GetHealthImpacts);
        //         return opts;
        //     }
        // }

        // public static SelectList SafetyImpactOptions
        // {
        //     get
        //     {
        //         var opts = new SelectList(SafetyImpacts.GetSafetyImpacts);
        //         return opts;
        //     }
        // }
        [MaxLength(550)]
        [Display(Name = "Consequence Remarks")]
        public string ConsequenceRemarks { get; set; }

        // public static SelectList FacilityLossImpactOptions
        // {
        //     get
        //     {
        //         var opts = new SelectList(FacilityLossImpacts.GetFasilityLossImpacts);
        //         return opts;
        //     }
        // }



    }


}