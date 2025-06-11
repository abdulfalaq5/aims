using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace HCML.Structure.Models
{
    public class MarineGrowthDataMeasurement
    {
        private decimal _avgActual;

        public string Level { get; set; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal AvgActual { get => Math.Round(_avgActual, 3); set => _avgActual = value; }
        
        [Column(TypeName ="decimal(12,3)")]
        public decimal Allowable { get; set; }

        public decimal RatioActualAllow
        {
            get
            {
                if (Allowable == 0)
                    return 0;
                return Math.Round(AvgActual / Allowable, 3);
            }
        }
    }
}