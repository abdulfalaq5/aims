using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Data.Models
{
    public class FunctionalLocation
    {
        [Key]
        public int ID { get; set; }

        public int AreaID { get;set;}
        public virtual Area Area { get;set;}

        [MaxLength(150)]
        [Required]
        public string FuncLoc { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public virtual List<Equipment> Equipments { get; set; }

    }
}
