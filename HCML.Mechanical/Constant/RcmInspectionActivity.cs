using HCML.Proto;
using System;

namespace HCML.Mechanical.Constant
{
    public class RcmInspectionActivity : InspectionActivities
    {
        protected RcmInspectionActivity(string key, string[] activities) : base(key, activities)
        {

        }

        public RcmInspectionActivity()
        {

        }
        public static RcmInspectionActivity Default = new RcmInspectionActivity("Default", Array.Empty<string>());
        public override InspectionActivities GetActivities(string level)
        {
          return Default;
        }
    }
}