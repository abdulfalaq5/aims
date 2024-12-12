using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class AssesmentDataDetail
    {
        public int ID { get; set; }

        public int AssesmentDataID { get; set; }
        public virtual AssesmentData AssesmentData { get;set;}
        [MaxLength(350)]
        public string Criteria { get; set; }

        [Column(TypeName ="decimal(12,3)")]
        [DisplayFormat(DataFormatString = "{0:#.#}")]
        public decimal Score { get; set; }

        [MaxLength(5)]
        public string ScoreLetter { get; set; }

        [Column(TypeName ="decimal(12,3)")]
        [DisplayFormat(DataFormatString ="{0:#.#}")]
        public decimal? Weight { get; set; }

        [MaxLength(350)]
        public string AssesmentType { get; set; }

    }


}