namespace HCML.Structure.Constants
{
    public struct MarineGrowthTypes
    {
        private const string Level1 = "Level 1";
        private const string Level2 = "Level 2";
        private const string Level3 = "Level 3";

        public static string[] GetMarineGrowthTypes
        {
            get
            {
                return new [] {
                    Level1,Level2,Level3
                };
            }
        }
    }

}