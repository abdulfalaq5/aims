namespace HCML.Structure.Constants
{
    public struct GroutePileTypes
    {
        public const string Grouted = "Grouted";
        public const string NotGrouted = "Not Grouted";
        public const string Unknown = "Unknown";

        public static string[] GetGroutedPileTypes
        {
            get
            {
                return new [] {
                    Grouted, NotGrouted, Unknown
                };
            }
        }
    }

}