using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class RBIAssesmentScore
    {
        public int ID { get; set; }
        [MaxLength(350)]
        public string Description { get; set; }
        public int Bin { get; set; }
        [MaxLength(5)]
        public string BinLetter { get; set; }


        [Column(TypeName ="decimal(12,3)")]
        public decimal? Upper { get; set; }

        [Column(TypeName ="decimal(12,3)")]
        public decimal? Lower { get; set; }
        [MaxLength(350)]
        public string AssesmentType { get; set; }

        public int PlatformMethodologyID { get; set; }


    }

    public struct RBIAssesmentType
    {
        public const string LOF = "LOF";
        public const string COF = "COF";
    }


}
