using HCML.Data.Models;
using HCML.Mechanical.ViewModels;
using HCML.Pipeline.ViewModels;
using HCML.Structure.ViewModels;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Data.ViewModels
{
    public sealed class FunctionalLocationViewModel
    {
        [Key]
        public int ID { get; set; }

        public int AreaID { get; set; }
        public Area Area { get; set; }

        [MaxLength(150)]
        [Required]
        public string FuncLoc { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }

        public List<Equipment> Equipments { get; set; }

    }

    public class AssetGrouping
    {
        public AssetGrouping(string field, string iD)
        {
            Field = field;
            ID = iD;
        }

        public AssetGrouping(string field, string iD, ICollection<Platformgroup> subGroup)
        {
            Field = field;
            ID = iD;
            SubGroup = subGroup;
        }

        public string Field { get; set; }
        public string ID { get; set; }

        public ICollection<Platformgroup> SubGroup { get; set; } = new List<Platformgroup>();
    }
    public class Platformgroup
    {
        public Platformgroup(string platformName, string iD, ICollection<WkCenterGroup> wkCenterSubGroup)
        {
            PlatformName = platformName;
            ID = iD;
            WkCenterSubGroup = wkCenterSubGroup;
        }

        public string PlatformName { get; set; }
        public string ID { get; set; }
        public ICollection<WkCenterGroup> WkCenterSubGroup { get; set; } = new List<WkCenterGroup>();

    }
    public class WkCenterGroup
    {
        private string _wkCenterName;

        public WkCenterGroup(string wkCenterName, string iD)
        {
            WkCenterName = wkCenterName;
            ID = iD;
        }

        public string WkCenterName
        {
            get
            {
                if(string.IsNullOrEmpty(_wkCenterName))
                {
                    return "Unknown";
                }

                if (_wkCenterName.ToLower().Contains("safety"))
                    return "Safety";
                else if (_wkCenterName.ToLower().Contains("hse"))
                    return "HSE";
                else if (_wkCenterName.ToLower().Contains("elec"))
                    return "Electrical";
                else if (_wkCenterName.ToLower().Contains("mech"))
                    return "Mechanical";
                else if (_wkCenterName.ToLower().Contains("inst"))
                    return "Instrument";
                else if (_wkCenterName.ToLower().Contains("pipe"))
                    return "Pipeline";
                else if (_wkCenterName.ToLower().Contains("prosplan"))
                    return "Production Setup & Planning";
                else if (_wkCenterName.ToLower().Contains("prd"))
                    return "Production";
                else if (_wkCenterName.ToLower().Contains("platfo"))
                    return "Platform";
                else
                    return _wkCenterName;
            }
            set => _wkCenterName = value;
        }
        public string ID { get; set; }
    }
    public class EquipmentSummaryViewModel
    {
        private string wkCenterName;

        public EquipmentSummaryViewModel(string platformName, string workCenter, int totalEquipment)
        {
            PlatformName = platformName;
            WorkCenter = workCenter;
            TotalEquipment = totalEquipment;
        }

        public string PlatformName { get; set; }
        public string WorkCenter
        {
            get
            {
                if(wkCenterName is null)
                    return "Unknown";
                if (wkCenterName.ToLower().Contains("safety"))
                    return "Safety";
                else if (wkCenterName.ToLower().Contains("hse"))
                    return "HSE";
                else if (wkCenterName.ToLower().Contains("elec"))
                    return "Electrical";
                else if (wkCenterName.ToLower().Contains("mech"))
                    return "Mechanical";
                else if (wkCenterName.ToLower().Contains("inst"))
                    return "Instrument";
                else if (wkCenterName.ToLower().Contains("pipe"))
                    return "Pipeline";
                else if (wkCenterName.ToLower().Contains("plat"))
                    return "Platform";
                else
                    return wkCenterName;
            }
            set => wkCenterName = value;
        }
        public int TotalEquipment { get; set; }
    }
    public class EquipmentViewModel
    {
        [Key]
        public int ID { get; set; }

        public int? FunctionalLocationID { get; set; }


        public virtual FunctionalLocation FunctionalLocation { get; set; }
        [MaxLength(150)]
        [Required]
        [Display(Name = "Func. Loc.")]
        public string FuncLoc { get; set; }

        [MaxLength(100)]
        [Display(Name = "SAP Number")]
        public string SAPNumber { get; set; }
        
        public int? EquipmentId { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }
        public bool Installed { get; set; }

        [MaxLength(18)]
        public string Class { get; set; }

        [MaxLength(10)]
        [Display(Name = "Object Type")]
        public string ObjectType { get; set; }
        [MaxLength(30)]
        public string Manufacturer { get; set; }
        [MaxLength(20)]
        public string ModelNumber { get; set; }
        [MaxLength(25)]
        [Display(Name = "Sinas No.")]
        public string SinasNo { get; set; }
        [MaxLength(5)]
        [Display(Name = "Planner Group")]
        public string PlannerGroup { get; set; }
        [MaxLength(10)]
        [Display(Name = "Main Work Center")]
        public string MainWorkCenter { get; set; }

        [MaxLength(50)]
        [Display(Name ="ABC Indicator")]
        public string AbcIndicator { get; set; }

        [MaxLength(100)]
        [Display(Name = "Strategy Type")]
        public string StrategyType { get; set; }
        public AbcIndicatorViewModel Abc
        {
            get
            {
              return  new AbcIndicatorViewModel(AbcIndicator);
            }
        }
        public string Field{
            get
            {
                if (string.IsNullOrEmpty(FuncLoc))
                    return string.Empty;

                return FuncLoc.Substring(11, 3);
            }
        }

        public virtual PlatformViewModel Platform { get; set; }
        public virtual MechanicalComponentViewModel MechanicalComponent { get; set; }
        public virtual PipelineViewModel Pipeline { get; set; }
        public virtual PSVComponentViewModel Psv{get;set;}
    }

    public class AbcIndicatorViewModel
    {
        public AbcIndicatorViewModel(string description)
        {
            Description = description;
            if (!string.IsNullOrEmpty(Description))
            {
                if (Description.Equals("High Criticality"))
                    Code=1;
                else if(Description.Equals("Significant Crtly"))
                    Code=2;
                else if(Description.Equals("Medium Criticality"))
                    Code=3;
                else if (Description.Equals("Low Criticality"))
                    Code=4;
            }
            else
                Code=4;


        }

        public int Code { get; set; }
        public string Description { get; set; }

    }
}
