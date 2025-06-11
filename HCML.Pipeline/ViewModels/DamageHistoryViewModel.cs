using System;
using System.ComponentModel.DataAnnotations;

namespace HCML.Pipeline.ViewModels
{
    public class DamageHistoryViewModel
    {
        private decimal dentDiameter;

        [Key]
        public int DamageHistoryID { get; set; }
        public int PipelineSectionID { get; set; }

        public PipelineSectionViewModel PipelineSection { get; set; }

        public PipelineViewModel Pipeline { get; set; }

        [Display(Name = "KP")]
        [MaxLength(100)]
        public string KP { get; set; }

        [Display(Name = "Dent (in)   ")]
        public decimal Dent { get; set; }

        [Display(Name = "Dent/Diameter (%)")]
        public decimal DentDiameter
        {
            get
            {
                if (Pipeline == null)
                    return 0;
                if (Pipeline.OutsideDiameter == 0)
                    return 0;

                return Math.Round( Dent / Pipeline.OutsideDiameter,3);
            }
            set => dentDiameter = value;
        }


    }
}
