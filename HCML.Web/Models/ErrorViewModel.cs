using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using DocumentFormat.OpenXml.Office2016.Excel;
using HCML.Data.ViewModels;
using HCML.Proto;
using Microsoft.AspNetCore.Http;

namespace HCML.Web.Models
{


    public class AssetRisk
    {
        public AssetRisk(decimal lof, string cof, int totalAsset,in int[] ids)
        {
            LOF = lof;
            COF = cof;
            TotalAsset = totalAsset;
            if (totalAsset == 0)
                TotalAsset = 1;
            this.ids = ids;
        }
        public RiskRanking Ranking { get;set;}
        public decimal LOF { get; set; }
        public string COF { get; set; }
        public int TotalAsset {
            get;
            set;
        }

        private int[] ids;
        public string Ids
        {
            get { return string.Join(',',ids); }
        }
        
    }
    public class ChartDataSet
    {
        // const string colors_low_green = "";

        private decimal[] _Data;

        public ChartDataSet(string label, decimal[] data)
        {
            this.label = label;
            _Data = data;
            type = "bar"; // Default type
            backgroundColor = ""; // Default empty
            yAxisID = ""; // Default empty
        }
        public ChartDataSet(string label, decimal[] data, string _backgroundcolor)
        {
            this.label = label;
            _Data = data;
            backgroundColor = _backgroundcolor;
            type = "bar"; // Default type
            yAxisID = ""; // Default empty
        }

        public ChartDataSet(string label,string axisid, string _type, decimal[] data, string _backgroundcolor)
        {
            this.label = label;
            _Data = data;
            backgroundColor = _backgroundcolor;
            yAxisID = axisid;
            type = _type;
        }

        public bool fill { get; set; } = false;
        public string type { get; private set; } = "";
        public string label { get; private set; } = "";
        public string backgroundColor { get; private set; } = "";
        public string borderColor {
            get { return backgroundColor; }
         }
        public string yAxisID { get; set; } = "";
        public IReadOnlyCollection<decimal> Data
        {
            get { return _Data; }

        }

    }
    public class ItpmUploadViewModel
    {
        [Display(Name = "ITPM csv file")]
        [Required]
        public IFormFile? ItpFile { get; set; }
    }
    

    public class EquipmentUploadViewModel
    {
        [Display(Name = "Equipment Excel File")]
        [Required]
        public  IFormFile? EquipmentFile { get; set; }
    }
    public class FuncLocUploadViewModel
    {
        [Display(Name = "Funcloc Excel File")]
        [Required]
        public  IFormFile FuncLocFile { get; set; }
    }
    public class ErrorViewModel
    {
        public Exception Error { get;set;}
        public string RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
    public class RCMUploadFile
    {
        [Display(Name = "RCM File")]
        public IFormFile File { get; set; }
        public int AreaId { get; set; }
    }




    public class ForgotPasswordViewModel
{
    [Required]
    [Display(Name = "Username" )]
    public string UserName { get; set; }
}

public class LoginViewModel
    {
        public LoginViewModel()
        {

        }
        public LoginViewModel(string username, string password)
        {
            this.UserName = username;
            this.Password = password;
        }

        [Required]
        [Display(Name = "User Name")]
        public string UserName { get; set; }
        [Required]
        [Display(Name = "Password")]
        public string Password { get; set; }
        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
        public string? ReturnUrl {get;set;}
    }


}
