using HCML.Pipeline.Models;
using HCML.Pipeline.ViewModels;
using HCML.Proto;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HCML.Web.Models.Pipes

{
    public sealed class PipelineHtmlHelper
    {
        #region cof
        public static SelectList PipelineCofPeople
        {
            get
            {
                return new SelectList(PipelineCofCriteria.People, "Key", "Key");
            }
        }

        public static SelectList PipelineCofAsset_Production
        {
            get
            {
                return new SelectList(PipelineCofCriteria.Asset_Production, "Key", "Key");
            }
        }
        public static SelectList PipelineCofEnvironment
        {
            get
            {
                return new SelectList(PipelineCofCriteria.Environment, "Key", "Key");
            }
        }

        public static SelectList PipelineCofReputation
        {
            get
            {
                return new SelectList(PipelineCofCriteria.Reputation, "Key", "Key");
            }
        }
        #endregion

        #region pof
        public static SelectList PipelinePofPipelineTypes
        {
            get
            {
                return new SelectList(PipeLineDropdownList.PipelineTypes);
            }
        }
        public static SelectList PofRightOfWayCondition
        {
            get
            {
                return new SelectList(PipelinePofCriteria.RightOfWayCondition, "Key", "Key");
            }
        }
        public static SelectList PofSubSurfaceCoatingCondition
        {
            get
            {
                return new SelectList(PipelinePofCriteria.SubSurfaceCoatingCondition, "Key", "Key");
            }
        }
        public static SelectList PofAtmosphericExposure
        {
            get
            {
                return new SelectList(PipelinePofCriteria.AtmosphericExposure, "Key", "Key");
            }
        }
        public static SelectList PofCoatingCondition
        {
            get
            {
                return new SelectList(PipelinePofCriteria.CoatingCondition, "Key", "Key");
            }
        }
        public static SelectList PofClampCondition
        {
            get
            {
                return new SelectList(PipelinePofCriteria.ClampCondition, "Key", "Key");
            }
        }
        public static SelectList PofSusceptibility
        {
            get
            {
                return new SelectList(PipelinePofCriteria.Susceptibility, "Key","Key");
            }
        }
        public static SelectList PofInspectionEffectiveness
        {
            get
            {
                return new SelectList(PipelinePofCriteria.InspectionEffectiveness, "Key", "Key");
            }
        }

        public static SelectList PofGroundMovement
        {
            get
            {
                return new SelectList(PipelinePofCriteria.GroundMovement, "Key", "Key");
            }
        }
        public static SelectList PofAboveGroundFacility
        {
            get
            {
                return new SelectList(PipeLineDropdownList.AboveGroundFacility,"Key","Key");
            }
        }
        public static SelectList PofRiserProtection{
            get{
                return new SelectList(PipelinePofCriteria.RiserProtection, "Key","Key");
            }
        }
        public static SelectList TimeUnits
        {
            get
            {
                return new SelectList(TimeUnit.Items);
            }
        }

        public static SelectList PipelinePofCathodicProtectionSystems
        {
            get
            {
                return new SelectList(PipeLineDropdownList.CathodicProtectionSystem);
            }
        }
        public static SelectList PipelinePofInternalCorrosionPrevention
        {
            get
            {
                return new SelectList(PipeLineDropdownList.InternalCorrosionPrevention);
            }
        }

        public static SelectList PipelinePofSafetySystem
        {
            get
            {
                return new SelectList(PipelinePofCriteria.SafetySystem, "Key", "Key");
            }
        }
        public static SelectList PipelinePofCover
        {
            get
            {
                return new SelectList(PipelinePofCriteria.CoverOffShore);
            }
        }

        public static SelectList PipelinePofMaterialGrades
        {
            get
            {
                return new SelectList(PipeLineDropdownList.MaterialGrade);
            }
        }

        public static SelectList PipelinePofActivityLevel
        {
            get
            {
                return new SelectList(PipelinePofCriteria.ActivityLevelOffShore, "Key", "Key");
            }
        }

        public static SelectList PipelinePofActivityLevelOnShore
        {
            get
            {
                return new SelectList(PipelinePofCriteria.ActivityLevelOnShore, "Key", "Key");
            }
        }


        public static SelectList PipelinePofDamageHistories
        {
            get
            {
                return new SelectList(PipelinePofCriteria.DamageHistoryOffShore, "Key", "Key");
            }
        }
        public static SelectList PipelinePofStability
        {
            get
            {
                return new SelectList(PipelinePofCriteria.Stability, "Key","Key");
            }
        }
        public static SelectList PipelinePofDebris
        {
            get
            {
                return new SelectList(PipelinePofCriteria.DebrisOffShore, "Key", "Key");
            }
        }
          public static SelectList PofSupport
        {
            get
            {
                return new SelectList(PipelinePofCriteria.Support, "Key", "Key");
            }
        }
        public static SelectList PipelinePofCrossingOffShore
        {
            get
            {
                return new SelectList(PipelinePofCriteria.CrossingOffShore, "Key", "Key");
            }
        }
        public static SelectList PipelinePofCrossing
        {
            get
            {
                return new SelectList(PipelinePofCriteria.Crossing, "Key", "Key");
            }
        }
        public static SelectList PipelinePofLeakHistory
        {
            get
            {
                return new SelectList(PipelinePofCriteria.LeakHistory, "Key", "Key");
            }
        }
        public static SelectList PipelinePofExternalInspectionSurvey
        {
            get
            {
                return new SelectList(PipelinePofCriteria.ExternalInspectionOffShore, "Key", "Key");
            }
        }
        public static SelectList PipelinePofPatrolOffShore
        {
            get
            {
                return new SelectList(PipelinePofCriteria.PatrolOffShore, "Key", "Key");
            }
        }
        public static SelectList PipelinePofPatrol
        {
            get
            {
                return new SelectList(PipelinePofCriteria.Patrol, "Key", "Key");
            }
        }
        public static SelectList PipelinePofPublicAwarenessProgram
        {
            get
            {
                return new SelectList(PipelinePofCriteria.PublicAwarenessProgram, "Key", "Key");
            }
        }
        public static SelectList PipelinePofCPSurvey
        {
            get
            {
                return new SelectList(PipelinePofCriteria.CPSurvey, "Key", "Key");
            }
        }
        public static SelectList PipelinePofCleaningPigging
        {
            get
            {
                return new SelectList(PipelinePofCriteria.CleaningPigging, "Key", "Key");
            }
        }

        #endregion


    }
}