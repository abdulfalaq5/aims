namespace HCML.Data
{



    public class AimsAppSetting
    {
        public const string SectionName = "AimsAppSetting";

        public string AIMSDBConnectionString { get; set; }
        public static string Authentication { get; set; }

        public string Id { get; set; }
        public string Name{ get; set; }
        public bool UseNewGis { get; set; }
        public string ExistingGisUrl { get; set; }

    }
}