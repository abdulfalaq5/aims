using HCML.Structure.Criteria;
using HCML.Structure.Impacts;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;
using System;

namespace HCML.Structure.Calculators
{
    public class PlatformCalculator
    {
        private PlatformViewModel platform;
        private readonly PlatformMethodology _methodology;

        public CofCategory cofCategory { get; }

        private readonly PlatformCofCalculation cofCaculation;

        public InspectionDataViewModel activeInspection { get; }
        public PlatformLofCalculation lofCalculation { get; }

        private readonly RiskMatrix matrix;


        public PlatformCalculator(PlatformViewModel platformViewModel, PlatformMethodology methodology)
        {
            platform = platformViewModel;
            _methodology = methodology;
            cofCategory = new CofCategory(platform);
            cofCaculation = new PlatformCofCalculation(methodology, platform, cofCategory);
            activeInspection = platform.GetActiveInspection();
            activeInspection.SetPlatform(platform);

            lofCalculation = new PlatformLofCalculation(methodology, platform, activeInspection);
            matrix = new RiskMatrix();
        }

        public AssesmentDataViewModel Result
        {
            get
            {
                AssesmentDataViewModel res = new AssesmentDataViewModel();
                
                // Null check for cofCaculation
                if (cofCaculation != null)
                {
                    res = cofCaculation.Result(res);
                }
                
                // Null check for lofCalculation
                if (lofCalculation != null)
                {
                    res = lofCalculation.Result(res);
                }
                
                // Null check for platform
                if (platform != null)
                {
                    res.Platform = platform;
                    res.PlatformId = platform.PlatformId;
                }

                // Ensure we have valid LofBin and CofBin before getting matrix
                int lofBin = res.LofBin > 0 ? res.LofBin : 1;
                string cofBin = !string.IsNullOrEmpty(res.CofBin) ? res.CofBin : "E";

                var riskLevel = matrix.GetMatrix(lofBin, cofBin);
                var interval = matrix.GetInterval(lofBin, cofBin);

                // Null check for activeInspection
                if (activeInspection != null)
                {
                    res.LastInspectionYear = activeInspection.InspectionYear;
                    res.LastInspectionLevel = activeInspection.InspectionLevel;
                }

                res.L1 = true;
                res.L2 = true;

                // Null check for riskLevel and interval
                if (riskLevel != null)
                {
                    res.RiskLevel = riskLevel.Value;
                }
                
                if (interval != null && !string.IsNullOrEmpty(interval.Value))
                {
                    res.InspectionInterval = interval.Value;
                    
                    // Parse interval value safely
                    if (int.TryParse(interval.Value, out int intervalValue) && intervalValue > 0)
                    {
                        AssesmentDataInspectionDetailDto[] inspectionDetails = new AssesmentDataInspectionDetailDto[intervalValue];
                        int startYear = activeInspection?.InspectionYear ?? DateTime.Now.Year;
                        
                        for (int i = 1; i <= intervalValue; i++)
                        {
                            var inspdetail = new AssesmentDataInspectionDetailDto
                            {
                                Year = startYear + i,
                                Inspected = false,
                                InspectionLevel = "L1"
                            };
                            if (i == intervalValue)
                                inspdetail.InspectionLevel = "L1,L2";

                            inspectionDetails[i - 1] = inspdetail;
                        }
                        res.AssesmentDataInspectionDetails = inspectionDetails;
                    }
                }

                res.IsActive = true;

                return res;
            }
        }

    }
}
