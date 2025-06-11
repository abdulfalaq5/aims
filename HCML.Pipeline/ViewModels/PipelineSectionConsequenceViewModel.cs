using System.ComponentModel.DataAnnotations;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineSectionConsequenceViewModel
    {
        [Key]
        public int PipelineSectionID { get; set; }
        public int PipelineId { get; set; }

        public virtual PipelineViewModel Pipeline { get; set; }

        #region ConsequenceOfFailure
        [MaxLength(500)]
        public string People { get;set;}

        [MaxLength(500)]
        public string Asset_Production { get; set; }
        [MaxLength(500)]
        public string Environment { get; set; }
        [MaxLength(500)]
        public string Reputation { get; set; }

        [MaxLength(500)]
        public string ConsequenceOfFailureRemarks { get; set; }
        #endregion

    }
}