using HCML.Structure.Criteria;
using HCML.Structure.Impacts;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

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
                res = cofCaculation.Result(res);
                res = lofCalculation.Result(res);
                res.Platform=platform;
                res.PlatformId = platform.PlatformId;

                var riskLevel = matrix.GetMatrix(res.LofBin, res.CofBin);
                var interval = matrix.GetInterval(res.LofBin, res.CofBin);

                
                res.LastInspectionYear = activeInspection.InspectionYear;
                res.LastInspectionLevel = activeInspection.InspectionLevel;

                res.L1 = true;
                res.L2 = true;
                

                res.RiskLevel = riskLevel.Value;
                res.InspectionInterval = interval.Value;
                AssesmentDataInspectionDetailDto[] inspectionDetails = new AssesmentDataInspectionDetailDto[int.Parse(interval.Value)];
                for (int i = 1; i <= int.Parse(interval.Value); i++)
                {
                    var inspdetail = new AssesmentDataInspectionDetailDto
                    {
                        //AssesmentDataID = data.AssesmentDataID,
                        Year = activeInspection.InspectionYear + i,
                        Inspected = false,
                        InspectionLevel = "L1"
                    };
                    if (i == int.Parse(interval.Value))
                        inspdetail.InspectionLevel = "L1,L2";

                    inspectionDetails[i - 1] = inspdetail;
                }
                res.IsActive = true;
                res.AssesmentDataInspectionDetails = inspectionDetails;


                return res;
            }
        }

    }
}
