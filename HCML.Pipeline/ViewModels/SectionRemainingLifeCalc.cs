using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection.PortableExecutable;

namespace HCML.Pipeline.ViewModels
{
    public class SectionRemainingLifeCalc
    {
        public SectionRemainingLifeCalc(PipelineViewModel pipeline, PipelineSectionViewModel pipelineSection)
        {
            Pipeline = pipeline;
            PipelineSection = pipelineSection;
        }
        public SectionRemainingLifeCalc(PipelineViewModel pipeline, PipelineSectionOperationViewModel pipelineSection)
        {
            Pipeline = pipeline;
            PipelineSection = new PipelineSectionViewModel()
            {
                PercentDepth = pipelineSection.PercentDepth,


            };
        }
        private PipelineViewModel Pipeline;
        private PipelineSectionViewModel PipelineSection;

        #region rlCAL
        [Display(Name = "Prediction Max. Depth of Corrosion Area (d), mm")]
        [DisplayFormat(DataFormatString = "{0:N3}")]
        public decimal PredictionMaxDepthOfCorrArea
        {
            get
            {
                decimal res = MaxDepthOfCorrArea + (PipelineSection.CorrosionRate * PipelineSection.PredictionYear);
                return res;
            }
        }

        [Display(Name = "Prediction Corrosion Length (L), mm")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal PredictionCorrosionLength
        {
            get
            {
                decimal res = PipelineSection.MetalLossLength+(0*PipelineSection.PredictionYear);
                return res;
            }
        }
        [Display(Name = "d/t")]
        [DisplayFormat(DataFormatString = "{0:N4}", ApplyFormatInEditMode = true)]
        public decimal PredictionDT
        {
            get
            {
                if(NominalThickness==0)
                    return 0;
                decimal res = PredictionMaxDepthOfCorrArea/NominalThickness;
                return res;
            }
        }
        [Display(Name = "Z")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal PredictionZ
        {
            get
            {
                decimal diameter=0M;
                if(Pipeline != null)
                    diameter = Pipeline.OutsideDiameter;
                decimal pembagi= (diameter*25.4M) *NominalThickness;
                if (pembagi == 0)
                    return 0;
                double utama = Math.Pow((double)PredictionCorrosionLength, 2);
                decimal res = (decimal)utama / pembagi;
                return res;
            }
        }

        [Display(Name = "M")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal PredictionM
        {
            get
            {
                double utama = 1+ (0.8 * (double)PredictionZ);
                double res = Math.Pow(utama,0.5);
                return (decimal)res;
            }
        }

        [Display(Name = "Sf (bar)")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal PredictionSfBar
        {
            get
            {
                if (Pipeline == null)
                    return 0;
                decimal res=0;
                if(PredictionZ<=20)
                {
                    decimal sd = 1M - (((2M / 3M)*PredictionDT)/CalculationM);
                    res = (1.1M * ( Pipeline.SMYS* 0.06894757M) *(((1M-(2M/3M)*PredictionDT))/sd));
                }
                else
                {
                    var sd = 1.1M*(Pipeline.SMYS * 0.06894757M)*(1M-PredictionDT);
                    res=sd;
                }
                return res;
            }
        }

        [Display(Name = "Pf (bar)")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal PredictionPfBar
        {
            get
            {
                if(Pipeline==null)
                    return 0;
                decimal pembagi = (Pipeline.OutsideDiameter * 25.4M);
                if(pembagi==0)
                    return 0;

                decimal res = (2M*PredictionSfBar*NominalThickness)/pembagi;
                return res;
            }
        }

        [Display(Name = "Ps (bar)")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal PredictionPsBar
        {
            get
            {
                decimal pembagi = (PipelineSection.SafetyFactor);
                if (pembagi == 0)
                    return 0;

                decimal res = (PredictionPfBar) / pembagi;
                return res;
            }
        }


        [Display(Name = "ERF")]
        [DisplayFormat(DataFormatString = "{0:N3}", ApplyFormatInEditMode = true)]
        public decimal PredictionErf
        {
            get
            {
                decimal pembagi = (PredictionPsBar);
                if (pembagi == 0 || Pipeline==null)
                    return 0;

                decimal res = (Pipeline.MAOP * 0.06894757M) / pembagi;
                return res;
            }
        }
        [Display(Name = "Flaw Acceptable")]
        public string PredictionFlawAcceptable
        {
            get
            {
                if(PredictionDT<=0.8M && PredictionErf<=1)
                    return "Flaw Acceptable";
                else
                    return "Flaw Not Acceptable";
            }
        }

        public decimal CalculationZ
        {
            get
            {
                if (Pipeline == null)
                    return 0;
                decimal r = 0;
                var pembagi = (Pipeline.OutsideDiameter*25.4M)*NominalThickness;
                if(pembagi==0)
                    return 0;
                var bagi= (double)Math.Pow( (double)PipelineSection.MetalLossLength,2) /(double)pembagi;
                r=(decimal)bagi;
                return r;
            }
        }
        public decimal CalculationM
        {
            get
            {
                 var d= (1+(0.8M * CalculationZ ));
                var result = Math.Pow((double)d,0.5);
                decimal r=(decimal)result;
                return r;
            }
        }

        [Display(Name = "Nom. Thickness (t), mm")]
        [DisplayFormat(DataFormatString = "{0:N3}")]
        public decimal NominalThickness
        {
            get
            {
                decimal res = 0;
                if (PipelineSection != null)
                {
                    if (PipelineSection.NominalThickness > 0M)
                        res = PipelineSection.NominalThickness * 25.4M;
                }
                return res;
            }
        }

        [Display(Name = "Max. Depth of Corrosion Area (d), mm")]
        [DisplayFormat(DataFormatString = "{0:N3}")]
        public decimal MaxDepthOfCorrArea
        {
            get
            {
               // decimal res = (PipelineSection.PercentDepth * Math.Round(NominalThickness,2)) /100;
                decimal res = NominalThickness - PipelineSection.MinActualThickness;
                return res;
            }
        }

        //[Display(Name = "Corrosion Rate (mm/year)")]
        //[DisplayFormat(DataFormatString = "{0:N2}", ApplyFormatInEditMode = true)]
        //public decimal CorrosionRate
        //{
        //    get
        //    {
        //        decimal res = 0;
        //        if (Pipeline!=null && PipelineSection != null)
        //        {
        //            if ((PipelineSection.InspectionYear - Pipeline.YearBuild) > 0)
        //                res = MaxDepthOfCorrArea / ((PipelineSection.InspectionYear ?? 0)  - Pipeline.YearBuild);
        //        }
        //        return res;
        //    }
        //}

        [Display(Name = "Corrosion Rate (in/year)")]
        [DisplayFormat(DataFormatString = "{0:N6}", ApplyFormatInEditMode = true)]
        public decimal CorrosionRateInch
        {
            get
            {
                decimal res = PipelineSection.CorrosionRate / 25.4M;
                return res;
            }
        }


        #endregion
    }
}