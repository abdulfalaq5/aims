using System;
using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.ViewModels
{
    public class WaveInDeckDto
    {
        private decimal? _year1;
        private decimal? _year10;
        private decimal? _year100;
        private decimal? _year1000;

        public int ID { get; set; }
        public int PlatformId { get; set; }
        [Display(Name = "Elevation")]
        [MaxLength(350)]
        public string Description { get; set; }
        public DesignWaterDepthDto DesignWaterDepth { get; set; }
        public decimal? Year1
        {
            get
            {
                if (_year1.HasValue)
                    return Math.Round(_year1.Value, 2);
                else
                    return _year1;
            }
             set => _year1 = value;
        }
        public decimal? Year10 { get => _year10.HasValue ? Math.Round(_year10.Value, 2) : _year10;  set => _year10 = value; }
        public decimal? Year100 { get => _year100.HasValue ? Math.Round(_year100.Value, 2) : _year100;  set => _year100 = value; }
        public decimal? Year1000 { get => _year1000.HasValue ? Math.Round(_year1000.Value, 2) : _year1000;  set => _year1000 = value; }



    }
}