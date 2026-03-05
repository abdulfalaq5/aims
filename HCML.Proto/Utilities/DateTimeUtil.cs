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
                DateTime startDate = new DateTime(supposedDates.Year, supposedDates.Month, 1);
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
                DateTime startDate = new DateTime(supposedDates.Year, supposedDates.Month, 1);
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
            return new DateTime(year, 1, 1);
        }
        public static DateTime EndYear(int year)
        {
            return new DateTime(year, 12, 31, 23, 59, 59);
        }
        public static DateTime CurrentStartYear
        {
            get
            {
                return new DateTime(DateTime.Now.Year, 1, 1);
            }
        }
        public static DateTime CurrentEndYear
        {
            get
            {
                return new DateTime(DateTime.Now.Year, 12, 31, 23, 59, 59);
            }
        }

       
    }
}