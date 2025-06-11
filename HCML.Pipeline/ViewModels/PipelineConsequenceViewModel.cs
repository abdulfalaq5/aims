using System.ComponentModel.DataAnnotations;

namespace HCML.Pipeline.ViewModels
{
    public class PipelineConsequenceViewModel
    {
        [Key]
        public int PipelineId { get; set; }
        #region ConsequenceOfFailure
        [MaxLength(500)]
        public string People { get; set; }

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
