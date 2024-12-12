using HCML.Proto;

namespace HCML.Mechanical.Constant
{
    public class MechanicalStaticInspectionActivity : InspectionActivities
    {
        public MechanicalStaticInspectionActivity()
        {
            
        }
        
        public static MechanicalStaticInspectionActivity UT = new MechanicalStaticInspectionActivity("UT", new[] {
            "UT",
        });
        public static MechanicalStaticInspectionActivity VISUAL = new MechanicalStaticInspectionActivity("VISUAL", new[] {
            "VISUAL",
        });
        public static MechanicalStaticInspectionActivity CUI = new MechanicalStaticInspectionActivity("CUI", new[] {
            "CUI",
        });
        public static MechanicalStaticInspectionActivity Cracking = new MechanicalStaticInspectionActivity("Cracking", new[] {
            "Cracking",
        });
        protected MechanicalStaticInspectionActivity(string key, string[] activities): base(key,activities)
        {
            
        }
 
        public  override InspectionActivities GetActivities(string level)
        {
            switch (level)
            {
                case "UT": return UT;
                case "VISUAL": return VISUAL;
                case "CUI": return CUI;
                case "Cracking": return Cracking;
                default: return UT;
            }
        }
    }
}