namespace HCML.Structure.Constants
{
    public class BracingCombinations
    {
        public const string XBracing = "X Bracing";
        public const string KBracing = "K Bracing";
        public const string HBracing = "H Bracing";
        public const string NoBracing = "No Bracing";
        public const string DiagonalBracing = "Diagonal Bracing";

        public static string[] GetBracings
        {
            get
            {
                return new []{
                    XBracing,DiagonalBracing, KBracing, HBracing, NoBracing
                };
            }
        }
    }

}