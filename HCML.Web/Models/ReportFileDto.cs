using HCML.Data.ViewModels;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Http;

namespace HCML.Web.Models
{
    public class ReportFileDto : ReportFileViewModel
    {

        public new IFormFile ReportFile { get; set; }

    }

    public class CraneReportFileDto : CraneReportFileViewModel
    {
        public IFormFile ReportFile { get; set; }

    }

    public class HcmlDocumentDto : HcmlDocumentViewModel
    {
        public IFormFile ReportFile { get; set; }

    }

}