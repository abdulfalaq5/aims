using System;
using System.Globalization;
using NodaTime;

namespace HCML.Utility
{
    public static class DateTimeUtil
    {
        public static DateTime CurrentWeekMonday
        {
            get
            {
                var dow = DateTime.Now.DayOfWeek;
                if(dow== DayOfWeek.Monday)
                    return DateTime.Now;
                else if(dow == DayOfWeek.Tuesday)
                    return DateTime.Now.AddDays(-1);
                else if (dow == DayOfWeek.Wednesday)
                    return DateTime.Now.AddDays(-2);
                else if (dow == DayOfWeek.Thursday)
                    return DateTime.Now.AddDays(-3);
                else if (dow == DayOfWeek.Friday)
                    return DateTime.Now.AddDays(-4);
                else if (dow == DayOfWeek.Saturday)
                    return DateTime.Now.AddDays(-5);
                else if (dow == DayOfWeek.Sunday)
                    return DateTime.Now.AddDays(-6);

                return DateTime.Now;
            }
        }
        public static DateTime NextMonthStartDate
        {
            get
            {
                DateTime supposedDates = DateTime.Now.AddMonths(1);
                //DateTime startDate = DateTime.Parse($"{supposedDates.Month}/01/{supposedDates.Year}", CultureInfo.CurrentCulture);
                DateTime startDate = DateTime.Parse($"01/{supposedDates.Month}/{supposedDates.Year}", CultureInfo.CurrentCulture);
                return startDate;
            }
        }
        public static DateTime NextMonthEndDate
        {
            get
            {
                DateTime endDate = NextMonthStartDate.AddMonths(1).AddDays(-1);// DateTime.Parse($"{supposedDates.Month}/01/{supposedDates.Year}", CultureInfo.CurrentCulture);
                return endDate;
            }
        }
        public static DateTime CurrentMonthStartDate
        {
            get
            {
                DateTime supposedDates = DateTime.Now;
                //DateTime startDate = DateTime.Parse($"{supposedDates.Month}/01/{supposedDates.Year}", CultureInfo.CurrentCulture);
                DateTime startDate = DateTime.Parse($"01/{supposedDates.Month}/{supposedDates.Year}", CultureInfo.CurrentCulture);
                return startDate;
            }
        }

        public static DateTime CurrentMonthEndDate
        {
            get
            {
                DateTime endDate = CurrentMonthStartDate.AddMonths(1).AddDays(-1);// DateTime.Parse($"{supposedDates.Month}/01/{supposedDates.Year}", CultureInfo.CurrentCulture);
                return endDate;
            }
        }
        public static DateTime StartYear(int year)
        {
            DateTime startYear = DateTime.Parse($"01-01-{year}");
            return startYear;
        }
        public static DateTime EndYear(int year)
        {
            //DateTime endyear = DateTime.Parse($"12-31-{year}");
            DateTime endyear = DateTime.Parse($"31-12-{year}");
            return endyear;
        }
        public static DateTime CurrentStartYear
        {
            get
            {
                DateTime startYear = DateTime.Parse($"01-01-{DateTime.Now.Year}");
                return startYear;
                
            }
        }
        public static DateTime CurrentEndYear
        {
            get
            {
                //DateTime endyear = DateTime.Parse($"12-31-{DateTime.Now.Year}");
                DateTime endyear = DateTime.Parse($"31-12-{DateTime.Now.Year}");
                return endyear;
            }
        }

       
    }
}