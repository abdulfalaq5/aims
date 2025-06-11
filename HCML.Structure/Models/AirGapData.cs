using System.ComponentModel.DataAnnotations;

namespace HCML.Structure.Models
{
    public class AirGapData
    {
        public AirGapData()
        {
            Year1 = "Not Pass";
            Year10 = "Not Pass";
            Year100 = "Not Pass";
            Year1000 = "Not Pass";
        }
        public WaveInDeck WaveData { get; set; }
        [Display(Name ="1")]
        public string Year1 { get;  set; }
        [Display(Name ="10")]
        public string Year10 { get;  set; }
        [Display(Name ="100")]
        public string Year100 { get;  set; }
        [Display(Name ="1000")]
        public string Year1000 { get;  set; }

    }
}