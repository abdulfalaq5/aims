using System;
using System.Globalization;

namespace HCML.Mechanical.ViewModels
{
    public class SimpleMechanicalComponentInspectionViewModel
    {
        public int ID { get; set; }
        public int StaticComponentID { get; set; }
        public bool IsActive { get; set; }

        public string InternalThinningInspectionDateStr
        {
            get
            {
                string tanggal = InternalThinningInspectionDate.ToString("yyyy-MMM-dd", CultureInfo.CurrentCulture);
                return tanggal;
            }
        }
        public int InspectionYear { get;set;} 
        public DateTime InternalThinningInspectionDate { get; set; }

    }
}