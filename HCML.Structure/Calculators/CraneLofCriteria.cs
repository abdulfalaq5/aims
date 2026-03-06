using HCML.Structure.Calculators;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using Serilog;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace HCML.Structure.Calculators
{
    public sealed class CraneLofCriteria : BaseCriteria, ICraneLofCriteria
    {
        public CraneLofCriteria(CraneViewModel crane, CraneMethodologyViewModel craneMethodology) : base(crane, craneMethodology)
        {
            logger = Log.ForContext<CraneCofCriteria>();
        }
        private Tuple<string, int> Empty = Tuple.Create(string.Empty, 1);
        private readonly ILogger logger;

        public CraneMethodologyScoreViewModel Score
        {
            get
            {
                var res = _methodology.CraneMethodologyScore.FirstOrDefault(
                    d => d.AssesmentType == RBIAssesmentType.LOF
                         && d.Lower < TotalLof && d.Upper >= TotalLof);
                if (res != null)
                {
                    logger.Information($"Lof Total:{TotalLof}, Lof Description:{ res.Description}");
                    return res;
                }
                logger.Error($" Methodology score not found for Total :{TotalLof} and AssesmentType :{RBIAssesmentType.LOF}.");
                return CraneMethodologyScoreViewModel.Init().FirstOrDefault(d=> d.AssesmentType== RBIAssesmentType.LOF);

            }
        }

        #region design
        [Display(Name = "Safe Working Load")]
        public Tuple<string, int> SafeWorkingLoad
        {
            get
            {
                int score;
                if (CraneLofCategory.CraneCapacity.TryGetValue(Crane.CraneCapacity, out score))
                    return Tuple.Create(Crane.CraneCapacity, score);

                return Empty;
            }
        }
        [Display(Name = "Dynamic Coeficient")]
        public Tuple<string, int> DynamicCoeficient
        {
            get
            {
                Tuple<string, int> res;

                if (Crane.MaxOffboard == 0)
                    res = Tuple.Create("No data", 5);
                else if (Crane.MaxOffboard == 2M)
                    res = Tuple.Create("Dynamic coefficient offboard lift 2.0", 4);
                else if (Crane.MaxOffboard > 2M && Crane.MaxOffboard < 2.5M)
                    res = Tuple.Create("Dynamic coefficient offboard lift 2.0 - 2.5", 3);
                else if (Crane.MaxOffboard >= 2.5M && Crane.MaxOffboard < 3M)
                    res = Tuple.Create("Dynamic coefficient offboard lift 2.5 - 3.0", 2);
                else if (Crane.MaxOffboard >= 3M)
                    res = Tuple.Create("Dynamic coefficient offboard lift >= 3.0", 1);
                else
                    res = Empty;
                return res;
            }
        }

        public static Tuple<string, int> GetDynamicCoeficient(decimal maxoffboard)
        {
            Tuple<string, int> res;

            if (maxoffboard == 0)
                res = Tuple.Create("No data", 5);
            else if (maxoffboard == 2M)
                res = Tuple.Create("Dynamic coefficient offboard lift 2.0", 4);
            else if (maxoffboard > 2M && maxoffboard < 2.5M)
                res = Tuple.Create("Dynamic coefficient offboard lift 2.0 - 2.5", 3);
            else if (maxoffboard >= 2.5M && maxoffboard < 3M)
                res = Tuple.Create("Dynamic coefficient offboard lift 2.5 - 3.0", 2);
            else if (maxoffboard >= 3M)
                res = Tuple.Create("Dynamic coefficient offboard lift >= 3.0", 1);
            else
                res = Tuple.Create(string.Empty, 0);
            return res;
        }

        [Display(Name = "Environmental Data")]
        public Tuple<string, int> EnvironmentalData
        {
            get
            {
                int score;
                if (CraneLofCategory.EnvironmentalData.TryGetValue(Crane.EnvironmentalData, out score))
                    return Tuple.Create(Crane.EnvironmentalData, score);
                return Empty;
            }
        }


        #region Design



        public int SafeWorkingLoadScore
        {
            get
            {
                int res = 0;
                res = SafeWorkingLoad.Item2 * base._methodology.SafeWorkingLoad;
                return res;
            }
        }

        public int DynamicCoeficientScore
        {
            get
            {
                int res = 0;
                res = DynamicCoeficient.Item2 * _methodology.DynamicCoeficient;

                return res;
            }
        }

        public int EnvironmentalDataScore
        {
            get
            {
                int res = 0;
                res = EnvironmentalData.Item2 * _methodology.DynamicCoeficient;
                return res;
            }
        }
        public int TotalLof
        {
            get
            {
                return TotalDesign + TotalCondition + TotalLoading;
            }
        }
        public int TotalDesign
        {
            get { return SafeWorkingLoadScore + DynamicCoeficientScore + EnvironmentalDataScore; }
        }

        #endregion
        #endregion

        #region condition
        [Display(Name = "Operation History (Fatique Damage)")]
        public Tuple<string, int> FatiqueDamage
        {
            get
            {
                Tuple<string, int> res;
                if (Crane.CalculatedFatiqueDamage < 20M)
                    res = Tuple.Create<string, int>("Fatigue Damage < 20%", 1);
                else if (Crane.CalculatedFatiqueDamage >= 20M && Crane.CalculatedFatiqueDamage < 40M)
                    res = Tuple.Create<string, int>("Fatigue Damage 20% - 40%", 2);
                else if (Crane.CalculatedFatiqueDamage >= 40M && Crane.CalculatedFatiqueDamage < 60M)
                    res = Tuple.Create<string, int>("Fatigue Damage 40% - 60%", 3);
                else if (Crane.CalculatedFatiqueDamage >= 60M && Crane.CalculatedFatiqueDamage < 80M)
                    res = Tuple.Create<string, int>("Fatigue Damage 60% - 80%", 4);
                else if (Crane.CalculatedFatiqueDamage >= 80M)
                    res = Tuple.Create<string, int>("Fatigue Damage > 80%", 5);
                else
                    res = Empty;
                return res;
            }
        }

        [Display(Name = "Wall Thickness")]
        public Tuple<string, int> WallThickness
        {
            get
            {
                var data = Crane.CriticalComponentInspections.FirstOrDefault(d =>
                    d.ComponentName.Equals("overall", StringComparison.OrdinalIgnoreCase));
                if (data != null)
                {
                    int score;
                    if (CraneLofCategory.WallThickness.TryGetValue(data.WallThickness, out score))
                    {
                        return Tuple.Create(data.WallThickness, score);
                    }

                    return Empty;
                }

                return Empty;
            }
        }

        [Display(Name = "Critical Component")]
        public Tuple<string, int> CriticalComponent
        {
            get
            {
                var data = Crane.CriticalComponentInspections.FirstOrDefault(d =>
                     d.ComponentName.Equals("overall", StringComparison.OrdinalIgnoreCase));
                if (data != null)
                {
                    int score;
                    if (CraneLofCategory.Condition.TryGetValue(data.Condition, out score))
                    {
                        return Tuple.Create(data.Condition, score);
                    }

                    return Empty;
                }
                return Empty;
            }

        }


        #region Condition

        public int FatiqueDamageScore
        {
            get
            {
                int res = 0;
                res = FatiqueDamage.Item2 * _methodology.FatiqueDamage;
                return res;
            }
        }

        public int WallThicknessScore
        {
            get
            {
                int res = 0;
                res = WallThickness.Item2 * _methodology.WallThickness;
                return res;
            }
        }

        public int CriticalComponentScore
        {
            get
            {
                int res = 0;
                res = CriticalComponent.Item2 * _methodology.CriticalComponent;
                return res;
            }

        }

        public int TotalCondition
        {
            get
            {
                return FatiqueDamageScore + WallThicknessScore + CriticalComponentScore;
            }
        }

        #endregion
        #endregion

        #region loading
        [Display(Name = "Seismic Zone")]
        public Tuple<string, int> SeismicZone
        {
            get
            {
                Tuple<string, int> res;
                if (Crane.PeakGroundAccelaration < 0.03M)
                    res = Tuple.Create("< 0.03 g or non-seismic zone", 1);
                else if (Crane.PeakGroundAccelaration >= 0.03M && Crane.PeakGroundAccelaration <= 0.10M)
                    res = Tuple.Create("0.03 – 0.10 g", 2);
                else if (Crane.PeakGroundAccelaration >= 0.11M && Crane.PeakGroundAccelaration <= 0.25M)
                    res = Tuple.Create<string, int>("0.11 – 0.25 g", 3);
                else if (Crane.PeakGroundAccelaration >= 0.26M && Crane.PeakGroundAccelaration <= 0.40M)
                    res = Tuple.Create("0.26 – 0.40 g", 4);
                else if (Crane.PeakGroundAccelaration > 0.40M)
                    res = Tuple.Create("> 0.40 g or not seismically designed", 5);
                else
                    res = Empty;
                return res;
            }
        }
        [Display(Name = "Type Of Installation")]
        public Tuple<string, int> TypeOfInstallation
        {
            get
            {
                int score;
                if (CraneLofCategory.TypeOfInstallation.TryGetValue(Crane.TypeOfInstallation, out score))
                {
                    return Tuple.Create(Crane.TypeOfInstallation, score);
                }
                return Empty;
            }
        }

        [Display(Name = "Hazardous Inventory")]
        public Tuple<bool, int> HazardousInventory
        {
            get
            {
                int score;
                if (CraneLofCategory.HazardousInventory.TryGetValue(Crane.HazardousInventory, out score))
                {
                    return Tuple.Create(Crane.HazardousInventory, score);
                }

                return Tuple.Create(false, 0);
            }
        }



        #region Loading

        public int SeismicZoneScore
        {
            get
            {
                int res = 0;
                res = SeismicZone.Item2 * _methodology.SeismicZone;
                return res;
            }
        }

        public int TypeOfInstallationScore
        {
            get
            {
                int res = 0;
                res = TypeOfInstallation.Item2 * _methodology.TypeOfInstallation;
                return res;
            }
        }

        public int HazardousInventoryScore
        {
            get
            {
                int res = 0;
                res = HazardousInventory.Item2 * _methodology.HazardousInventory;
                return res;
            }
        }

        public int TotalLoading
        {
            get
            {
                return SeismicZoneScore + TypeOfInstallationScore + HazardousInventoryScore;
            }
        }

        #endregion



        #endregion
    }
}