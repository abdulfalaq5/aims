using HCML.Proto.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security.Policy;
using CsvHelper.Configuration.Attributes;
using HCML.Mechanical.Constant;
using HCML.Pipeline.Constants;
using HCML.Proto;
using HCML.Structure.Constants;
using System.Collections;

namespace HCML.Data.ViewModels
{
    public class WorkPackViewModel : IAudited
    {
        [Key]
        public int ID { get; set; }

        [MaxLength(50)]
        [Display(Name = "Work Pack No.")]
        public string WpNumber { get; set; }

        [MaxLength(450)]
        [Display(Name = "Description")]
        [Required]
        public string InstructionRemarks { get; set; }

        [MaxLength(50)]
        public string AssetType { get; set; }

        //[Display(Name="Start Date")]
        //public DateTime? StartDate { get; set; }

        //[Display(Name="Start Date")]
        //public DateTime? EndDate { get; set; }

        //public IEnumerable<WorkPackItem> WorkPackItems{get;set;}

        [Display(Name = "Equipment / Asset")]
        public int? EquipmentId { get; set; }
        public EquipmentViewModel Equipment { get; set; }


        [MaxLength(350)]
        public string InspectionScope { get; set; }

        [Display(Name = "Finish Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? TargetDate { get; set; }

        [Display(Name = "Start Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? StartDate { get; set; }


        [Display(Name = "Create On")]
        public DateTime? CreatedOn { get; set; }

        [Display(Name = "Create By")]
        [MaxLength(350)]
        public string CreatedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }

        [MaxLength(350)]
        public string ModifiedBy { get; set; }

        public virtual ICollection<AssetIntegrityStatusViewModel> AssetIntegrityStatuses { get; set; }

        [Display(Name = "Expected number of people to work.")]
        public decimal NumberOfCapacities
        {
            get;
            set;
        }
        [Display(Name = "Expected duration of each person working. (Hr)")]
        public decimal Duration
        {
            get;
            set;
        }
        [Display(Name = "Expected total hours of work. (Hr)")]
        public decimal Work
        {
            get;
            set;
        }

        [MaxLength(50)]
        public string Status
        {
            get;
            set;
        }
    }

    public class WorkPackTemplateViewModel
    {
        [Name("Order Type for Maintenance Orders")]
        public string OrderType { get { return "HM02"; } }

        public int Priority { get; private set; }

        [Name("Notification No")]
        public string NotificationNo => string.Empty;
        public string Description { get; set; }

        [Name("Planner Group for Customer Service and Plant Maintenance")]
        public string PlannerGroup { get; set; }

        [Name("Main work center for maintenance tasks")]
        public string MainWkCenter { get; set; }

        [Name("WorkPackNo")]
        public string WorkPackNo { get; set; }

        [Name("Functional Location")]
        public string FuncLoc { get; set; }

        [Name("Equipment Number")]
        public string SAPNumber { get; set; }

        [Name("Plant associated with main work center")]
        public string PlantAssociated { get { return "PMDR"; } }

        [Name("Maintenance activity type")]
        public string MaintenanceActivityType { get { return "H07"; } }

        [Ignore]
        public DateTime BasicStartDate { get; set; }

        [Ignore]
        public DateTime BasicFinishDate { get; set; }

        [Name("Basic start date")]
        public string StartDate
        {
            get
            {
                return BasicStartDate.ToString("dd.MM.yyyy");
            }
        }

        [Name("Basic finish date")]
        public string FinishDate
        {
            get
            {
                return BasicFinishDate.ToString("dd.MM.yyyy");
            }
        }

        public decimal NumberOfCapacities
        {
            get;
            set;
        }
        public decimal Duration
        {
            get;
            set;
        }
        public decimal Work
        {
            get;
            set;
        }
        public string UnitOfDuration
        {
            get { return "Hr"; }
        }
        public string UnitOfWork
        {
            get { return "Hr"; }
        }
        public WorkPackTemplateViewModel()
        {

        }
        public string _AssetType { get; private set; }

        [Ignore]
        public HashSet<string> Activities { get; private set; } = new HashSet<string>();

        public WorkPackTemplateViewModel(WorkPackViewModel workPackViewModel, string description)
        {
            Description = description;
            BasicStartDate = workPackViewModel.StartDate.Value;
            BasicFinishDate = workPackViewModel.TargetDate.Value;
            WorkPackNo = workPackViewModel.WpNumber;
            Duration = workPackViewModel.Duration;
            NumberOfCapacities = workPackViewModel.NumberOfCapacities;
            Work = workPackViewModel.Work;
            if (workPackViewModel.Equipment != null)
            {
                SAPNumber = workPackViewModel.Equipment.SAPNumber;
                FuncLoc = workPackViewModel.Equipment.FuncLoc;
                MainWkCenter = workPackViewModel.Equipment.MainWorkCenter;
                PlannerGroup = workPackViewModel.Equipment.PlannerGroup;
                Priority = workPackViewModel.Equipment.Abc.Code;
            }
            _AssetType = workPackViewModel.AssetType;
            InspectionActivities inspectionActivities = new PlatformInspectionActivity();
            string[] a = new[] { string.Empty };
            switch (_AssetType)
            {
                case WorkPackAssetTypes.Platform:
                    inspectionActivities = new PlatformInspectionActivity();
                    a = workPackViewModel.InspectionScope.Split(',');
                    foreach (var level in a)
                    {
                        var activities = inspectionActivities.GetActivities(level);
                        foreach (var ac in activities.Activities)
                            Activities.Add(ac);
                    }
                    break;
                case WorkPackAssetTypes.Pipeline:
                    inspectionActivities = new PipelineInspectionActivity();
                    a = workPackViewModel.InspectionScope.Split(',');
                    break;
                case WorkPackAssetTypes.Crane:
                    inspectionActivities = new CraneInspectionActivity();
                    a = workPackViewModel.InspectionScope.Split(',');
                    break;
                case WorkPackAssetTypes.MechanicalStatic:
                    inspectionActivities = new MechanicalStaticInspectionActivity();
                    a = workPackViewModel.InspectionScope.Split(',');
                    break;
                case WorkPackAssetTypes.RCM:
                    inspectionActivities = new RcmInspectionActivity();
                    a = workPackViewModel.InspectionScope.Split(',');
                    break;
                default:
                    break;
            }

            foreach (var level in a)
            {
                var activities = inspectionActivities.GetActivities(level);
                foreach (var ac in activities.Activities)
                    Activities.Add(ac);
            }

        }

    }
    public class NumberGenerator
    {
        private static Random random = new Random();
        public static string RandomString()
        {
            return RandomString(10);
        }
        private static string RandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            return new string(Enumerable.Repeat(chars, length)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }
    }

    public class WorkPackSearchViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public IEnumerable<WorkPackViewModel> Data { get; set; } = new List<WorkPackViewModel>();

        /// <summary>
        /// Template Work Pack when generate xlsx file.
        /// </summary>
        public IEnumerable<WorkPackTemplateViewModel> TemplateWP { get; set; } = new List<WorkPackTemplateViewModel>();

        public IEnumerable<WorkPackActivities> Activities
        {
            get
            {
                HashSet<WorkPackActivities> result = new HashSet<WorkPackActivities>();
                foreach (var t in TemplateWP)
                {
                    foreach (var v in t.Activities)
                    {
                        result.Add(new(t.WorkPackNo, v));
                    }
                }

                return result;
            }

        }
    }
    public class WorkPackActivities
    {
        public WorkPackActivities(string workPackNo, string activity)
        {
            WorkPackNo = workPackNo;
            Activity = activity;
        }
        [Name("WorkPackNo")]
        public string WorkPackNo { get; set; }
        public string Activity { get; set; }
    }

    public class WorkPackAssetTypes
    {
        public const string Platform = "Platform";
        public const string Pipeline = "Pipeline";
        public const string Crane = "Crane";
        public const string MechanicalStatic = "Mechanical Static";
        public const string RCM = "RCM";
        public const string PSV = "PSV";
        public const string AllType = "All";



        public static readonly string[] All = new[]
        {
           AllType, Platform, Pipeline, Crane, MechanicalStatic, RCM, PSV
        };
    }
    public sealed class EquipmentStrategyTypes
    {
        public const string AllType = "All";
        public const string RiskBased = "Risk Based";
        public const string TimeBased = "Time Based";

        public static readonly string[] All = new []{ AllType,RiskBased,TimeBased };
    }
    public sealed class WorkPackStatus
    {
        public const string Scheduled = "Scheduled";
        public const string Integrated = "Integrated";
        public const string Closed = "Closed";


    }
    public sealed class WorkPackSelect2Item
    {
        public int id { get;set;}
        public string text { get; set; }

    }

}
