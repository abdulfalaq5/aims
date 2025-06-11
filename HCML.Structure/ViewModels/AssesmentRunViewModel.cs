using HCML.Structure.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.ViewModels
{
    public class AssesmentRunViewModel    {
        public AssesmentRunViewModel()
        {
            AssesmentDatas = new List<AssesmentDataViewModel>();
            PostProcessingDatas = new List<PostProcessingData>();
        }

        //public int ID { get; set; }

        //[MaxLength(350)]
        //public string Title { get; set; }


        //public int PlatformMethodologyID { get; set; }
        //[Column(TypeName = "decimal(12,3)")]
        //public decimal OilPrice { get; set; }
        //[Column(TypeName = "decimal(12,3)")]
        //public decimal GasPrice { get; set; }

        //[Column(TypeName = "decimal(12,3)")]
        //public decimal FabricationCost { get; set; }
        //public string Status { get; set; }

        ////public ICollection<AssesmentDataViewModel> AssesmentDatas { get; set; }
        ////public ICollection<PostProcessingData> PostProcessingDatas { get; set; }

        //public DateTime? CreatedOn { get; set; }
        //[MaxLength(350)]
        //public string CreatedBy { get; set; }
        //public DateTime? ModifiedOn { get; set; }
        //[MaxLength(350)]
        //public string ModifiedBy { get; set; }

        public int ID { get; set; }

        [MaxLength(350)]
        public string Title { get; set; }

        public int Year { get;set;}
        public int PlatformMethodologyID { get; set; }

        [Display(Name = "Oil Price (USD/bbls)")]
        public decimal OilPrice { get; set; }

        [Display(Name = "Gas Price (USD/mmscfd)")]
        public decimal GasPrice { get; set; }

        [Display(Name = "Fabrication Cost (USD/MT)")]
        public decimal FabricationCost { get; set; }
        public string Status { get; set; }

        public ICollection<AssesmentDataViewModel> AssesmentDatas { get; set; }
        public ICollection<PostProcessingData> PostProcessingDatas { get; set; }

        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }
    }
}