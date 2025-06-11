using System.Linq;
using HCML.Mechanical.Constants;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HCML.Web.Models.Pipes
{
    public class PsvHtmlHelper
    {
       
        public static SelectList OverPressureDemandCases
        {
            get{ return new SelectList(PsvDropdownlist.OverPressureDemandCases.Select(d=> d.Case));}
        }
        public static SelectList DischargeLocations { get
            {
                return new SelectList(PsvDropdownlist.PsvDischargeLocations);
            } }
        public static SelectList ConditionIfNoProtectionEquipmentIsAvailable
        {
            get
            {
                return new SelectList(PsvDropdownlist.ConditionIfNoProtectionEquipmentIsAvailable);
            }
        }
        public static SelectList LeakTestResult
        {
            get
            {
                return new SelectList(PsvDropdownlist.LeakTestResults);
            }
        }
        public static SelectList PressureTestResult
        {
            get
            {
                return new SelectList(PsvDropdownlist.PressureTestResult);
            }
        }

        public static SelectList PsvInspectionEffectivenesses
        {
            get
            {
                return new SelectList(PsvDropdownlist.PsvInspectionEffectivenesses);
            }
        }

        public static SelectList PsvType
        {
            get
            {
                return new SelectList(PsvDropdownlist.PsvType);
            }
        }

        public static SelectList Severity
        {
            get{ return new SelectList(PsvDropdownlist.Severity);}
        }
    }
}