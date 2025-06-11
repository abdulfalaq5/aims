using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Mechanical.Models
{
    public class ComponentPof
    {
        [Key]
        public int ID { get; set; }

        public MechanicalComponent StaticComponent { get; set; }
        #region expected_damage_mechanism
        public bool InternalThinning { get; set; }
        public bool ExternalThinning { get; set; }
        public bool MechanicalFatique { get; set; }
        public bool Cracking { get; set; }



        #endregion

        [Column(TypeName ="decimal(12,3)")]
        public decimal GFF { get; set; }
        #region INTERNAL_THINNING																	


        [MaxLength(100)]
        [Display(Name = "Internal Thinning Mechanism")]
        public string InternalThinningMechanism { get; set; }

        [MaxLength(100)]
        [Display(Name = "CR Method")]
        public string CRMethod { get; set; }
        [Display(Name = "Calculated / Estimated CR (mpy)")]
        [Column(TypeName ="decimal(12,3)")]
        public decimal CalculatedCR { get; set; }

        [Display(Name = "Last Inspection Date")]
        public DateTime LastInspectionDate { get; set; }

        public int NoOfInspection { get; set; }

        [MaxLength(10)]
        public string InspectionEffectiveness { get; set; }

        #endregion
        
    }
}
