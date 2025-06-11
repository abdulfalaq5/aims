using System.ComponentModel.DataAnnotations;

namespace HCML.Mechanical.ViewModels
{
    public class MechanicalComponentCreateViewModel
    {
        [Key]
        public int StaticComponentID { get; set; }

        [Display(Name = "Field")]
        [Required]
        public int? AreaID { get; set; }


        [MaxLength(100)]
        [Display(Name = "Site")]
        public string SiteName { get; set; }

        [MaxLength(50)]
        [Display(Name = "Area")]
        public string Area { get; set; }


        [MaxLength(100)]
        [Required]
        [Display(Name = "System ID")]
        public string SystemID { get; set; }

        [MaxLength(100)]
        [Display(Name = "Facility")]
        public string FacilityName { get; set; }

        [Display(Name = "Corrosion Circuit")]
        [MaxLength(100)] public string CC { get; set; }

        [MaxLength(100)]
        [Required]
        [Display(Name = "Piping Tag No")]
        public string PipingTagNo { get; set; }

        [MaxLength(100)]
        [Required]
        [Display(Name = "Piping ID")]
        public string PipingID { get;set;}

        [MaxLength(100)]
        [Display(Name = "Name (for Equipment)")]
        public string EquipmentName { get; set; }

        [MaxLength(150)]
        [Required]
        [Display(Name="Functional Location")]
        public string FuncLoc { get; set; }

        [MaxLength(100)]
        public string SAPNumber { get;set;}

        public int? EquipmentId { get; set; }

        [MaxLength(300)]
        [Display(Name = "Asset ID")]
        public string Identifier
        {
            get { return $"{SiteName}-{Area}-{FacilityName}-{SystemID}-{PipingID}"; }
        }
    }

    public class ActiveMechanicalComponentViewModel : MechanicalComponentCreateViewModel
    {

    }
}