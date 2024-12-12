using HCML.Mechanical.ViewModels;

namespace HCML.Mechanical.Constant
{
    public sealed class HcFluidPropertiesTable
    {
        public const string Low2 = "2 (LOW)";
        public const string Low1 = "1 (LOW)";
        public const string Medium2 = "2 (MEDIUM)";

        public static readonly HCFluidPropertiesViewModel[] Properties = new HCFluidPropertiesViewModel[] {
            new HCFluidPropertiesViewModel("C1",Low2,Low1,Medium2,-258,-368,649,0.96M,0.55M,null,16,true),
            new HCFluidPropertiesViewModel("C1-C2",Low2,Low1,Medium2,-258,-368,649,0.3M,0.56M,15.639M,23,true),
            new HCFluidPropertiesViewModel("C2",Low2,Low1,Medium2,-126,-202,959,0.36M,1.04M,20.98M,30,true),
            new HCFluidPropertiesViewModel("C3",Low2,Low1,Medium2,-44,-155,842,0.51M,1.52M,31.12M,44.1M,true),
            new HCFluidPropertiesViewModel("C3-C4",Low2,Low1,Medium2,-44,-155,842,0.52M,1.52M,36.209M,51,true),
            new HCFluidPropertiesViewModel("C4",Low2,Low1,Medium2,25,-105,761,0.56M,2.01M,36.05M,58.12M,true),
            new HCFluidPropertiesViewModel("C5",Low2,Medium2,Medium2,97,-40,588,0.63M,2.49M,null,72.15M,true),
            new HCFluidPropertiesViewModel("C6",Low2,Medium2,Medium2,156,-9,437,0.66M,2.98M,null,96.18M,true),
            new HCFluidPropertiesViewModel("C6-C8",Low2,Medium2,Medium2,109,25,433,0.69M,3.46M,42.702M,100,true),
            new HCFluidPropertiesViewModel("C7",Low2,Medium2,Medium2,108,25,433,0.68M,3.46M,null,100.2M,true),
            new HCFluidPropertiesViewModel("C8",Low2,Medium2,Medium2,157,55,328,0.71M,3.94M,null,144.229M,true),
            new HCFluidPropertiesViewModel("C9",Low2,Medium2,Medium2,302,88,403,0.72M,4.42M,null,128.26M,true),
            new HCFluidPropertiesViewModel("C9-C12",Low2,Medium2,Medium2,300,108,531,0.86M,4M,45.823M,149M,true),
            };

    }

}