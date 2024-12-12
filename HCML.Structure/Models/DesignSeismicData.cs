using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class DesignSeismicData
    {

        public int ID { get; set; }
        //private double _Dle;
        //private double _Sle;

        //public double Dle { get => _Dle; set => _Dle = value; }
        //public double Sle { get => _Sle; set => _Sle = value; }
        [Required]
        public string Condition { get; set; }
        [Column(TypeName = "decimal(5, 3)")]
        public decimal PGA { get; set; }

        public int PlatformId { get; set; }

    }
}