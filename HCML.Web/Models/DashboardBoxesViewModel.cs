using Aims.Application.Services.GetDashboardBoxes;
using System.Collections.Generic;
using HCML.Web.AnomalyRegisters;

namespace HCML.Web.Models
{

    public class DashboardBoxesViewModel
    {
        private readonly GetDashboardBoxesResult _result;

        public DashboardBoxesViewModel(GetDashboardBoxesResult result)
        {
                _result= result;

                IntegrityStatus = _result.IntegrityStatus;
                Anomalies = _result.Anomalies;
                WellIntegrity = _result.WellIntegrity;

                if (IntegrityStatus != 0)
                {
                    //IntegrityStatusClosed = (100) * (decimal)closed / (decimal)IntegrityStatus;
                    //IntegrityStatusOpen = (100) * (decimal)open / (decimal)IntegrityStatus;
                    //IntegrityStatusInProgress = (100) * (decimal)inprogress / (decimal)IntegrityStatus;

                    IntegrityStatusClosed = _result.IntegrityStatusClosed;
                    IntegrityStatusOpen = _result.IntegrityStatusOpen;
                    IntegrityStatusInProgress = _result.IntegrityStatusInProgress;
                }
        }
        //public DashboardBoxesViewModel(int integrityStatus, int anomalies, int wellIntegrity)
        //{
        //    IntegrityStatus = integrityStatus;
        //    Anomalies = anomalies;
        //    WellIntegrity = wellIntegrity;
        //}

        //public void SetIntegrituStatuses(int open, int inprogress, int closed)
        //{
        //    if (IntegrityStatus != 0)
        //    {
        //        //IntegrityStatusClosed = (100) * (decimal)closed / (decimal)IntegrityStatus;
        //        //IntegrityStatusOpen = (100) * (decimal)open / (decimal)IntegrityStatus;
        //        //IntegrityStatusInProgress = (100) * (decimal)inprogress / (decimal)IntegrityStatus;

        //        IntegrityStatusClosed = closed;
        //        IntegrityStatusOpen = open;
        //        IntegrityStatusInProgress=inprogress;
        //    }

        //}

        public int IntegrityStatus { get; set; }
        public decimal IntegrityStatusClosed { get; private set; }
        public string IntegrityStatusClosedStr
        {
            get
            {
                string s = $"{IntegrityStatusClosed.ToString("N0")} ";
                return s;
            }
        }
        public decimal IntegrityStatusInProgress { get; private set; }
        public string IntegrityStatusInProgressStr
        {
            get
            {
                string s = $"{IntegrityStatusInProgress.ToString("N0")} ";
                return s;
            }
        }
        public decimal IntegrityStatusOpen { get; private set; }

        public string IntegrityStatusOpenStr
        {
            get
            {
                string s = $"{IntegrityStatusOpen.ToString("N0")} ";
                return s;
            }
        }

        public int Anomalies { get; set; }
        public int WellIntegrity { get; set; }
    }
}