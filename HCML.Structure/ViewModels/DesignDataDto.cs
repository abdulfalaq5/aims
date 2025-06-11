using HCML.Structure.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.ViewModels
{
    public class DesignDataDto
    {
        public bool IsEdit { get; set; }
        public string PlatformName { get; set; }
        public int PlatformId { get; set; }

        [Required]
        public decimal ScourDepth { get; set; }

        [MaxLength(350)]
        [Required]
        public string ScourDepthRemarks { get; set; }

          [MaxLength(550)]
        [Display(Name = "Design Remarks")]
        public string DesignRemarks { get; set; }

        // TODO : add platform general datas
        public ICollection<DesignWaterDepthDto> WaterDepth { get; set; }
        public ICollection<DesignWaveRecordDto> WaveRecord { get; set; }
        public ICollection<DesignWindRecordDto> WindRecord { get; set; }
        public ICollection<DesignSeismicDataDto> SeismicData { get; set; }
        public ICollection<CurrentDataDto> CurrentData { get; set; }
        public ICollection<PileCapacityDataDto> PileCapacityData { get; set; }
        public ICollection<CorrosionAllowanceDataDto> CorrosionAllowanceData { get; set; }
        public ICollection<MarineGrowthDataDto> MarineGrowthDatas { get; set; }
    }

    public class DesignWaterDepthDto
    {
        public int ID { get; set; }
        [MaxLength(300)]
        [Required]
        public string Description { get; set; }
        [Display(Name ="1 year return period (ft)")]
        public decimal? Year5 { get; set; }
        [Display(Name ="10 year return period (ft)")]
        public decimal? Year10 { get; set; }
        [Display(Name ="100 year return period (ft)")]
        public decimal? Year100 { get; set; }
        [Display(Name ="1000 year return period (ft)")]
        public decimal? Year1000 { get; set; }
        public int PlatformId { get; set; }

        public static string[] Options
        {
            get
            {
                return new string[] { WaterDepthDescription.LAT, WaterDepthDescription.StormSurge, WaterDepthDescription.HAT };
            }
        }

    }

    public class PileCapacityDataDto
    {
        public int ID { get; set; }
        [MaxLength(300)]
        [Required]
        public string Description { get; set; }
        public double Depth { get; set; }
        public double UltimatePileCapacity { get; set; }
        public int PlatformId { get; set; }

    }

    public class CorrosionAllowanceDataDto
    {
        public int ID { get; set; }
        [Required]
        public string Elevation { get; set; }
        [Required]
        public double CorrosionAllowance { get; set; }

        public int PlatformId { get; set; }

    }
    public class MarineGrowthDataDto
    {
        public int ID { get; set; }

        [MaxLength(250)]
        [Required]
        public string Level { get; set; }
        [Display(Name ="Elevation (ft)")]
        [Required]
        public string Elevation { get; set; }
        [Display(Name ="Thickness (mm)")]
        public decimal Thickness { get; set; }
        public int PlatformId { get; set; }

    }


    public class DesignSeismicDataDto
    {

        public int ID { get; set; }
        //private double _Dle;
        //private double _Sle;

        //public double Dle { get => _Dle; set => _Dle = value; }
        //public double Sle { get => _Sle; set => _Sle = value; }
        [Required]
        public string Condition { get; set; }
        [Required]
        [Display(Name ="PGA (g)")]
        public double PGA { get; set; }

        public int PlatformId { get; set; }


    }

    public class DesignWindRecordDto
    {
        public int ID { get; set; }

        [MaxLength(250)]
        [Required]
        public string Condition { get; set; }
        [Required]
        public double Velocity { get; set; }
        public PlatformViewModel Platform { get; set; }

    }

    public class DesignWaveRecordDto
    {
        public int ID { get; set; }

        [MaxLength(300)]
        [Required]
        public string Description { get; set; }
        
        [Display(Name ="1 year return period (ft)")]
        public decimal? Year5 { get; set; }
        [Display(Name ="10 year return period (ft)")]
        public decimal? Year10 { get; set; }
        [Display(Name ="100 year return period (ft)")]
        public decimal? Year100 { get; set; }
        [Display(Name ="1000 year return period (ft)")]
        public decimal? Year1000 { get; set; }
        public int PlatformId { get; set; }


        public static string[] Optios
        {
            get
            {
                return new string[] { WaveRecordDescriptions.HMax, WaveRecordDescriptions.TMax };
            }
        }

    }

   
}