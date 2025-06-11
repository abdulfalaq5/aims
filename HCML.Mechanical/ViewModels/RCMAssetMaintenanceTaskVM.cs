using System.ComponentModel.DataAnnotations;

namespace HCML.Mechanical.ViewModels
{
    public class RCMAssetMaintenanceTaskVM
    {
        [Key]
        public int ID { get; set; }

        public int RCMAssetID { get; set; }
        public virtual RCMAssetViewModel RCMAsset { get; set; }
        [MaxLength(350)]
        public string PMTask { get; set; }

        [MaxLength(350)]
        public string IntervalReliabilityBased { get; set; }

        [MaxLength(50)]
        public string Code { get; set; }


        [MaxLength(250)]
        public string EquiptmentType { get; set; }
    }
}