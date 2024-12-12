namespace HCML.Structure.Constants
{
    public struct PlatformTypes
    {
        public const string JacketPlatform = "Jacket Platform";
        public const string MonopodPlatform = "Monopod Platform";
        public const string BipodPlatform = "Bipod Platform";
        public const string Other = "Other";
        public static string[] GetPlatformTypes
        {
            get
            {
                return new []
                {
                    JacketPlatform, MonopodPlatform, BipodPlatform, Other
                };
            }
        }

    }

}