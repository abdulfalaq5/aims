
using System.ComponentModel.DataAnnotations;
using System;

namespace HCML.Data.ViewModels{
    public class ExportPmViewModel{
        public int SAPNumber { get; set; }       
        
        [MaxLength(150)]
        public string FuncLoc { get; set; }

        [MaxLength(5)]
        public string PlannerGroup { get; set; }
        
        [MaxLength(10)]
        public string MainWorkCenter { get; set; }

        public string ActivityType{get;set;}
        
        public DateTime StartDate {get;set;}

        public DateTime FinishDate {get;set;}


    }
}