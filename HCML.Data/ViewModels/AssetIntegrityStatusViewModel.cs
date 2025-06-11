using HCML.Data.Models;
using System;
using System.ComponentModel.DataAnnotations;
using HCML.Mechanical.ViewModels;
using HCML.Utility;
using System.Collections.Generic;

namespace HCML.Data.ViewModels
{
    public class AssetIntegrityStatusViewModel
    {
        public AssetIntegrityStatusViewModel(AssetIntegrityStatus assetIntegrity, WorkPack workPack)
        {

            ID = assetIntegrity.ID;
            FuncLoc = assetIntegrity.FuncLoc;
            SAPNumber = assetIntegrity.SAPNumber;
            EquipmentId = assetIntegrity.EquipmentId;
            Description = assetIntegrity.Description;
            Installed = assetIntegrity.Installed;
            Class = assetIntegrity.Class;
            ObjectType = assetIntegrity.ObjectType;
            Manufacturer = assetIntegrity.Manufacturer;
            ModelNumber = assetIntegrity.ModelNumber;
            SinasNo = assetIntegrity.SinasNo;
            PlannerGroup = assetIntegrity.PlannerGroup;
            MainWorkCenter = assetIntegrity.MainWorkCenter;
            StrategyType = assetIntegrity.StrategyType;
            InspectionType = assetIntegrity.InspectionType;
            PlanDate = assetIntegrity.PlanDate;
            EndDate = assetIntegrity.EndDate;
            ActualFinishDate = assetIntegrity.ActualFinishDate;
            ActualStartDate = assetIntegrity.ActualStartDate;
            FrequencyInterval = assetIntegrity.FrequencyInterval;
            Status = assetIntegrity.Status;
            WorkOrderNumber = assetIntegrity.WorkOrderNumber;
            WorkPackId = assetIntegrity.WorkPackId;
            WorkPack = new WorkPackViewModel()
            {
                ID = workPack.ID,
                WpNumber = workPack.WpNumber

            };
        }
        public AssetIntegrityStatusViewModel()
        {

        }
        public AssetIntegrityStatusViewModel(RCMMaintenanceTaskListViewModel maintenanceTaskListViewModel)
        {
            InspectionType = maintenanceTaskListViewModel.PMTask;
            FrequencyInterval = maintenanceTaskListViewModel.IntervalReliabilityBased;

        }
        public virtual FunctionalLocation FunctionalLocation { get; set; }

        [Key]
        public int ID { get; set; }

        [MaxLength(250)]
        [Required]

        public string FuncLoc { get; set; }

        [MaxLength(100)]
        public string SAPNumber { get; set; }

        public int? EquipmentId { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }
        public bool Installed { get; set; }

        [MaxLength(18)]
        public string Class { get; set; }

        [MaxLength(10)]
        public string ObjectType { get; set; }
        [MaxLength(30)]
        public string Manufacturer { get; set; }
        [MaxLength(20)]
        public string ModelNumber { get; set; }
        [MaxLength(25)]
        public string SinasNo { get; set; }
        [MaxLength(5)]
        public string PlannerGroup { get; set; }
        [MaxLength(10)]
        public string MainWorkCenter { get; set; }

        public string Field
        {
            get
            {
                if (string.IsNullOrEmpty(FuncLoc))
                    return string.Empty;

                return FuncLoc.Substring(11, 3);
            }
        }

        private string _assetType;
        public string AssetType
        {
            get
            {
                if(_assetType is null)
                { var w = new WkCenterGroup(MainWorkCenter, string.Empty);
                return w.WkCenterName;
                }
                return _assetType;
                    }
            set
            {
                _assetType=value;
            }
        }

        public string StrategyType { get; set; } = "Risk Based";
        public string InspectionType { get; set; }

        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? PlanDate { get; set; }
        public string PlanDateString
        {
            get
            {
                return (PlanDate ?? DateTime.Now).ToString("yyyy-MM-dd");
            }
        }

        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? EndDate { get; set; }
        public string EndDateString
        {
            get
            {
                return (EndDate ?? DateTime.Now).ToString("yyyy-MM-dd");
            }
        }


        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? ActualStartDate { get; set; }

        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? ActualFinishDate { get; set; }

        [MaxLength(350)]
        public string FrequencyInterval { get; set; }

        [MaxLength(100)]
        public string Status
        {
            get
           ; set;
        }

        public string IntegrityStatus { set { Status = value; } }
        [MaxLength(100)]
        public string WorkOrderNumber { get; set; }

        public virtual WorkPackViewModel WorkPack { get; set; }
        public int? WorkPackId { get; set; }
    }

    public sealed class AssetIntegrityStatuses
    {
        public const string Open = "Open";
        public const string Closed = "Closed";
        public const string InProgress = "InProgress";
        public const string AllType = "All";

        public static readonly string[] All = new[]
       {
           AllType, Open,InProgress,Closed
        };
    }

    public sealed class AssetIntegrityStatusesList
    {
        public List<AssetIntegrityStatusViewModel> Data { get; set; }
        public (string, string, string) Today = ("Today", DateTime.Today.ToString("yyyy-MM-dd"), DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"));
        public (string, string, string) ThisMonth = ("This Month", DateTimeUtil.CurrentMonthStartDate.ToString("yyyy-MM-dd"), DateTimeUtil.CurrentMonthEndDate.ToString("yyyy-MM-dd"));
        public (string, string, string) NextMonth = ("Next Month", DateTimeUtil.NextMonthStartDate.ToString("yyyy-MM-dd"), DateTimeUtil.NextMonthEndDate.ToString("yyyy-MM-dd"));
        public (string, string, string) ThisYear = ("This Year", DateTimeUtil.CurrentStartYear.ToString("yyyy-MM-dd"), DateTimeUtil.CurrentEndYear.ToString("yyyy-MM-dd"));



    }
}
