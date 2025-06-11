using HCML.Structure.Constants;
using HCML.Structure.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using MimeKit.Tnef;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace HCML.Web.Models
{
    // public class AssesmentRunDto : AssesmentRunViewModel
    // {
    //
    // }
    public class PlatformDto : PlatformViewModel
    {
        public void FromViewModel(PlatformViewModel viewModel)
        {
            PlatformId=viewModel.PlatformId;
            Name=viewModel.Name;
            EquipmentId=viewModel.EquipmentId;
            FuncLoc = viewModel.FuncLoc;
            PlatformType = viewModel.PlatformType;
            PlatformFunction = viewModel.PlatformFunction;
            YearBuild   = viewModel.YearBuild;
            //YearOperation   = viewModel.YearOperation;
            AreaId= viewModel.AreaId;
            Coordinate = viewModel.Coordinate;
            DesignLife  = viewModel.DesignLife;
            //ServiceLife = viewModel.ServiceLife;

            YearRequalification = viewModel.YearRequalification;
            ServiceLifeExtension=viewModel.ServiceLifeExtension;
            BracingCombination= viewModel.BracingCombination;
            LowestDeckElevation= viewModel.LowestDeckElevation;
            NoOfLegs= viewModel.NoOfLegs;
            NoPiles= viewModel.NoPiles; 
            GroutedPiles    = viewModel.GroutedPiles;
            SeismicZone= viewModel.SeismicZone;
            OilProduction= viewModel.OilProduction;
            GasProduction= viewModel.GasProduction;
            GasLift= viewModel.GasLift;
            CathodicProtection= viewModel.CathodicProtection;
            SubStructreWeight= viewModel.SubStructreWeight;
            TopsideWeight   = viewModel.TopsideWeight;
            EquipmentWeight= viewModel.EquipmentWeight;
            PileWeight= viewModel.PileWeight;
            DesignData= viewModel.DesignData;
            //ConsequenceData =  viewModel.ConsequenceData;
            if (viewModel.ConsequenceData != null)
            {
                ConsequenceData = new ConsequenceOfFailureDto
                {
                    ProductionLossImpact= viewModel.ConsequenceData.ProductionLossImpact,
                    BusinessReputationImpact= viewModel.ConsequenceData.BusinessReputationImpact,
                    BusinessReputationImpactDescription= viewModel.ConsequenceData.BusinessReputationImpactDescription,
                    ConsequenceRemarks= viewModel.ConsequenceData.ConsequenceRemarks,
                    EnvironmentalDescription= viewModel.ConsequenceData.EnvironmentalDescription,
                    EnvironmentalImpact= viewModel.ConsequenceData.EnvironmentalImpact,
                    FinancialLossImpact=viewModel.ConsequenceData.FinancialLossImpact,
                    GasProduction= viewModel.ConsequenceData.GasProduction,
                    IsEdit= viewModel.ConsequenceData.IsEdit,
                    NumOfPeopleOnBoard= viewModel.ConsequenceData.NumOfPeopleOnBoard,
                    NumOfPeopleOnBoardDescription=viewModel.ConsequenceData.NumOfPeopleOnBoardDescription,

                    OilProduction= viewModel.ConsequenceData.OilProduction,
                    OriginalPlatformWeight= viewModel.ConsequenceData.OriginalPlatformWeight,
                    PlatformDependencies= viewModel.ConsequenceData.PlatformDependencies,
                    PlatformId= viewModel.ConsequenceData.PlatformId,
                    PlatformName= viewModel.ConsequenceData.PlatformName,
                    ReplacementPeriod= viewModel.ConsequenceData.ReplacementPeriod,
                    SpillPeriod=viewModel.ConsequenceData.SpillPeriod,
                    TotalFacility= viewModel.ConsequenceData.TotalFacility,
                    TotalFacilityLoss= viewModel.ConsequenceData.TotalFacilityLoss,
                    TotalProductionLoss= viewModel.ConsequenceData.TotalProductionLoss,
                    TotalProductionNDependencies=viewModel.ConsequenceData.TotalProductionNDependencies
                };
            }
            else
                ConsequenceData = new ConsequenceOfFailureDto();
            StructureData= viewModel.StructureData;
            InspectionDatas= viewModel.InspectionDatas;
            ImageUrl= viewModel.ImageUrl;
            ReplacementPeriod=viewModel.ReplacementPeriod;

            BusinessReputationImpact= viewModel.BusinessReputationImpact;
            BusinessReputationImpactDescription= viewModel.BusinessReputationImpactDescription;
            TotalModificationWeight=    viewModel.TotalModificationWeight;
            ScourDepth= viewModel.ScourDepth;
            ScourDepthRemarks= viewModel.ScourDepthRemarks;
            OverviewRemarks= viewModel.OverviewRemarks;
            ConsequenceRemarks= viewModel.ConsequenceRemarks;
            ReportFilesRemarks= viewModel.ReportFilesRemarks;
            DesignRemarks= viewModel.DesignRemarks;

            WaterDepth= viewModel.WaterDepth;
            WaveRecord= viewModel.WaveRecord;
            WindRecord=viewModel.WindRecord;
            SeismicData= viewModel.SeismicData;
            CurrentData= viewModel.CurrentData;
            CorrosionAllowanceData= viewModel.CorrosionAllowanceData;
            MarineGrowthDatas= viewModel.MarineGrowthDatas;
            PileCapacityAnalysis= viewModel.PileCapacityAnalysis;
            WaveInDeck= viewModel.WaveInDeck;
            FatiqueLifeAnalysis= viewModel.FatiqueLifeAnalysis;
            PlatformWeightChange= viewModel.PlatformWeightChange;
            PlatformDependencies= viewModel.PlatformDependencies;
            AssesmentData=viewModel.AssesmentData;
            ReportFiles= viewModel.ReportFiles;
            AnomalyRegisters= viewModel.AnomalyRegisters;
            Cranes= viewModel.Cranes;

            SpillPeriod= viewModel.SpillPeriod;
            TotalOilSpill= viewModel.TotalOilSpill;
            EnvironmentalImpact= viewModel.EnvironmentalImpact;
            EnvironmentalDescription= viewModel.EnvironmentalDescription;
            NumOfPeopleOnBoard= viewModel.NumOfPeopleOnBoard;
            NumOfPeopleOnBoardDescription= viewModel.NumOfPeopleOnBoardDescription;
            TotalProduction= viewModel.TotalProduction;
            TotalProductionLoss= viewModel.TotalProductionLoss;
            TotalFacility= viewModel.TotalFacility;
            TotalFacilityLoss= viewModel.TotalFacilityLoss;
            ProductionLossImpact= viewModel.ProductionLossImpact;
        }


        [Display(Name = "Picture (.png .jpg .bmp")]
        public IFormFile file { get; set; }

        public static SelectList PlatformTypeOptions
        {


            get
            {

                var opts = new SelectList(PlatformTypes.GetPlatformTypes);
                return opts;
            }
        }
        public new ConsequenceOfFailureDto? ConsequenceData { get; set; }

        public static SelectList PlatformFunctionOptions { get { return new SelectList(PlatformFunctions.GetPlatformFunctions); } }
        public static SelectList BracingCombinationOptions { get { return new SelectList(BracingCombinations.GetBracings); } }
        public static SelectList GroutedPileOptions { get { return new SelectList(GroutePileTypes.GetGroutedPileTypes); } }
    }
    public class InspectionDataDto : InspectionDataViewModel{
        public SelectList InspectionLevelOptions { get { return new SelectList(InspectionLevels.GetInspectionLevels); } }
    }
    public class AnomalyRegisterEditingDto
    {
        public AnomalyRegisterEditingDto()
        {
            AnomalyRegisterDtos = Array.Empty<AnomalyRegisterDto>();
        }
        public AnomalyRegisterEditingDto(IEnumerable<AnomalyRegisterDto> data)
        {
            AnomalyRegisterDtos = data.ToArray();
        }
        public bool IsEdit { get; set; }

        public AnomalyRegisterDto[]  AnomalyRegisterDtos { get; private set; }
    }
    

}