using System.Globalization;

namespace HCML.Mechanical.Constant
{
    public sealed class InspectionArtDf
    {
        public static readonly InspectionThinningDf[] InspectionThinningDfs = new InspectionThinningDf[]
        {
            new InspectionThinningDf()
            {
                ArtMin = 0.00M, ArtMax = 0.08M, E0 = 1, D1 = 1, C1 = 1, B1 = 1, A1 = 1, D2 = 1, C2 = 1, B2 = 1, A2 = 1,
                D3 = 1, C3 = 1, B3 = 1, A3 = 1, D4 = 1, C4 = 1, B4 = 1, A4 = 1, D5 = 1, C5 = 1, B5 = 1, A5 = 1, D6 = 1,
                C6 = 1, B6 = 1, A6 = 1
            },
            new InspectionThinningDf()
            {
                ArtMin = 0.08M, ArtMax = 0.10M, E0 = 2, D1 = 2, C1 = 1, B1 = 1, A1 = 1, D2 = 1, C2 = 1, B2 = 1, A2 = 1,
                D3 = 1, C3 = 1, B3 = 1, A3 = 1, D4 = 1, C4 = 1, B4 = 1, A4 = 1, D5 = 1, C5 = 1, B5 = 1, A5 = 1, D6 = 1,
                C6 = 1, B6 = 1, A6 = 1
            },
            new InspectionThinningDf()
            {
                ArtMin = 0.10M, ArtMax = 0.12M, E0 = 6, D1 = 5, C1 = 3, B1 = 2, A1 = 1, D2 = 4, C2 = 2, B2 = 1, A2 = 1,
                D3 = 3, C3 = 1, B3 = 1, A3 = 1, D4 = 2, C4 = 1, B4 = 1, A4 = 1, D5 = 2, C5 = 1, B5 = 1, A5 = 1, D6 = 1,
                C6 = 1, B6 = 1, A6 = 1
            },
            new InspectionThinningDf()
            {
                ArtMin = 0.12M, ArtMax = 0.14M, E0 = 20, D1 = 17, C1 = 10, B1 = 6, A1 = 1, D2 = 13, C2 = 6, B2 = 1,
                A2 = 1, D3 = 10, C3 = 3, B3 = 1, A3 = 1, D4 = 7, C4 = 2, B4 = 1, A4 = 1, D5 = 5, C5 = 1, B5 = 1, A5 = 1,
                D6 = 4, C6 = 1, B6 = 1, A6 = 1
            },
            new InspectionThinningDf()
            {
                ArtMin = 0.14M, ArtMax = 0.16M, E0 = 90, D1 = 70, C1 = 50, B1 = 20, A1 = 3, D2 = 50, C2 = 20, B2 = 4,
                A2 = 1, D3 = 40, C3 = 10, B3 = 1, A3 = 1, D4 = 30, C4 = 5, B4 = 1, A4 = 1, D5 = 20, C5 = 2, B5 = 1,
                A5 = 1, D6 = 14, C6 = 1, B6 = 1, A6 = 1
            },
            new InspectionThinningDf()
            {
                ArtMin = 0.16M, ArtMax = 0.18M, E0 = 250, D1 = 200, C1 = 130, B1 = 70, A1 = 7, D2 = 170, C2 = 70,
                B2 = 10, A2 = 1, D3 = 130, C3 = 35, B3 = 3, A3 = 1, D4 = 100, C4 = 15, B4 = 1, A4 = 1, D5 = 70, C5 = 7,
                B5 = 1, A5 = 1, D6 = 50, C6 = 3, B6 = 1, A6 = 1
            },
            new InspectionThinningDf()
            {
                ArtMin = 0.18M, ArtMax = 0.20M, E0 = 400, D1 = 300, C1 = 210, B1 = 110, A1 = 15, D2 = 290, C2 = 120,
                B2 = 20, A2 = 1, D3 = 260, C3 = 60, B3 = 5, A3 = 1, D4 = 180, C4 = 20, B4 = 2, A4 = 1, D5 = 120,
                C5 = 10, B5 = 1, A5 = 1, D6 = 100, C6 = 6, B6 = 1, A6 = 1
            },
            new InspectionThinningDf()
            {
                ArtMin = 0.20M, ArtMax = 0.25M, E0 = 520, D1 = 450, C1 = 290, B1 = 150, A1 = 20, D2 = 350, C2 = 170,
                B2 = 30, A2 = 2, D3 = 240, C3 = 80, B3 = 6, A3 = 1, D4 = 200, C4 = 30, B4 = 2, A4 = 1, D5 = 150,
                C5 = 15, B5 = 2, A5 = 1, D6 = 120, C6 = 7, B6 = 1, A6 = 1
            },new InspectionThinningDf()
            {
                ArtMin = 0.25M, ArtMax = 0.30M, E0 = 650, D1 = 550, C1 = 400, B1 = 200, A1 = 30, D2 = 400, C2 = 200,
                B2 = 40, A2 = 4, D3 = 320, C3 = 110, B3 = 9, A3 = 2, D4 = 240, C4 = 50, B4 = 4, A4 = 2, D5 = 180,
                C5 = 25, B5 = 3, A5 = 2, D6 = 150, C6 = 10, B6 = 2, A6 = 2
            },new InspectionThinningDf()
            {
                ArtMin = 0.30M, ArtMax = 0.35M, E0 = 750, D1 = 650, C1 = 550, B1 = 300, A1 = 80, D2 = 600, C2 = 300,
                B2 = 80, A2 = 10, D3 = 540, C3 = 150, B3 = 20, A3 = 5, D4 = 440, C4 = 90, B4 = 10, A4 = 4, D5 = 350,
                C5 = 70, B5 = 6, A5 = 4, D6 = 280, C6 = 40, B6 = 5, A6 = 4
            },new InspectionThinningDf()
            {
                ArtMin = 0.35M, ArtMax = 0.40M, E0 = 900, D1 = 800, C1 = 700, B1 = 400, A1 = 130, D2 = 700, C2 = 400,
                B2 = 120, A2 = 30, D3 = 600, C3 = 200, B3 = 50, A3 = 10, D4 = 500, C4 = 140, B4 = 20, A4 = 8, D5 = 400,
                C5 = 110, B5 = 10, A5 = 8, D6 = 350, C6 = 90, B6 = 9, A6 = 8
            },new InspectionThinningDf()
            {
                ArtMin = 0.40M, ArtMax = 0.45M, E0 = 1050, D1 = 900, C1 = 810, B1 = 500, A1 = 200, D2 = 800, C2 = 500,
                B2 = 160, A2 = 40, D3 = 700, C3 = 270, B3 = 60, A3 = 20, D4 = 600, C4 = 200, B4 = 30, A4 = 15, D5 = 500,
                C5 = 160, B5 = 20, A5 = 15, D6 = 400, C6 = 130, B6 = 20, A6 = 15
            },new InspectionThinningDf()
            {
                ArtMin = 0.45M, ArtMax = 0.50M, E0 = 1200, D1 = 1100, C1 = 970, B1 = 600, A1 = 270, D2 = 1000, C2 = 600,
                B2 = 200, A2 = 60, D3 = 900, C3 = 360, B3 = 80, A3 = 40, D4 = 800, C4 = 270, B4 = 50, A4 = 40, D5 = 700,
                C5 = 210, B5 = 40, A5 = 40, D6 = 600, C6 = 180, B6 = 40, A6 = 40
            },new InspectionThinningDf()
            {
                ArtMin = 0.50M, ArtMax = 0.55M, E0 = 1350, D1 = 1200, C1 = 1130, B1 = 700, A1 = 350, D2 = 1100, C2 = 750,
                B2 = 300, A2 = 100, D3 = 1000, C3 = 500, B3 = 130, A3 = 90, D4 = 900, C4 = 350, B4 = 100, A4 = 90, D5 = 800,
                C5 = 260, B5 = 90, A5 = 90, D6 = 700, C6 = 240, B6 = 90, A6 = 90
            },new InspectionThinningDf()
            {
                ArtMin = 0.55M, ArtMax = 0.60M, E0 = 1500, D1 = 1400, C1 = 1250, B1 = 850, A1 = 500, D2 = 1300, C2 = 900,
                B2 = 400, A2 = 230, D3 = 1200, C3 = 620, B3 = 250, A3 = 210, D4 = 100, C4 = 450, B4 = 220, A4 = 210, D5 = 900,
                C5 = 360, B5 = 210, A5 = 210, D6 = 800, C6 = 300, B6 = 210, A6 = 210
            },new InspectionThinningDf()
            {
                ArtMin = 0.60M, ArtMax = decimal.MaxValue, E0 = 1900, D1 = 1700, C1 = 1400, B1 = 1000, A1 = 700, D2 = 1600, C2 = 1105,
                B2 = 670, A2 = 530, D3 = 1300, C3 = 880, B3 = 550, A3 = 500, D4 = 1200, C4 = 700, B4 = 530, A4 = 500, D5 = 1100,
                C5 = 640, B5 = 500, A5 = 500, D6 = 1000, C6 = 600, B6 = 500, A6 = 500
            }
        };
    }

    public interface IDfValue
    {
          decimal GetValue(object sender, string effectivenessOfInspection);
    }
    public sealed class InspectionThinningDf  : IDfValue
    {
        //ART Min (>=)	ART Max (<)
        //E0 D1	C1	B1	A1	D2	C2	B2	A2	D3	C3	B3	A3	D4	C4	B4	A4	D5	C5	B5	A5	D6	C6	B6	A6

        public decimal ArtMin { get; set; }
        public decimal ArtMax { get; set; }
        public decimal E0 { get; set; }

        public decimal D1 { get; set; }
        public decimal C1 { get; set; }
        public decimal B1 { get; set; }
        public decimal A1 { get; set; }

        public decimal D2 { get; set; }
        public decimal C2 { get; set; }
        public decimal B2 { get; set; }
        public decimal A2 { get; set; }

        public decimal D3 { get; set; }
        public decimal C3 { get; set; }
        public decimal B3 { get; set; }
        public decimal A3 { get; set; }

        public decimal D4 { get; set; }
        public decimal C4 { get; set; }
        public decimal B4 { get; set; }
        public decimal A4 { get; set; }

        public decimal D5 { get; set; }
        public decimal C5 { get; set; }
        public decimal B5 { get; set; }
        public decimal A5 { get; set; }

        public decimal D6 { get; set; }
        public decimal C6 { get; set; }
        public decimal B6 { get; set; }
        public decimal A6 { get; set; }

        public   decimal GetValue(object sender, string effectivenessOfInspection)
        {
            decimal res = 0M;
            if (sender is null)
                return res;
            var  prop =  sender.GetType().GetProperty(effectivenessOfInspection);
            if (prop != null)
                res = decimal.Parse(prop.GetValue(sender, null).ToString(), NumberStyles.Any, CultureInfo.CurrentCulture);
            return res;
        }



    }
}