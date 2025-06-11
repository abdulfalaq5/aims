using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Mechanical.Models
{
    public class ComponentCof
    {
        [Key]
        public int ComponentCofID { get; set; }
        public MechanicalComponent StaticComponent { get; set; }
        [MaxLength(200)]
        public string FluidCategoryFlamability { get; set; }

        [MaxLength(200)]
        public string FluidCategoryToxicity { get; set; }

        [Column(TypeName ="decimal(12,3)")]
        public decimal DaysToRepair { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal DailyProductionLost { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal RepairCost { get; set; }

    }
}
