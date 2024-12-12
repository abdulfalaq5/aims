using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using HCML.Mechanical.Constants;

namespace HCML.Mechanical.Constant
{
    public static class MEDropdownlist
    {
        public static IEnumerable<Tuple<string,int>> HSECOFFluidFlamability
        {
            get
            {
                return new[]
                {
                    Tuple.Create( HseCofFluidFlamabilityCategories.SulphurDioxideSodiumChloride,0),
                    Tuple.Create( HseCofFluidFlamabilityCategories.SulphurAmmonia ,1),
                    Tuple.Create( HseCofFluidFlamabilityCategories.DieselFuelFuelOilGasoil ,2),
                    Tuple.Create( HseCofFluidFlamabilityCategories.GasolineNaphthaEthylAlcoholCrudeOil ,3),
                    Tuple.Create( HseCofFluidFlamabilityCategories.HydrogenMethaneEthanePropaneHydrogenSulphide,4),
                };
            }
        }

        public static IEnumerable<Tuple<string, int>> HSECOFFluidToxicity
        {
            get
            {
                return new[]
                {
                    Tuple.Create(HseCofFluidToxicities.DieselFuel,	0),
                    Tuple.Create(HseCofFluidToxicities.Gasoline,	1),
                    Tuple.Create(HseCofFluidToxicities.Carbon ,	2),
                    Tuple.Create(HseCofFluidToxicities.HydrogenSulphide ,	3),
                    Tuple.Create(HseCofFluidToxicities.HydrogenFluoride,	4),
                };
            }
        }

        public static Dictionary<string, bool> YesNo
        {
            get
            {
                return new Dictionary<string, bool>(){
                    {"Yes",true},
                    {"No",false}
                };
            }
        }
        public static ReadOnlyCollection<string> ComponentCategory
        {
            get
            {
                return new ReadOnlyCollection<string>(new[] {
                    ComponentCategories.Column,
                    ComponentCategories.Filter,
                    ComponentCategories.FinFanCooler,
                    ComponentCategories.HeatExchangerShellSide,
                    ComponentCategories.HeatExchangerTubeSide,
                    ComponentCategories.Piping1Inch,
                    ComponentCategories.Piping2Inch,
                    ComponentCategories.Piping4Inch,
                    ComponentCategories.Piping6Inch,
                    ComponentCategories.Piping8Inch,
                    ComponentCategories.Piping10Inch,
                    ComponentCategories.Piping12Inch,
                    ComponentCategories.Piping16Inch,
                    ComponentCategories.PipingMoreThan16Inch,
                    ComponentCategories.PressureVessel,
                    ComponentCategories.AtmosphericStorageTankFloor
                });
            }
        }
        public static ReadOnlyCollection<string> Material
        {
            get
            {
                return new ReadOnlyCollection<string>(new[]{
                    MaterialSpec.CS,
                    MaterialSpec.SS,
                    MaterialSpec.Alloy825
                });
            }
        }
        public static ReadOnlyCollection<string> ComponentTypes
        {
            get
            {
                return new ReadOnlyCollection<string>(new[]{
                    MechanicalComponentType.PIPE,
                    MechanicalComponentType.DRUM,
                    MechanicalComponentType.FINFAN,
                    MechanicalComponentType.HEXTS,
                    MechanicalComponentType.HEXSS,
                    MechanicalComponentType.COLTOP,
                    MechanicalComponentType.COLBTM,
                    MechanicalComponentType.TANK,
                });
            }
        }

        public static ReadOnlyCollection<string> ProductTypes
        {
            get
            {
                return new ReadOnlyCollection<string>(new[] {WeldType.Seamless,
                    WeldType.Erw
                    });
            }
        }

        public static ReadOnlyCollection<string> Effectiveness
        {
            get
            {
                return new ReadOnlyCollection<string>(new[]
                {
                    "A",
                    "B",
                    "C",
                    "D",
                    "E",
                    });
            }

        }

        public static ReadOnlyCollection<int> NoOfInspection
        {
            get
            {
                return new ReadOnlyCollection<int>(new[]
                {
                    0,1,2,3,4,5,6
                });
            }
        }
        public static ReadOnlyCollection<string> InternalThinningMechanism
        {
            get
            {
                return new ReadOnlyCollection<string>(new[]
                {
                    "CO2 Corrosion",
                    "Acid Sour Water Corrosion",
                    "HCl Corrosion",
                    "MIC",
                    "Erosion",
                    });
            }
        }
        public static ReadOnlyCollection<string> CRMethod
        {
            get
            {
                return new ReadOnlyCollection<string>(new[]{
                    CrMethodType.Calculated, CrMethodType.Measured, CrMethodType.Estimated
//    "Calculated", "Measured","Estimated"
});
            }
        }

        public static Dictionary<string, decimal> PaintingCondition
        {
            get
            {
                return new Dictionary<string, decimal>()
                {
                    {"No corrosion visible, no paint breakdown",0.2M },
                    {"Paint deteriorated & chalking, No noticeable rust",0.4M },
                    {"Paint deteriorated & chalking, Isolated rust areas, Need touch up",0.8M },
                    {"Paints needs full overcoat, Isolated rust areas",4M },
                    {"Major paint breakdown, heavy rusting Many rust spots – need full repaint",10M },
                    {"Major paint breakdown, deep local rusting Extensive rust areas – need full repaint",20M }
                };
            }
        }

        public static Dictionary<string,decimal> InsulationCondition
        {
            get
            {
                return new Dictionary<string, decimal>()
                {
                    { "Good",0.8M }, {"Bad",20M }
                };
            }
        }

        public static IEnumerable<string> PipeSupportQuality
        {
            get { return new[] {"Good", "Bad"}; }
        }

        public static ReadOnlyCollection<InternalCLSCCSusceptibility> InternalCLSCCSusceptibilities { get
            {
                return new ReadOnlyCollection<InternalCLSCCSusceptibility>( new[]
                {
                    new InternalCLSCCSusceptibility(int.MinValue, 100,"NONE","NONE","NONE","NONE"),
                    new InternalCLSCCSusceptibility(100,150,"HIGH","MEDIUM","MEDIUM","LOW"),
                    new InternalCLSCCSusceptibility(150,200,"HIGH","HIGH","MEDIUM","MEDIUM"),
                    new InternalCLSCCSusceptibility(200,300,"HIGH","HIGH","HIGH","MEDIUM"),
                    new InternalCLSCCSusceptibility(300,int.MaxValue,"HIGH","HIGH","HIGH","HIGH")
                });
            } }
        public static ReadOnlyCollection< ExternalCLSCCSusceptibility> ExternalCLSCCSusceptibilities
        {
            get
            {
                return new ReadOnlyCollection<ExternalCLSCCSusceptibility>(new[]
                {
                    new ExternalCLSCCSusceptibility(int.MinValue,120, "NONE","NONE"),
                    new ExternalCLSCCSusceptibility(100,200, "HIGH","MEDIUM"),
                    new ExternalCLSCCSusceptibility(200,300, "MEDIUM","LOW"),
                    new ExternalCLSCCSusceptibility(300,int.MaxValue, "NONE","NONE"),

                });
            }
        }
        public static ReadOnlyCollection<EnvironmentalSeverity> EnvironmentalSeverities
        {
            get
            {
                return new ReadOnlyCollection<EnvironmentalSeverity>(new[]
                {
                    new EnvironmentalSeverity(0,5.5M, "HIGH","HIGH","MODERATE","LOW"),
                    new EnvironmentalSeverity(5.5M,7.5M, "MODERATE","LOW","LOW","LOW"),
                });
            }
        }

        public static ReadOnlyCollection<SSCSusceptibility> SSCSusceptibilitiesNonPwht{
            get{
                return new ReadOnlyCollection<SSCSusceptibility>(new[]{
                    new SSCSusceptibility("HIGH","HIGH","MEDIUM","LOW"),
                    new SSCSusceptibility("MODERATE","HIGH","MEDIUM","LOW"),
                    new SSCSusceptibility("LOW","MEDIUM","LOW","LOW")
                });
            }
        }
        public static ReadOnlyCollection<SSCSusceptibility> SSCSusceptibilitiesPwht{
            get{
                return new ReadOnlyCollection<SSCSusceptibility>(new[]{
                    new SSCSusceptibility("HIGH","MEDIUM","LOW","NONE"),
                    new SSCSusceptibility("MODERATE","LOW","NONE","NONE"),
                    new SSCSusceptibility("LOW","NONE","NONE","NONE"),
                });
            }
        }
        public static ReadOnlyCollection<HicSohicSusceptibility> HicSohicSusceptibilitiesNonPwht
        {
            get
            {
                return new ReadOnlyCollection<HicSohicSusceptibility>(new[]
                {
                    new HicSohicSusceptibility("HIGH","MEDIUM","HIGH"),
                    new HicSohicSusceptibility("MODERATE","LOW","MEDIUM"),
                    new HicSohicSusceptibility("LOW","LOW","LOW")
                });
            }
            }

        public static ReadOnlyCollection<HicSohicSusceptibility> HicSohicSusceptibilitiesPwht
        {
            get
            {
                return new ReadOnlyCollection<HicSohicSusceptibility>(new[]
                {
                    new HicSohicSusceptibility("HIGH","LOW","MEDIUM"),
                    new HicSohicSusceptibility("MODERATE","LOW","LOW"),
                    new HicSohicSusceptibility("LOW","LOW","LOW")
                });
            }
            }
        public static ReadOnlyCollection<FlammabilityCof> FlammabilityCofs
        {
            get
            {
                return new ReadOnlyCollection<FlammabilityCof>(new[]
                {
                    new FlammabilityCof(5,1,0),
                    new FlammabilityCof(5,2,500000),
                    new FlammabilityCof(5,3,5000000),
                    new FlammabilityCof(5,4,5000000),

                    new FlammabilityCof(4,1,0),
                    new FlammabilityCof(4,2,50000),
                    new FlammabilityCof(4,3,5000000),
                    new FlammabilityCof(4,4,5000000),

                    new FlammabilityCof(3,1,0),
                    new FlammabilityCof(3,2,5000),
                    new FlammabilityCof(3,3,50000),
                    new FlammabilityCof(3,4,500000),

                    new FlammabilityCof(2,1,0),
                    new FlammabilityCof(2,2,0),
                    new FlammabilityCof(2,3,5000),
                    new FlammabilityCof(2,4,50000),

                    new FlammabilityCof(1,1,0),
                    new FlammabilityCof(1,2,0),
                    new FlammabilityCof(1,3,0),
                    new FlammabilityCof(1,4,5000),
                });
            }
        }
        public static ReadOnlyCollection<ToxicityCof> ToxicityCofs
        {
            get
            {
                return new ReadOnlyCollection<ToxicityCof>(new[]
                {
                    new ToxicityCof(4,1,0),
                    new ToxicityCof(4,2,5000),
                    new ToxicityCof(4,3,500000),
                    new ToxicityCof(4,4,5000000),
                    new ToxicityCof(4,5,5000000),

                    new ToxicityCof(3,1,0),
                    new ToxicityCof(3,2,500),
                    new ToxicityCof(3,3,50000),
                    new ToxicityCof(3,4,500000),
                    new ToxicityCof(3,5,5000000),

                    new ToxicityCof(2,1,0),
                    new ToxicityCof(2,2,0),
                    new ToxicityCof(2,3,5000),
                    new ToxicityCof(2,4,50000),
                    new ToxicityCof(2,5,500000),

                    new ToxicityCof(1,1,0),
                    new ToxicityCof(1,2,0),
                    new ToxicityCof(1,3,0),
                    new ToxicityCof(1,4,5000),
                    new ToxicityCof(1,5,50000),
                });
            }
        }

        public static ReadOnlyCollection<VceCof> VceCofs
        {
            get
            {
                return new ReadOnlyCollection<VceCof>(new[]
                {
                    new VceCof(1,"Low",0),
                    new VceCof(1,"Medium",500000),
                    new VceCof(1,"High",5000000),

                    new VceCof(2,"Low",0),
                    new VceCof(2,"Medium",50000),
                    new VceCof(2,"High",500000),

                    new VceCof(3,"Low",0),
                    new VceCof(3,"Medium",5000),
                    new VceCof(3,"High",50000),
                });
            }
        }

        public static ReadOnlyCollection<EnvironmentCof> EnvironmentCofs
        {
            get
            {
                return new ReadOnlyCollection<EnvironmentCof>(new[]
                {
                    new EnvironmentCof(1,"Low",0),
                    new EnvironmentCof(1,"Medium",0),
                    new EnvironmentCof(1,"High",0),

                    new EnvironmentCof(2,"Low",0),
                    new EnvironmentCof(2,"Medium",500),
                    new EnvironmentCof(2,"High",5000),

                    new EnvironmentCof(3,"Low",500),
                    new EnvironmentCof(3,"Medium",5000),
                    new EnvironmentCof(3,"High",50000),

                    new EnvironmentCof(4,"Low",5000),
                    new EnvironmentCof(4,"Medium",50000),
                    new EnvironmentCof(4,"High",500000),
                    
                    new EnvironmentCof(5,"Low",50000),
                    new EnvironmentCof(5,"Medium",500000),
                    new EnvironmentCof(5,"High",5000000)
                });
            }
        }
        //         public static ReadOnlyCollection<string> Weld{
        //             get{
        //                 return new ReadOnlyCollection<string>(new[] {
        // "Allow825", "CS","SS"
        //                 });
        //             }
        //         }
    }
    }
