namespace HCML.Structure.Constants
{
    public struct PlatformFunctions
    {
        public const string Flare = "Flare";
        public const string BridgeSupportPlatform = "Bridge Support Platform";
        public const string WellPlatforms = "Well Platforms";
        public const string LoadingPlatform = "Loading Platform";

        public const string JunctionFlowStationPlatforms = "Junction/Flow Station Platforms";
        public const string LivingQuartersPlatforms = "Living Quarters Platforms";
        public const string ProcessCompressionPlatforms = "Process, Compression Platforms";



        public static string[] GetPlatformFunctions
        {
            get
            {
                return new [] {
                Flare,
                BridgeSupportPlatform,
                LoadingPlatform,
                WellPlatforms,
                JunctionFlowStationPlatforms,
                LivingQuartersPlatforms,
                ProcessCompressionPlatforms
            };
            }
        }
    }

}