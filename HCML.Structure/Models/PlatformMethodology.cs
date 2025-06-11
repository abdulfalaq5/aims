using HCML.Structure.Models;
using HCML.Proto.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.Models
{
    public class PlatformMethodology : IAudited
    {
        public int PlatformMethodologyID { get; set; }
        [MaxLength(300)]
        [Required]
        [Display(Name ="Methodology")]
        public string MethodologyName { get; set; }

        public ICollection<PlatformScoreWeight> PlatformScoreWeights { get; set; } = new List<PlatformScoreWeight>();

        public ICollection<RBIAssesmentScore> RBIAssesmentScores { get; set; } = new List<RBIAssesmentScore>();
        //public ICollection<AssesmentData> AssesmentDatas { get; set; }

        [Display(Name = "Created On")]
        public DateTime? CreatedOn { get; set; }
        [MaxLength(350)]
        [Display(Name = "Created By")]
        public string CreatedBy { get; set; }
        
        [Display(Name = "Modified On")]
        public DateTime? ModifiedOn { get; set; }
        
        [MaxLength(350)]
        [Display(Name = "Modified By")]
        public string ModifiedBy { get; set; }
    }


}
