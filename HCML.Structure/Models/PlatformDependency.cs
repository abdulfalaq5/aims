using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class PlatformDependency
    {
        public int ID { get; set; }
        public int PlatformId { get; set; }
        public Platform Platform { get;set;}

        public int DependantPlatformId { get; set; }

        [Column(TypeName ="decimal(12,3)")]
        public decimal? OilProduction { get;set;}
        [Column(TypeName ="decimal(12,3)")]
        public decimal? GasProduction { get;set;}

    }
    //public class ConsequenceOfFailure
    //{
    //    public int ConsequenceOfFailureID { get; set; }

       


    //}
}