namespace HCML.Structure.Models
{
    public static class PlatformAssessmentBinMapper
    {
        public static string ToLofLetter(int lofBin)
        {
            return lofBin switch
            {
                1 => "A",
                2 => "B",
                3 => "C",
                4 => "D",
                5 => "E",
                _ => string.Empty
            };
        }

        public static int ToCofNumber(string? cofBinLetter)
        {
            return cofBinLetter?.Trim().ToUpperInvariant() switch
            {
                "E" => 1,
                "D" => 2,
                "C" => 3,
                "B" => 4,
                "A" => 5,
                _ => 0
            };
        }
    }
}
