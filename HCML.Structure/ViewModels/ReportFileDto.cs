using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace HCML.Structure.ViewModels
{

    public class ReportFileViewModel
    {
        public int ID { get; set; }

        [MaxLength(350)]
        [Required]
        public string Title { get; set; }

        public int Year { get; set; }

        public int PlatformId { get; set; }

        [MaxLength(250)]
        [Required]
        public string ReportCategory { get; set; }

        public string DownloadUrl { get; set; }

        [Display(Name = "Report File")]
        public string ReportFile { get; set; }

        [MaxLength(550)]
        [Display(Name = "Report files Remarks")]
        public string ReportFilesRemarks { get; set; }

    }
    

  

    public class ReportCategories
    {
        public const string DesignDocument = "DesignDocument";
        public const string InspectionReport = "InspectionReport";
        public const string StructuralAssessmentDocument = "StructuralAssessmentDocument";
        public const string Drawing = "Drawing";
        public const string Misc = "Misc";
    }

}