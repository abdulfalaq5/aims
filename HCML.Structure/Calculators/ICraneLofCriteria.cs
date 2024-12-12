using HCML.Structure.ViewModels;
using System;

namespace HCML.Structure.Calculators
{
    public interface ICraneLofCriteria
    {
        Tuple<string, int> CriticalComponent { get; }
        int CriticalComponentScore { get; }
        Tuple<string, int> DynamicCoeficient { get; }
        int DynamicCoeficientScore { get; }
        Tuple<string, int> EnvironmentalData { get; }
        int EnvironmentalDataScore { get; }
        Tuple<string, int> FatiqueDamage { get; }
        int FatiqueDamageScore { get; }
        Tuple<bool, int> HazardousInventory { get; }
        int HazardousInventoryScore { get; }
        Tuple<string, int> SafeWorkingLoad { get; }
        int SafeWorkingLoadScore { get; }
        CraneMethodologyScoreViewModel Score { get; }
        Tuple<string, int> SeismicZone { get; }
        int SeismicZoneScore { get; }
        int TotalCondition { get; }
        int TotalDesign { get; }
        int TotalLoading { get; }
        int TotalLof { get; }
        Tuple<string, int> TypeOfInstallation { get; }
        int TypeOfInstallationScore { get; }
        Tuple<string, int> WallThickness { get; }
        int WallThicknessScore { get; }
    }
}