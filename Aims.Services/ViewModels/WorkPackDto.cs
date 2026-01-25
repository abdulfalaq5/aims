using HCML.Proto.Base;
using System;
using System.ComponentModel.DataAnnotations;
using Dapper.Contrib.Extensions;
using System.Collections.Generic;
using HCML.Utility;
using HCML.Structure.ViewModels;

namespace Aims.Application.ViewModels
{
    [Table("WorkPacks")]
    public class WorkPackDto : IAudited
    {
        public int ID { get; set; }

        [MaxLength(50)]
        [Display(Name = "Work Pack No.")]
        public string? WpNumber { get; set; }

        [MaxLength(450)]
        [Display(Name = "Description")]
        [Required]
        public string InstructionRemarks { get; set; } = null!;

        [Display(Name = "Asset Type")]
        [MaxLength(50)]
        public string? AssetType { get; set; }

        //[Display(Name="Start Date")]
        //public DateTime? StartDate { get; set; }

        //[Display(Name="Start Date")]
        //public DateTime? EndDate { get; set; }

        //public IEnumerable<WorkPackItem> WorkPackItems{get;set;}

        [Display(Name = "Equipment / Asset")]
        public int? EquipmentId { get; set; }

        [Display(Name = "Equipment Func. Loc")]
        [Computed]
        public string? EquipmentFuncLoc { get; set; }

        [Display(Name = "Equipment Description")]
        [Computed]
        public string? EquipmentDescription{ get; set; }


        [Display(Name = "Inspection Scope")]
        [MaxLength(350)]
        public string? InspectionScope { get; set; }

        [Display(Name = "Finish Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? TargetDate { get; set; }
        [Computed]
        public string TargetDateStr
        {
            get
            {
                return (TargetDate == null ? "" : TargetDate.Value.ToString("yyyy-MM-dd"));
            }
        }

        [Display(Name = "Start Date")]
        [DisplayFormat(DataFormatString = "{0:MM/dd/yyyy}")]
        public DateTime? StartDate { get; set; }
        [Computed]
        public string StartDateStr
        {
            get
            {
                return ( StartDate==null?"": StartDate.Value.ToString("yyyy-MM-dd"));
            }
        }



        [Display(Name = "Create On")]
        public DateTime? CreatedOn { get; set; }
        [Computed]
        public string CreatedOnStr
        {
            get
            {
                return (CreatedOn == null ? "" : CreatedOn.Value.ToString("yyyy-MM-dd HH:mm"));
            }
        }

        [Display(Name = "Create By")]
        [MaxLength(350)]
        public string? CreatedBy { get; set; }

        public DateTime? ModifiedOn { get; set; }
        [Computed]
        public string ModifiedOnStr
        {
            get
            {
                return (ModifiedOn == null ? "" : ModifiedOn.Value.ToString("yyyy-MM-dd HH:mm"));
            }
        }

        [MaxLength(350)]
        public string? ModifiedBy { get; set; }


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
        public string? Status
        {
            get;
            set;
        }
    }
    public class DateRangeDataModel
    {
        public (string, string, string) Today = ("Today", DateTime.Today.ToString("yyyy-MM-dd"), DateTime.Today.AddDays(1).ToString("yyyy-MM-dd"));
        public (string, string, string) ThisMonth = ("This Month", DateTimeUtil.CurrentMonthStartDate.ToString("yyyy-MM-dd"), DateTimeUtil.CurrentMonthEndDate.ToString("yyyy-MM-dd"));
        public (string, string, string) NextMonth = ("Next Month", DateTimeUtil.NextMonthStartDate.ToString("yyyy-MM-dd"), DateTimeUtil.NextMonthEndDate.ToString("yyyy-MM-dd"));
        public (string, string, string) ThisYear = ("This Year", DateTimeUtil.CurrentStartYear.ToString("yyyy-MM-dd"), DateTimeUtil.CurrentEndYear.ToString("yyyy-MM-dd"));
    }
    public class AnomalyRegisterDateRangeVm : DateRangeDataModel { 
        public List<AnomalyRegisterDto>? Data { get;set;}
        }
    public sealed class WorkPackList: DateRangeDataModel
    {
        public List<WorkPackDto>? Data {get;set;}
       



    }
    public sealed class WorkpackSchedule{
        public WorkpackSchedule(string month)
        {
            Month =month;
        }

        public string Month {get; private set;}
    }

}
