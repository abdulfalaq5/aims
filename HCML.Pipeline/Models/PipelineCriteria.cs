using System.ComponentModel.DataAnnotations;

namespace HCML.Pipeline.Models
{
    // public class PipelineCofCriteria{
    //     [Key]
    //     public int CofCriteriaID{get;set;}

    //     [MaxLength(350)]
    //     public string CriteriaKey{get;set;}
    //     [MaxLength(500)]
    //     public string CriteriaValue{get;set;}

    //     public int CriteriaScore{get;set;}
    // }
    public enum PipelineType{
        OnShore, OffShore, Riser
    }

    public enum PipelineCriteriaType{
        Pof, Cof
    }
    public class PipelineCriteria{
        [Key]
        public int PofCriteriaID{get;set;}

        [MaxLength(350)]
        public string CriteriaKey{get;set;}
        [MaxLength(500)]
        public string CriteriaValue{get;set;}

        public int CriteriaScore{get;set;}

        public PipelineCriteriaType CriteriaType{get;set;}
    }
}
