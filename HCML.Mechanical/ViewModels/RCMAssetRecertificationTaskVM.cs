using System.ComponentModel.DataAnnotations;

namespace HCML.Mechanical.ViewModels
{
    public class RCMAssetRecertificationTaskVM
    {
        [Key]
        public int ID { get; set; }

        public int RCMAssetID { get; set; }
        public virtual RCMAssetViewModel RCMAsset { get; set; }

        [MaxLength(50)]
        public string Code { get; set; }

        [MaxLength(250)]
        public string EquiptmentType { get; set; }


        public string Activities { get; set; }

        public string VerifiedDocument { get; set; }
    }
}