using System.Collections.Generic;

namespace HCML.Structure.ViewModels
{
    public class CraneCofCategory
    {
        public static Dictionary<string, string> Categories
        {
            get
            {
                return new Dictionary<string, string>()
                {
                    {"Slight Effect","E"},
                    {"Minor Effect","D"},
                    {"Moderate Effect",	"C"},
                    {"Major Effect","B"},
                    {"Massive Effect","A"},

                };
            }
        }

        public static Dictionary<string,string> Damages
        {
            get
            {
                return new Dictionary<string, string>()
                {
                    { SlightDamage,"E" },
                    { MinorDamage,"D" },
                    { LocalDamage,"C" },
                    { MajorDamage,"B" },
                    { MassiveDamage,"A" },
                };
            }
        }

        public const string SlightEffect = "Slight Effect";
        public const string MinorEffect = "Minor Effect";
        public const string ModerateEffect = "Moderate Effect";
        public const string MajorEffect = "Major Effect";
        public const string MassiveEffect = "Massive Effect";

        public const string SlightDamage = "Slight Damage";
        public const string MinorDamage = "Minor Damage";
        public const string LocalDamage = "Local Damage";
        public const string MajorDamage = "Major Damage";
        public const string MassiveDamage = "Massive Damage";

    }
}