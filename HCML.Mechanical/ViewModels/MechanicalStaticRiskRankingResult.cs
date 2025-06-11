using System.ComponentModel.DataAnnotations;
using HCML.Mechanical.Calculator;
using HCML.Mechanical.Models;
using HCML.Proto;

namespace HCML.Mechanical.ViewModels;

public class MechanicalStaticRiskResult
{
    public MechanicalStaticRiskResult(decimal riskRbiDate, string riskCategoryRbiDate, string riskCategoryPlanDate, RiskRanking riskRankingRbiDate, RiskRanking riskRankingPlanDateWithInspection, decimal riskPlanDateWithInspection, RiskRanking riskRankingPlanDate, decimal riskPlanDate)
    {
        RiskRbiDate = riskRbiDate;
        RiskCategoryRbiDate = riskCategoryRbiDate;
        RiskCategoryPlanDate = riskCategoryPlanDate;
        RiskRankingRbiDate = riskRankingRbiDate;
        RiskRankingPlanDateWithInspection = riskRankingPlanDateWithInspection;
        RiskPlanDateWithInspection = riskPlanDateWithInspection;
        RiskRankingPlanDate = riskRankingPlanDate;
        RiskPlanDate = riskPlanDate;
    }
    public void SetMinInspEffectiveRecommendation(RecommendationPofCalculation recommendationPofCalculationpof)
    {
        //get { return new RecommendationPofCalculation(viewModel); }
        MinInspEffectiveRecommendation = recommendationPofCalculationpof;
    }
    public RecommendationPofCalculation MinInspEffectiveRecommendation { get; private set; }

    public void SetPof(CalculatePof pofResult)
    {
        Pof = pofResult;
    }
    public CalculatePof Pof { get; private set; }
    #region RISK_RESULT

    [Display(Name = "Risk ($)")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public decimal RiskRbiDate
    {
        get;
    }

    [Display(Name = "Risk Category")]
    public string RiskCategoryRbiDate
    {
        get;
    }

    [Display(Name = "Risk Category")]
    public string RiskCategoryPlanDate
    {
        get
        ;
    }

    [Display(Name = "Risk Ranking")]
    public RiskRanking RiskRankingRbiDate
    {
        get
        ;
    }

    [Display(Name = "Risk Ranking")]
    public RiskRanking RiskRankingPlanDateWithInspection
    {
        get
        ;
    }

    [Display(Name = "Risk ($)")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public decimal RiskPlanDateWithInspection
    {
        get
        ;
    }

    [Display(Name = "Risk Ranking")]
    public RiskRanking RiskRankingPlanDate
    {
        get
        ;
    }

    [Display(Name = "Risk ($)")]
    [DisplayFormat(DataFormatString = "{0:N2}")]
    public decimal RiskPlanDate
    {
        get
        ;
    }
    #endregion

    public void SetCof(CalculateCof calculateCof)
    {
        this.Cof = calculateCof;
    }

    public CalculateCof Cof { get; private set; }

    public InternalThinningPofCalculation InternalThinningPofCalculation
    {
        get; private set;
    }

    public void SetInternalThinningPofCalculation(InternalThinningPofCalculation internalThinningPofCalculation)
    {
        InternalThinningPofCalculation = internalThinningPofCalculation;
    }


    public ExternalThinningPofCalculation ExternalThinningPofCalculation
    {
        get;
        private set;
    }

    public void SetExternalThinningPofCalculation(ExternalThinningPofCalculation externalThinningPofCalculation)
    {
        ExternalThinningPofCalculation=externalThinningPofCalculation;
    }

    public CrackingPofCalculation CrackingPofCal
    {
        get ; private set;
    }

    public void SetCrackingPofCal(CrackingPofCalculation crackingPofCal)
    {
        CrackingPofCal = crackingPofCal;
    }

    public MechanicalFatiguePofCalculation MechanicalFatiquePofCal
    {
        get ;
        private set;
    }

    public void SetMechanicalFatiquePofCal(MechanicalFatiguePofCalculation mechanicalFatiquePofCal)
    {
        MechanicalFatiquePofCal = mechanicalFatiquePofCal;
    }
}