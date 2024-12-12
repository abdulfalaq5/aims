using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace HCML.Pipeline.ViewModels
{
    public class PipelinePofCriteria
    {
        #region OffShore
        public static Dictionary<int, Tuple<string, int>> HSEManagementSystem
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>()
                {
{1,Tuple.Create("Management System score ≥ 800                  ",1)},
{2,Tuple.Create("Management System score more than 600 to 800   ",2)},
{3,Tuple.Create("Management System score more than 400 to 600   ",3)},
{4,Tuple.Create("Management System score more than 200 to 400   ",4)},
{5,Tuple.Create("Management System score < 200                  ",5)}
                };
            }
        }
        public static Dictionary<int, Tuple<string, int>> PressureCycling
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>() {
{1,Tuple.Create("Pressure cycles of > 10 % MAOP per year did not happen          ",1)},
{2,Tuple.Create("Less than 10 pressure cycles of > 10 % MAOP per year            ",2)},
{3,Tuple.Create("Between 10 and 50 pressure cycles of > 10 % MAOP per year       ",3)},
{4,Tuple.Create("Between 50 and 100 pressure cycles of > 10 % MAOP per year      ",4)},
{5,Tuple.Create("More than 100 pressure cycles of > 10 % MAOP per year or no data",5)}
                };
            }
        }

        public static Dictionary<int, Tuple<string, int>> MarineGrowth
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>()
                {
{1, Tuple.Create("Ratio of measured / allowable marine growth thickness less than 1.0",1)},
{2, Tuple.Create("Ratio of measured / allowable marine growth thickness 1.0 to 1.25",2) },
{3, Tuple.Create("Ratio of measured / allowable marine growth thickness 1.25 to 1.5",3) },
{4, Tuple.Create("Ratio of measured / allowable marine growth thickness 1.5 to 2.0",4) },
{5, Tuple.Create("Ratio of measured / allowable marine growth thickness more than 2.0",5) }

                };

            }
        }

        public static Dictionary< string, int> Stability

        {
            get
            {
                return new Dictionary<string, int>() {
                    {"Pipeline buried",1 },
                    {"Pipeline unburied but reported stable",3},
                    {"Pipeline has exhibited instability or No inspection or no information within 5 years",5}
                };

            }
        }
        public static Dictionary<int, Tuple<string, int>> FreeSpan
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>()
                {

{1, Tuple.Create("No free span, SF ≤ 1",1) },
{2, Tuple.Create("1 < SF ≤ 1.05",2) },
{3, Tuple.Create("1.05 < SF ≤ 1.1",3)},
{4, Tuple.Create("1.1 < SF ≤ 1.2",4)},
{5, Tuple.Create("SF > 1.2",5) }

                };
            }
        }
        public static Dictionary<int, Tuple<string, int>> Seismic
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>()
                {
{1, Tuple.Create("PGA < 0.10 g",1) },
{2, Tuple.Create("0.10 g ≤ PGA < 0.25 g",2) },
{3, Tuple.Create("0.25 ≤ PGA < 0.50 g",3)},
{4, Tuple.Create("0.50 ≤ PGA < 0.80 g",4)},
{5, Tuple.Create("0.80 ≤ PGA ≤ 1.20 g",5) }

                };
            }
        }

        public static Dictionary<int, Tuple<string, int>> SafetyFactor
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>()
                {
                    {1,Tuple.Create("Design pressure to MOP ratio > 2",1) },
                    {2,Tuple.Create("1.5 < Design pressure to MOP ratio ≤ 2.00",2) },
                    {3,Tuple.Create("1.25 < Design pressure to MOP ratio ≤ 1.50",3) },
                    {4,Tuple.Create("1.00 < Design pressure to MOP ratio ≤ 1.25",4) },
                    {5,Tuple.Create("Design pressure to MOP ratio ≤ 1",5) }
                };
            }

        }
        public static Dictionary<int, Tuple<string, int>> RemainingLife
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>()
                {
                    {1,Tuple.Create("Remaining Life > 16 years",1) },
                    {2,Tuple.Create("12 < Remaining Life ≤ 16 years",2) },
                    {3,Tuple.Create(" < Remaining Life ≤ 12 years",3) },
                    {4,Tuple.Create(" < Remaining Life ≤ 8 years",4) },
                    {5,Tuple.Create("Remaining Life ≤ 4 years",5) }
                };
            }
        }

        public static Dictionary<int, Tuple<string, int>> CPSystemEffectiveness
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>()
                {
                    {1, Tuple.Create(" -1000 mV ≤ CP measured ≤ -1100 mV",1) },
                    {2, Tuple.Create("-900 mV ≤ CP measured < -1000 mV",2) },
                    {3, Tuple.Create("-800 mV ≤ CP measured < -900 mV",3) },
                    {4, Tuple.Create("-750 mV ≤ CP measured < -800 mV",4) },
                    {5, Tuple.Create(" CP measured < -750 mV or > -1100 mV",5)}
                };
            }
        }

        public static Dictionary<string, int> InternalCorrosionPrevention
        {
            get
            {
                return new Dictionary<string, int>()
                {
                    {"Not needed",1 },
                    {"Use of internal coating or inhibitor injection",3 },
                    {"No internal corrosion prevention ",5 },
                };
            }
        }
        public static Dictionary<int, Tuple<string, int>> PipelineProductCorrosivity
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>()
                {
                    {1, Tuple.Create("Low corrosion: normally product is not corrosive, low corrosion rate (≤0.025 mm/y)",1) },
                    {3, Tuple.Create("Medium corrosion: low percentage of H2S, CO2 and other acidic products, medium corrosion rate (0.025 - 0.13 mm/y)",3) },
                    {5, Tuple.Create("High corrosion: high percentage of H2S, CO2 and other acidic products, high corrosion rate (>0.13 mm/y)",5) }
                };
            }
        }

        public static Dictionary<int, Tuple<string, int>> PipelineAgeOffShore
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>(){
                    {1,Tuple.Create("Pipeline has been in operation ≤ 4 years",1)},
                    {2,Tuple.Create("Pipeline has been in operation more than 4 years  to 8 years",2)},
                    {3,Tuple.Create("Pipeline has been in operation more than 8 years  to 12 years",3)},
                    {4,Tuple.Create("Pipeline has been in operation more than 12 years  to 16 years ",4)},
                    {5,Tuple.Create("Pipeline has been in operation > 16 years",5)}
                };
            }
        }
        public static Dictionary<string, int> DebrisOffShore
        {
            get
            {
                return new Dictionary<string, int>(){
                    {"No Debris",1},
                    {"Non Metalic Debris",2},
                    {"Metalic Debris",3}
                };
            }
        }
        public static Dictionary<int, Tuple<string, int>> WaterDepthAndCoverOffShore
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>(){
                    {0, Tuple.Create("Pipeline buried and or covered",1)},
                    {3, Tuple.Create("Water depth > 13 m, unburied",3)},
                    {4, Tuple.Create("Water depth ≤ 13 m, unburied",5)}
                };
            }
        }



        public static Dictionary<string, int> ExternalInspectionOffShore
        {
            get
            {
                return new Dictionary<string, int>(){
                    {"Full ROV pipeline surveys have been performed on the pipeline within the interval.",1},
                    {"Partial ROV or SSS surveys have been performed on the pipeline within the interval.",2},
                    {"Full ROV or SSS surveys have been performed on the pipeline within 2 years past the interval.",3},
                    {"An ROV or SSS survey has been performed on the pipeline within 2 years past the interval.",4},
                    {"No ROV or SSS survey has been performed on the pipeline within 5 years past the interval.",5}
                };
            }
        }
        public static Dictionary<string, int> PatrolFrequencyOffShore
        {
            get
            {
                return new Dictionary<string, int>(){
                    {"Daily patrol",1},
                    {"Weekly patrol",2},
                    {"Monthly patrol",3},
                    {"Every 3 months",4},
                    {"> 3 months",5}
                };
            }
        }
        public static Dictionary<int, Tuple<string, int>> DamageHistoryOffShore
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>(){
                    {1, Tuple.Create("No history of damage or Minor damage with dent/diameter <5%",1)},
                    {2, Tuple.Create("Major damage, leakage anticipated with dent/diameter 5-10%",2)},
                    {3, Tuple.Create("Major damage, leakage and rupture anticipated with dent/diameter 10-15%",3)},
                    {4, Tuple.Create("Major damage, leakage and rupture anticipated with dent/diameter 15-20%",4)},
                    {5, Tuple.Create("Rupture, dent/diameter>20%",5)}
                };
            }
        }
        public static Dictionary<string, int> ActivityLevelOffShore
        {
            get
            {
                return new Dictionary<string, int>(){
                    {"So low frequency that event considered negligible, annual frequency <10-5",1},
                    {"Event rarely expected to occur, 10-5≤ annual frequency <10-4",2},
                    {"Event Individually not expected to happen, 10-4≤ annual frequency <10-3",3},
                    {"Event Individually may be expected to occur during the lifetime of pipeline, 10-3≤ annual frequency <10-2",4},
                    {"Event Individually may be expected to occur more than once during the lifetime of pipeline, annual frequency ≥10-2",5}
                };
            }
        }

        public static Dictionary<string, int> PublicAwarenessProgram
        {
            get
            {
                return new Dictionary<string, int>()
                {
                    {"Regular education programs for community neraby, officials, contractors/excavators",	1},
                    {"Regular education programs for community nearby",	2},
                    {"Door to door contact with adjacent residences",	3},
                    {"Reading materials (i.e. pipeline safety brochures) for community nearby",	4},
                    {"None",	5},
                };
            }
        }
        public static string[] CoverOffShore
        {
            get
            {
                return new string[]{
                        "Buried", "Not Buried"
                };
            }
        }
public static string[] CoverOnShore
        {
            get
            {
                return new string[]{
                        "Burried and additional protection","Buried", "Not Buried"
                };
            }
        }
        public static Dictionary<string, int> CrossingOffShore
        {
            get
            {
                return new Dictionary<string, int>{
{"No pipeline crossing",    1},
{"Crossing protection in good condition",   3},
{"Crossing protection broken or not proper support the pipeline", 5},

                };
            }
        }
        public static Dictionary<string, int> Crossing
        {
            get
            {
                return new Dictionary<string, int>{
{"No pipeline crossing with roads, railway, pipeline or rivers, etc.",    1},
{"Crossing with Protection (casing, concrete slab, etc)",   3},
{"Crossing without Protection", 5},

                };
            }
        }

        public static Dictionary<string, int> LeakHistory
        {
            get
            {
                return new Dictionary<string, int>{
{"No leak history ",    1},
{"One leak caused by third party or/and corrosion", 3},
{"More than one leak, caused by third party or/and corrosion",  5},
                };
            }


        }

        public static Dictionary<string, int> PatrolOffShore{
            get
            {
                return new Dictionary<string, int>{
{"<= 3 months>",1},
{"3 months < Patrol <= 6 months",2},
{"6 months < Patrol <= 9 months",3},
{"9 months < Patrol 12 months",4},
{"Never",5},

                };
            }
        }

        public static Dictionary<string, int> Patrol
        {
            get
            {
                return new Dictionary<string, int>{
{"Daily patrol",1},
{"Weekly patrol",2},
{"Monthly patrol",3},
{"Every 3 months",4},
{"> 3 months",5},

                };
            }
        }

        public static Dictionary<string, int> CPSurvey
        {
            get
            {
                return new Dictionary<string, int>{
{"Full CP Survey conducted within the interval. Assessment of results and remedial actions performed as necessary.",1},
{"Full CP Survey conducted within the interval. Assessment of results and remedial actions not performed.",2},
{"Full CP Survey conducted within 3 years past the interval. Assessment of results and remedial actions performed as necessary.",3},
{"Full CP Survey conducted within 3 years past the interval. Assessment of results, but remedial actions not performed.",4},
{"Any CP survey conducted greater than 3 years past the interval, or CP not surveyed.",5}
                };
            }
        }
        public static Dictionary<string, int> CleaningPigging
        {
            get
            {
                return new Dictionary<string, int>{
{"Pipeline cleaning pigged regularly, more than recommendation of required frequency or pipeline cleaning not required",1},
{"Pipeline cleaning pigged regularly in line with a recommendation of required frequency",2},
{"Pipeline cleaning pigged regularly, but less than a recommended frequency of pigging",3},
{"Pipeline cleaning pig occasionally performed, but no recommendation of required pigging frequency",4},
{"No pipeline cleaning pig ever performed",5},

                };
            }
        }

        public static Dictionary<string, int> Susceptibility
        {
            get
            {
                return new Dictionary<string, int> { { "Low", 1},
                    {"Medium", 2 },
                    {"High",3 } };
            }
        }

        public static Dictionary<string, int> InspectionEffectiveness
        {
            get
            {
                return new Dictionary<string, int> {
                    { "Highly Effective", 1 },
                    { "Usually Effective", 2 },
                    { "Fairly Effective", 3 },
                    { "Poorly Effective", 4 },
                    { "Ineffective", 5 }
                    };
            }
        }
        #endregion

        public static Dictionary<int, Tuple<string, int>> DepthOfCover
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>
                {
                    {1, Tuple.Create("Burial depth above 1m with additional protection", 1)},
                    {2, Tuple.Create("Burial depth above 1 m", 2)},
                    {3, Tuple.Create("Burial depth between 0.9m and 1 m", 3)},
                    {4, Tuple.Create("Burial depth less than 0.9 m, or unknown", 4)},
                    {5, Tuple.Create("Not burried", 5)},
                };

            }
        }
        public static Dictionary<string, int> ActivityLevelOnShore
        {
            get
            {
                return new Dictionary<string, int>
                {
                    {"Remote area, no chance of any digging, or other harmful third-party activities near the line",	1},
                    {"Location class 1, rural, low population density, less digging or construction activities",	2},
                    {"Location class 2, medium population density, few digging or construction activities",	3},
                    {"Location class 3, residential/industrial areas, high digging or construction activities",	4},
                    {"Location class 4, multistorey buildings with underground utilities, heavy and dense traffics",	5},

                };
            }
        }

        public static Dictionary<string, int> AboveGroundFacility
        {
            get
            {
                return new Dictionary<string, int>()
                {
                    {"No aboveground facilities",	1},
                    {"Aboveground facilities inside fences/plant area, with warning signs (i.e. hazards, no trespassing)",	2},
                    {"Aboveground facilities > 15 m from roads and separated by structures",	3},
                    {"Aboveground facilities, near roads, separated by trees, wall, other structures, or ditch",	4},
                    {"Aboveground facilities near roads and/or easy to reach by public",	5}
                };
            }
        }
        public static Dictionary<string, int> CoatingCondition
        {
            get
            {
                return new Dictionary<string, int>{
{"Excellent : High quality coating suitable for its environment, new condition or recently repair ; or not required",1},
{"Good : High quality coating, in good condition, less than 10% damage",2},
{"Fair : Adequate coating, fair condition, less than 30% damage",3},
{"Poor : Coating in-place, more than 30% damage",4},
{"Absent : No coating",5},
                };
            }

        }

        public static Dictionary<string, int> ClampCondition
        {
            get
            {
                return new Dictionary<string, int>()
                {
                    {"No visible change in riser clamp geometry and all bolt intact",	1},
                    {"Loose bolt or change in riser clamp geometry",	3},
                    {"Position or number of the clamp not comply to design",	5},

                };
            }
        }
        public static Dictionary<string, int> AtmosphericExposure
        {
            get
            {
                return new Dictionary<string, int>(){
{"Not applicable",1},
{"Air, low humidity area",2},
{"Marine, swamp, coastal, high humidity area",3},
{"Air to water/soil interface, insulation",4},
{"Chemical, corrosive environment",5},
                };

            }

        }

        public static Dictionary<int, Tuple<string, int>> CathodicProtection
        {
            get
            {
                return new Dictionary<int, Tuple<string, int>>()
                {
                    {1,Tuple.Create("Aerial, no CP required",	1)},
                    {2,Tuple.Create("-1100 mV ≤ CP measured < -1000 mV",	2)},
                    {3,Tuple.Create("- 1000 mV ≤ CP measured < -850 mV",	3)},
                    {4,Tuple.Create("- 750 mV ≤ CP measured < -850 mV",	4)},
                    {5,Tuple.Create("No CP installed, broken or missing, CP measured < -750 mV or > -1100 mV",	5)},

                };
            }
        }
        public static Dictionary<string, int> SubSurfaceCoatingCondition
        {
            get
            {
                return new Dictionary<string, int>{
{"Excellent : High quality coating suitable for its environment, new condition or recently repair",1},
{"Good : High quality coating, in good condition, less than 10% damage",2},
{"Fair : Adequate coating, fair condition, less than 30% damage",3},
{"Poor : Coating in-place, more than 30% damage",4},
{"Absent : No coating",5},

                };
            }
        }

        public static Dictionary<string, int> RightOfWayCondition
        {
            get
            {
                return new Dictionary<string, int>{
{"Excellent : Clear ROW, signs and markers visible at road, railroads, ditches, water crossings, all changes of direction are marked",1},
{"Good : Clear ROW, well marked, no overgrown vegetations",2},
{"Average : ROW not uniformly clear, more markers are needed for better identification",3},
{"Below Average : ROW are overgrown by vegetation at some area, poorly marked",4},
{"Poor : No or indistinguishable pipeline ROW, no markers present",5},

                };
            }
        }

        public static Dictionary<string, int> GroundMovement
        {
            get
            {
                return new Dictionary<string, int>(){
{"No Ground Movement/Land Slide",1},
{"Ground Movement/Land Slide across or under ROW",3},
{"Ground Movement/Land Slide across or under pipeline",5},
                };
            }
        }

        public static Dictionary<string, int> SafetySystem
        {
            get
            {

                return new Dictionary<string, int> {
                    {"Safety systems not needed",1},
                    {"Onsite, two or more levels safety systems",2},
                    {"Onsite, one level safety system",3},
                    {"Remote, observation and control",4},
                    {"Remote, observation only, or no safety system",5}
                };
            }
        }
        public static Dictionary<string, int> Support
        {
            get
            {
                return new Dictionary<string, int>(){
{"Pipeline supported properly",1},
{"Support damage recorded, assessed and no remediation required",2},
{"Support damage recorded, not assessed and remediation",3},
{"Support damage recorded, minor pipe deformation found",4},
{"Support damage recorded, major pipe deformation found",5}

                };
            }
        }
        public static Dictionary<string, int> RiserProtection
        {
            get
            {
                return new Dictionary<string, int>(){
{"Protected (jacket platform,  riser protection frame)",1},
{"Not protected",5},
                };
            }
        }
    }
}
