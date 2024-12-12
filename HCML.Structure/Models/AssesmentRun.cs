using HCML.Proto.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class AssessmentRun : IAudited
    {
        public int ID { get; set; }

        [MaxLength(350)]
        public string Title { get; set; }


        public int PlatformMethodologyID { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal OilPrice { get; set; }
        [Column(TypeName ="decimal(12,3)")]
        public decimal GasPrice { get; set; }

         [Column(TypeName ="decimal(12,3)")]
        public decimal FabricationCost { get;set;}
        public string Status { get;set;}
        
        public ICollection<AssesmentData> AssesmentDatas { get; set; }

        public DateTime? CreatedOn { get; set; }
        [MaxLength(350)]
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        [MaxLength(350)]
        public string ModifiedBy { get; set; }
    }
}