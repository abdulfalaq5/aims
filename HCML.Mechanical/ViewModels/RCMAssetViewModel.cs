using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using HCML.Mechanical.Models;
using HCML.Proto;

namespace HCML.Mechanical.ViewModels
{
    public class RCMAssetViewModel{
        [Key]
        public  int ID { get; set; }
        
        public int AreaID { get; set; }

        public string AreaName { get; set; }
        //[MaxLength(150)]
        //public string ItemNumber	 {get; set;}

        //[MaxLength(150)]
        public int? SAPNumber { get; set; }
        
        public int? EquipmentId { get; set; }


        // [MaxLength(150)]
        // public string FuncNumber { get; set; }
        
        [MaxLength(150)]
        public string FuncLoc { get; set; }
        
        [Display(Name = "Severity ")]
        [Range(1,10, ErrorMessage = "Value for {0} must be between {1} and {2}.")]
        public int Si { get; set; }
        
        [Display(Name = "Occurrence ")]
        [Range(1,10, ErrorMessage = "Value for {0} must be between {1} and {2}.")]
        public int Oi { get; set; }
        
        [Display(Name = "Detectability ")]
        [Range(1,10, ErrorMessage = "Value for {0} must be between {1} and {2}.")]
        public int Di { get; set; }
        
        [Display(Name ="Risk Priority Number ")]
        public string RPNi { get; set; }
        
        [MaxLength(100)]
        public string RiskCategory	 {get;set;}
        
        [MaxLength(50)]
        [Display(Name = "Safety")]
        public string RdaSafety { get; set; }
        
        [MaxLength(50)]
        [Display(Name = "Detectability")]
        public string RdaDetectability { get; set; }
        
        [MaxLength(50)]
        [Display(Name = "Operation")]
        public string RdaOperation { get; set; }
        
        [MaxLength(50)]
        [Display(Name = "Economic")]
        public string RdaEconomic { get; set; }

        [Display(Name = "Criticality")]
        public bool IsCritical
        {
            get
            {
                if (RdaDetectability.Equals("yes", StringComparison.OrdinalIgnoreCase) || 
                    RdaSafety.Equals("yes", StringComparison.OrdinalIgnoreCase) || 
                    RdaOperation.Equals("yes", StringComparison.OrdinalIgnoreCase) || 
                    RdaEconomic.Equals("yes", StringComparison.OrdinalIgnoreCase))
                    return true;
                else
                {
                    return false;
                }
            }
        }
        
        [MaxLength(150)]
        public string TaskListHCML { get; set; }
        [MaxLength(150)]
        public string TaskListMigas { get; set; }

        
        [MaxLength(250)]
        public  string EquiptmentType { get; set; }
        [MaxLength(250)]
        public string Description	 {get;set;}
        
        public List<RCMMaintenanceTaskListViewModel> MaintenanceTaskLists { get; set; } = new List<RCMMaintenanceTaskListViewModel>();
        public List<RCMRecertificationTaskListViewModel> RecertificationTaskLists { get; set; } = new List<RCMRecertificationTaskListViewModel>();
        
        public void SetMatrix(Matrix m) { Matrix=m;
            if (Matrix != null)
            {
                RiskCategory = Matrix.Ranking.Rank;
            }
            }
        public Matrix Matrix { get;private set;}

        // [MaxLength(150)]
        // [Required]
        // public string ReferenceNumber	 {get;set;}
        // [MaxLength(150)]
        // [Required]
        // public string Name	 {get;set;}
        // [MaxLength(150)]
        // [Required]
        // public string PartNumber	 {get;set;}
        // [MaxLength(150)]
        // [Required]
        // public string AlternatePartNumber	 {get;set;}
        
        // [MaxLength(250)]
        // public string Comments	 {get;set;}
        // [MaxLength(150)]
        // [Required]
        // public string Supplier	 {get;set;}
        // [MaxLength(150)]
        // public string SimilarTo	 {get;set;}
        // [MaxLength(150)]
        // public string URD	 {get;set;}
        // [MaxLength(150)]
        // public string ReliabilityModel {get;set;}
    }
}