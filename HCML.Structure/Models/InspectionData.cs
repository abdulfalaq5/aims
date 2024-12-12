using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using HCML.Structure.ViewModels;

namespace HCML.Structure.Models
{
    public class InspectionData
    {
        public int InspectionDataID { get; set; }
        [MaxLength(300)]
        public string InspectionLevel { get; set; }
        public int InspectionYear { get; set; }

        public bool IsActive { get; set; }

        public int PlatformId { get; set; }

        public virtual Platform Platform { get;set;}

        public ICollection<InspectionDataMarineGrowth> MarineGrowths { get; set; }
        public ICollection<InspectionDataAnodeSurvey> AnodeSuveries { get; set; }
        public ICollection<InspectionDataCathodicProtection> CathodicProtections { get; set; }
        public ICollection<InspectionDataScourSurvey> ScourSurveys { get; set; }
        public ICollection<InspectionDataWallThicknes> WallThicknes { get; set; }

        [MaxLength(1000)]
        public string MechanicalDamage { get; set; }
        [MaxLength(1000)]
        public string FloodedMembers { get; set; }

        [MaxLength(1000)]
        public string Crack { get; set; }


        public int NumOfMechanicalDamage { get; set; }
        public int NumOfCrack { get; set; }

        public int NumOfFloodedMembers { get; set; }

         [MaxLength(550)]
        public string InspectionRemarks { get;set;}

        public decimal AverageCathodicProtection
        {
            get
            {
                if(CathodicProtections==null)
                    return 0M;
                var avgs = CathodicProtections.Select(x=> new InspectionDataCathodicProtectionDto()
                {
                    RPReadingMax = x.RPReadingMax,
                    RPReadingMin = x.RPReadingMin
                }).ToList();
                var avg = Math.Round(avgs.Average(x => x.AvgReading), 2);
                return avg;
                // var avg = CathodicProtections.Select(x=> new InspectionDataCathodicProtectionDto())
                // var avgReadingMax = CathodicProtections.Average(d=> d.RPReadingMax??0 );
                // var avgReadingMin = CathodicProtections.Average(d=> d.RPReadingMin ??0);
                // return avgReadingMax+avgReadingMin;
            }
        }
    }
}