using System.Globalization;
using HCML.Mechanical.Constants;

namespace HCML.Mechanical.Constant
{
    public sealed class CrackingArtDf
    {
        public static readonly CrackingDf[] CrackingDfs =
            new CrackingDf[]
            {
                new CrackingDf() {
                    SVI = 0, E0 = 0,D1 = 0, C1 = 0,B1 = 0,A1 = 0, D2 = 0,C2 = 0,B2 = 0,A2 = 0,D3 = 0,C3 = 0,B3 = 0,A3 = 0,D4 = 0,C4 = 0,B4 = 0,A4 = 0, D5 = 0,C5 = 0,B5 = 0,A5 = 0,D6 = 0,C6 = 0,B6 = 0,A6 = 0
                },
                new CrackingDf() {
                    SVI = 1, E0 = 1,D1 = 1, C1 = 1,B1 = 1,A1 = 1, D2 = 1,C2 = 1,B2 = 1,A2 = 1,D3 = 1,C3 = 1,B3 = 1,A3 = 1,D4 = 1,C4 = 1,B4 = 1,A4 = 1, D5 = 1,C5 = 1,B5 = 1,A5 = 1,D6 = 1,C6 = 1,B6 = 1,A6 = 1
                },
                new CrackingDf() {
                    SVI = 10, E0 = 10,D1 = 8, C1 = 3,B1 = 1,A1 = 1, D2 = 6,C2 = 2,B2 = 1,A2 = 1,D3 = 4,C3 = 1,B3 = 1,A3 = 1,D4 = 2,C4 = 1,B4 = 1,A4 = 1, D5 = 1,C5 = 1,B5 = 1,A5 = 1,D6 = 1,C6 = 1,B6 = 1,A6 = 1
                },
                new CrackingDf() {
                    SVI = 50, E0 = 50,D1 = 40, C1 = 17,B1 = 5,A1 = 3, D2 = 30,C2 = 10,B2 = 2,A2 = 1,D3 = 20,C3 = 5,B3 = 1,A3 = 1,D4 = 10,C4 = 2,B4 = 1,A4 = 1, D5 = 5,C5 = 1,B5 = 1,A5 = 1,D6 = 1,C6 = 1,B6 = 1,A6 = 1
                },
                new CrackingDf() {
                    SVI = 100,E0 = 100,D1 = 80, C1 = 33,B1 = 10,A1 = 5, D2 = 60,C2 = 20,B2 = 4,A2 = 1,D3 = 40,C3 = 10,B3 = 2,A3 = 1,D4 = 20,C4 = 5,B4 = 1,A4 = 1, D5 = 10,C5 = 2,B5 = 1,A5 = 1,D6 = 5,C6 = 1,B6 = 1,A6 = 1
                },
                new CrackingDf() {
                    SVI = 500,E0 = 500,D1 = 400, C1 = 170,B1 = 50,A1 = 25, D2 = 300,C2 = 100,B2 = 20,A2 = 5,D3 = 200,C3 = 50,B3 = 8,A3 = 1,D4 = 100,C4 = 25,B4 = 2,A4 = 1, D5 = 50,C5 = 10,B5 = 1,A5 = 1,D6 = 25,C6 = 5,B6 = 1,A6 = 1
                },
                new CrackingDf() {
                    SVI = 1000,E0 = 1000,D1 = 800, C1 = 330,B1 = 100,A1 = 50, D2 = 600,C2 = 200,B2 = 40,A2 = 10,D3 = 400,C3 = 100,B3 = 16,A3 = 2,D4 = 200,C4 = 50,B4 = 5,A4 = 1, D5 = 100,C5 = 25,B5 = 2,A5 = 1,D6 = 50,C6 = 10,B6 = 1,A6 = 1
                },new CrackingDf() {
                    SVI = 5000,E0 = 5000,D1 = 4000, C1 = 1670,B1 = 500,A1 = 250, D2 = 3000,C2 = 1000,B2 = 250,A2 = 50,D3 = 2000,C3 = 500,B3 = 80,A3 = 10,D4 = 1000,C4 = 250,B4 = 25,A4 = 2, D5 = 500,C5 = 125,B5 = 5,A5 = 1,D6 = 250,C6 = 50,B6 = 2,A6 = 1
                }

            };

    }

    public sealed class CrackingDf : IDfValue
    {
        // SVI	E0	D1	C1	B1	A1	D2	C2	B2	A2	D3	C3	B3	A3	D4	C4	B4	A4	D5	C5	B5	A5	D6	C6	B6	A6

        public decimal SVI { get; set; }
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