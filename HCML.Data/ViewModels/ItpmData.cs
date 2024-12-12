using CsvHelper.Configuration.Attributes;

namespace HCML.Data.ViewModels
{
    public class ItpmData
    {
        public ItpmData(string month, decimal all, decimal compliance)
        {
            Month = month;
            All = all;
            Compliance = compliance;
        }

        public string Month { get; set; }
        public decimal All { get; set; }
        public decimal Compliance { get; set; }

        public decimal CompliancePercentage
        {
            get
            {
                if (All == 0)
                    return 0;
                decimal res = (Compliance / All) * 100M;
                return res;
            }
        }


    }

    public class ItpmFileDetail
    {
        public ItpmFileDetail()
        {
        }

        public ItpmFileDetail(string bulan, int tahun, int compliance, int allPM)
        {
            Bulan = bulan;
            Tahun = tahun;
            Compliance = compliance;
            AllPM = allPM;
        }

        [Name("Bulan")]
        public string Bulan { get; set; }
        [Name("Tahun")]
        public int Tahun { get; set; }
        [Name("Compliance")]
        public int Compliance { get; set; }
        [Name("All PM")]
        public int AllPM { get; set; }

    }
}