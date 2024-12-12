using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using HCML.Proto.Base;

namespace HCML.Data.ViewModels
{
    public class HcmlDocumentViewModel : IAudited
    {
        private string remarks;

        [Key] public int ID { get; set; }

        [MaxLength(350)]
        [Required]
        public string Title { get; set; }


        [Column(TypeName = "text")]
        [Display(Name = "Url")]
        public string DownloadUrl { get; set; }



        [MaxLength(550)]
        [Display(Name = "  Remarks")]
        public string Remarks
        {
            get
            {
                if (string.IsNullOrEmpty(remarks))
                {
                    return string.Empty;
                }
                else
                    return remarks;
            }
            set => remarks = value;
        }

        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }
    }
    
    
}