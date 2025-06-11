using HCML.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace HCML.Data.ViewModels
{
    public class WorkPackItemViewModel
    {
        [Key]
        public int ID { get; set; }

        public int? EquipmentId { get; set; }
        public Equipment Equipment { get; set; }

        [MaxLength(350)]
        public string InspectionScope { get; set; }

        public int WorkPackId { get; set; }

        public WorkPack WorkPack { get; set; }
    }

}
