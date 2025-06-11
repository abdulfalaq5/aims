using HCML.Structure.ViewModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace HCML.Structure.Calculators
{
    public sealed class CraneCalculator
    {
        private CraneViewModel _model;
        private CraneCofCriteria _CofCriteria;
        private CraneLofCriteria _LofCriteria;
        private CraneMethodologyViewModel _methodology;
        private ICraneCalculation _LofCalculation;
        private ICraneCalculation _CofCalculation;

        public CraneCalculator(CraneViewModel model, CraneMethodologyViewModel methodology)
        {
            _model = model;
            _methodology = methodology;
            _CofCriteria = new CraneCofCriteria(_model,methodology);
            _LofCriteria = new CraneLofCriteria(model,methodology);
            _LofCalculation = new CraneLofCalculation( _LofCriteria);
            _CofCalculation = new CraneCofCalculation(_CofCriteria);
        }
        public string Title
        {
            get
            {
                return $"{_methodology.Name}/{DateTime.Now.Year}/{string.Format("{0:MMMddHH:mm:ss}", DateTime.Now)}";

            }
        }
        public CraneRbiResultViewModel Result
        {
            get
            {
                var data = new CraneRbiResultViewModel();
                data = _CofCalculation.Result(data);
                data = _LofCalculation.Result(data);
                data.CraneID=_model.ID;
                data.SetCrane(_model);
                data.LastInspectionYear = _model.LastInspectionYear??0;
                CraneRbiSummaryViewModel summary = new CraneRbiSummaryViewModel(data);
                foreach(var d in summary.InspectionDataDetails)
                {
                    if(data.CraneRbiResultInspectionDetails == null)
                        data.CraneRbiResultInspectionDetails = new List<CraneRbiResultInspectionDetailsViewModel>(summary.InspectionDataDetails.Count);
                    data.CraneRbiResultInspectionDetails.Add(new CraneRbiResultInspectionDetailsViewModel(d.Scope, d.InspectionInterval));
                }
                data.IsActive=true;
                return data;
            }
        }
    }
}
