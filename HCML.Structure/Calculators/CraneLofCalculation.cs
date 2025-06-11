using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System.Linq;

namespace HCML.Structure.Calculators
{
    public sealed class CraneLofCalculation : ICraneCalculation
    {

        //private CraneMethodologyViewModel _methodologyViewModel;

        //public CraneMethodologyViewModel Methodology
        //{
        //    get { return _methodologyViewModel; }
        //}

        private ICraneLofCriteria _craneLofCriteria;

        public CraneLofCalculation( ICraneLofCriteria lofCriteria)
        {
            _craneLofCriteria = lofCriteria;
        }

        public CraneRbiResultViewModel Result(CraneRbiResultViewModel model)
        {

            model.SafeWorkingLoad = _craneLofCriteria.SafeWorkingLoadScore;
            model.DynamicCoeficient = _craneLofCriteria.DynamicCoeficientScore;
            model.EnvironmentalData = _craneLofCriteria.EnvironmentalDataScore;

            model.FatiqueDamage = _craneLofCriteria.FatiqueDamageScore;
            model.WallThickness = _craneLofCriteria.WallThicknessScore;
            model.CriticalComponent = _craneLofCriteria.CriticalComponentScore;

            model.SeismicZone = _craneLofCriteria.SeismicZoneScore;
            model.TypeOfInstallation = _craneLofCriteria.TypeOfInstallationScore;
            model.HazardousInventory = _craneLofCriteria.HazardousInventoryScore;

            model.ScoreLofBin = _craneLofCriteria.Score.Bin;
            model.ScoreLofDescription = _craneLofCriteria.Score.Description;

            return model;
        }



       

        

       

    }
}
