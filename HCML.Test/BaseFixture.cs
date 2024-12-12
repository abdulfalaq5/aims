using Aims.Application.Repositories;
using Aims.DataPersistence;
using HCML.Structure.Constants;
using HCML.Structure.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using Xunit;

namespace HCML.Tests
{
    public  class BaseFixture : IDisposable
    {
        protected IUnitOfWork UnitOfWork;
        public BaseFixture()
        {
            var connstring = HCMLAppSettings.Instance.DefaultConnectionString;
            var contopt = new DbContextOptionsBuilder<AimsDb>().UseSqlServer(connstring);

            // this.UnitOfWork =  new UnitOfWork(new AimsDb( contopt.Options));
        }
        public void Dispose()
        {

        }

        protected PlatformViewModel DefaultPlatformData
        {
            get
            {
                return new PlatformViewModel
                {
                    PlatformId = 1,
                    Name = "WHP",
                    FuncLoc = "H-ID-M-BD-WHP",
                    PlatformType = PlatformTypes.JacketPlatform,
                    PlatformFunction = PlatformFunctions.WellPlatforms,
                    YearBuild = 2014,
                    AreaId = 1,
                    Coordinate = "113	�	16	'	36.397	''	East 7	�	22	'	20.087	''	North",
                    DesignLife = 20,
                    YearRequalification = 0,
                    ServiceLifeExtension = 0,
                    BracingCombination = BracingCombinations.XBracing,
                    LowestDeckElevation = 31.33M,
                    NoOfLegs = 4,
                    NoPiles = 4,
                    GroutedPiles = GroutePileTypes.NotGrouted,
                    GasLift = 0M,
                    OilProduction = 0M,
                    //NextRequalification = 0,
                    NumOfPeopleOnBoard = 0,
                    ReplacementPeriod = 365,
                    ScourDepth = 0M,
                    GasProduction = 60M,
                    SubStructreWeight = 4153.42M,
                    TopsideWeight = 1559.56M,
                    EquipmentWeight = 0M,
                    PileWeight = 0M,
                    //ServiceLife = 0,
                    SpillPeriod = 0M,
                    TotalProduction = 0M,
                    TotalFacility = 0, 


                };
            }
        }


    }

    public abstract class BaseAssetTest
    {
        [Fact]
        public abstract void AssetIdentifierTest();
    }
}