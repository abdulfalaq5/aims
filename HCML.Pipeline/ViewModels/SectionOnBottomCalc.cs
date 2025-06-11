using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace HCML.Pipeline.ViewModels
{
    public class SectionOnBottomCalc
    {
        private const decimal ConcreteDensity = 3043M;
        private const decimal SeaWaterDensity = 1025M;
        private const decimal SteelPipeDensity = 7849.0M;
        private readonly decimal SafetyFactor = 1.1M;
        private const decimal AccelerationOfGravity = 9.8M;

        private PipelineViewModel pipeline;
        private PipelineSectionViewModel pipelineSection;

        public SectionOnBottomCalc(PipelineSectionViewModel pipelineSection)
        {
            this.pipelineSection = pipelineSection;

            this.pipeline = pipelineSection.Pipeline;
            SafetyFactor = pipelineSection.SafetyFactorDPOP;
        }
        public decimal OutsideDiameterInc
        {
            get
            {
                if (pipeline == null)
                    return 0;
                return pipeline.OutsideDiameter * 0.0254M;
            }
        }
        public decimal InternalDiameter
        {
            get
            {
                if (pipeline == null)
                    return 0;
                return (OutsideDiameterInc - (2 * (pipelineSection.NominalThickness * 0.0254M)));
            }
        }
        public decimal ConcreteThickness
        {
            get
            {
                if (pipeline != null)
                    return  pipelineSection.ConcreteCoatingThickness * 0.0254M;
                
                return 0;
            }
        }
        public decimal OdIncludingConcrete
        {
            get
            {
                return OutsideDiameterInc + (2 * ConcreteThickness);
            }
        }
        public decimal Stability()
        {
            decimal outsidediameterInc = pipeline.OutsideDiameter * 0.0254M;
            decimal internaldiameter = outsidediameterInc - (2 * (pipelineSection.NominalThickness * 0.0254M));
            decimal concreteThickness = pipelineSection.ConcreteCoatingThickness * 0.0254M;
            decimal odincludeconcretecoating = outsidediameterInc + (2 * concreteThickness);


            return 0;
        }

        public decimal SteelPipeA()
        {
            var power = Math.Pow(decimal.ToDouble(InternalDiameter), 2);
            var res = (3.14 * power) / 4;
            return Math.Round(decimal.Parse(res.ToString(CultureInfo.CurrentCulture)),9);
        }
        public decimal SteelPipeV()
        {
            return SteelPipeA() * pipelineSection.Length;
        }

        public decimal SteelPipeW()
        {
            return  SteelPipeV() * SteelPipeDensity;
        }
        public decimal SteelPipeWS2()
        {
            return SteelPipeW() * AccelerationOfGravity;
        }

        public decimal ConcreteA()
        {
            var power = Math.Pow(decimal.ToDouble(OdIncludingConcrete), 2);
            var res = (3.14 * power) / 4;
            return decimal.Parse(res.ToString(CultureInfo.CurrentCulture));

        }
        public decimal ConcreteV()
        {
            return ConcreteA() * pipelineSection.Length;
        }
        public decimal ConcreteW()
        {
            return ConcreteV() * ConcreteDensity;
        }
        public decimal ConcreteWS2()
        {
            return Math.Round(ConcreteW() * AccelerationOfGravity, 3);
        }
        [Display(Name = "Total Volume (m3)")]
        public decimal TotalVolume
        {
            get
            {
                return SteelPipeV() + ConcreteV();
            }
        }
        [Display(Name = "Total Weight (kg.m/s2)")]
        public decimal TotalWeight
        {
            get
            {
                return SteelPipeWS2() + ConcreteWS2();
            }
        }
        [Display(Name = "b (kg.m/s2)")]
        public decimal b
        {
            get
            {
                return SeaWaterDensity * AccelerationOfGravity * TotalVolume;
            }
        }

        [Display(Name = "Ws (kg.m/s2)")]
        public decimal Ws
        {
            get
            {
                return TotalWeight - b;

            }
        }

        [Display(Name ="Sg")]
        public decimal Sg
        {
            get
            {
                return (Ws + b)/b;
            }
        }

        [Display(Name = "Yw/Sg")]
        [DisplayFormat(DataFormatString ="{0:N3}")]
        public decimal YwSg
        {
            get
            {
                return (SafetyFactor/Sg);
            }
        }

    }
}