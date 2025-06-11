using HCML.Structure.Models;

namespace HCML.Structure.Criteria
{
    public struct LofCriteria
    {
        public const string PlatformVintage = "Platform Vintage";
        public const string TypeofPlatform = "Type of Platform";
        public const string NumberOfLegs = "Number of Legs";
        public const string BracingCombination = "Bracing Combination";
        public const string PileCapacity = "Pile Capacity";

        public const string GroutedPiles = "Grouted Piles";
        public const string InspectionHistory = "Inspection History";
        public const string MechanicalDamage = "Mechanical Damage";
        public const string Corrosion = "Corrosion";
        public const string RemainingWallThickness = "Remaining Wall Thickness";
        public const string MarineGrowth = "Marine Growth";
        public const string Scour = "Scour";
        public const string FloodedMembers = "Flooded Members";

        public const string Fatigue = "Fatigue";
        public const string Seismic = "Seismic";
        public const string WaveinDeck = "Wave in Deck";
        public const string PlatformLoadChanges = "Platform Load Changes";


        // public const string RBIAssesmentType.LOF = "LOF";
        // public const string COFAssesment = "COF";


        public static string[] CriteriaLoadSusceptibility = new[] { Fatigue, Seismic, WaveinDeck, PlatformLoadChanges };
        public static string[] CriteriaPlatformPresentCondition = new[] { InspectionHistory, MechanicalDamage, Corrosion, 
            RemainingWallThickness,
                MarineGrowth, Scour, FloodedMembers};
        public static string[] CriteriaPlatformCharacteristic = new[] { PlatformVintage, TypeofPlatform, NumberOfLegs, BracingCombination, PileCapacity,
                GroutedPiles};


        public static PlatformScoreWeight PlatformVintageScoreWeight = new PlatformScoreWeight() { Category = PlatformVintage, CategoryType = RBIAssesmentType.LOF , CategoryWeight = 2.50M };
        public static PlatformScoreWeight TypeofPlatformScoreWeight = new PlatformScoreWeight() { Category = TypeofPlatform, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 2.50M };
        public static PlatformScoreWeight NumberOfLegsScoreWeight = new PlatformScoreWeight() { Category = NumberOfLegs, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 5.00M };
        public static PlatformScoreWeight BracingCombinationScoreWeight = new PlatformScoreWeight() { Category = BracingCombination, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 5.00M };
        public static PlatformScoreWeight PileCapacityScoreWeight = new PlatformScoreWeight() { Category = PileCapacity, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 2.50M };

        public static PlatformScoreWeight GroutedPilesScoreWeight = new PlatformScoreWeight() { Category = GroutedPiles, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 2.50M };
        public static PlatformScoreWeight InspectionHistoryScoreWeight = new PlatformScoreWeight() { Category = InspectionHistory, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 10.0M };
        public static PlatformScoreWeight MechanicalDamageScoreWeight = new PlatformScoreWeight() { Category = MechanicalDamage, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 10.00M };
        public static PlatformScoreWeight CorrosionScoreWeight = new PlatformScoreWeight() { Category = Corrosion, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 7.50M };
        public static PlatformScoreWeight RemainingWallThicknessScoreWeight = new PlatformScoreWeight() { Category = RemainingWallThickness, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 10.00M };
        public static PlatformScoreWeight MarineGrowthScoreWeight = new PlatformScoreWeight() { Category = MarineGrowth, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 7.50M };
        public static PlatformScoreWeight ScourScoreWeight = new PlatformScoreWeight() { Category = Scour, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 7.50M };
        public static PlatformScoreWeight FloodedMembersScoreWeight = new PlatformScoreWeight() { Category = FloodedMembers, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 7.50M };



        public static PlatformScoreWeight FatigueScoreWeight = new PlatformScoreWeight() { Category = Fatigue, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 2.50M };
        public static PlatformScoreWeight SeismicScoreWeight = new PlatformScoreWeight() { Category = Seismic, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 2.50M };
        public static PlatformScoreWeight WaveinDeckScoreWeight = new PlatformScoreWeight() { Category = WaveinDeck, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 5.00M };
        public static PlatformScoreWeight PlatformLoadChangesScoreWeight = new PlatformScoreWeight() { Category = PlatformLoadChanges, CategoryType = RBIAssesmentType.LOF, CategoryWeight = 10.00M };


    }
}