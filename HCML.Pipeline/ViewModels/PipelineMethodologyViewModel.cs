using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using HCML.Proto;
using HCML.Proto.Base;

namespace HCML.Pipeline.ViewModels
{

    public class PipelineMethodologyViewModel : IAudited
    {
        [Key]
        public int ID { get; set; }

        

        [MaxLength(250)]
        [Required]
        [Display(Name = "Methodology Name")]
        public string MethodologyName { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public string ModifiedBy { get; set; }

        public ICollection<PipelineMethodologyInspectionViewModel> MethodologyInspections { get; set; }

        public void Init()
        {
            MethodologyInspections = new List<PipelineMethodologyInspectionViewModel>
            {
                new PipelineMethodologyInspectionViewModel{ InspectionMethod = "CIPS/DCVG (Onshore)", InspectionScope="I-1", PipelineMethodologyInspectionIntervals = new[]
                {
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Low.Rank, Interval=8, TimeUnit=TimeUnit.Year },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Medium.Rank, Interval=6      , TimeUnit=TimeUnit.Year    },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.High.Rank, Interval=4        , TimeUnit=TimeUnit.Year    },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Intolerable.Rank, Interval=2 , TimeUnit=TimeUnit.Year },
                }
                },
new PipelineMethodologyInspectionViewModel{InspectionMethod="UT Thickness (Riser & Onshore)"     ,InspectionScope="I-2" ,     PipelineMethodologyInspectionIntervals = new[]
                {
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Low.Rank, Interval=4         , TimeUnit=TimeUnit.Year    },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Medium.Rank, Interval=3      , TimeUnit=TimeUnit.Year    },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.High.Rank, Interval=2        , TimeUnit=TimeUnit.Year    },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Intolerable.Rank, Interval=1 , TimeUnit=TimeUnit.Year },
                }       },
new PipelineMethodologyInspectionViewModel{InspectionMethod="CP Survey (Onshore)",InspectionScope="I-3"   ,     PipelineMethodologyInspectionIntervals = new[]
                {
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Low.Rank, Interval=3, TimeUnit=TimeUnit.Monthly },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Medium.Rank, Interval=3     , TimeUnit=TimeUnit.Monthly},
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.High.Rank, Interval=3       , TimeUnit=TimeUnit.Monthly},
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Intolerable.Rank, Interval=3, TimeUnit=TimeUnit.Monthly },
                }                    },
new PipelineMethodologyInspectionViewModel{InspectionMethod="Patrol (Onshore)",InspectionScope="I-4"      ,     PipelineMethodologyInspectionIntervals = new[]
                {
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Low.Rank, TimeUnit=TimeUnit.SemiAnnual},
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Medium.Rank, TimeUnit = TimeUnit.Quarterly },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.High.Rank, TimeUnit = TimeUnit.Monthly },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Intolerable.Rank, TimeUnit = TimeUnit.Weekly},
                }                 },
new PipelineMethodologyInspectionViewModel{InspectionMethod="Patrol (Offshore)",InspectionScope="I-5"      ,     PipelineMethodologyInspectionIntervals = new[]
                {
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Low.Rank, TimeUnit=TimeUnit.Annualy },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Medium.Rank, Interval=6, TimeUnit= TimeUnit.Monthly },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.High.Rank, Interval=3,TimeUnit=TimeUnit.Monthly },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Intolerable.Rank, TimeUnit= TimeUnit.Monthly },
                }                 },
new PipelineMethodologyInspectionViewModel{InspectionMethod="ROV/Visual/Geophysical Survey (include CP reading)"    ,InspectionScope="I-6" ,     PipelineMethodologyInspectionIntervals = new[]
                {
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Low.Rank,           Interval=8, TimeUnit=TimeUnit.Year },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Medium.Rank,        Interval=6, TimeUnit=TimeUnit.Year },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.High.Rank,          Interval=4, TimeUnit=TimeUnit.Year },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Intolerable.Rank,   Interval=2, TimeUnit=TimeUnit.Year },
                }    },
new PipelineMethodologyInspectionViewModel{InspectionMethod="In-Line Inspection",InspectionScope="I-7" ,     PipelineMethodologyInspectionIntervals = new[]
                {
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Low.Rank,           Interval=8, TimeUnit= TimeUnit.Year },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Medium.Rank,        Interval=6, TimeUnit= TimeUnit.Year },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.High.Rank,          Interval=4, TimeUnit= TimeUnit.Year },
                    new PipelineMethodologyInspectionIntervalViewModel{ MaximumRisk=RiskRanking.Intolerable.Rank,   Interval=2, TimeUnit= TimeUnit.Year },
                }     }

            };
        }

    }

    public class PipelineMethodologyInspectionViewModel
    {
        [Key]
        public int ID { get; set; }

        public int PipelineMethodologyId { get; set; }

        public PipelineMethodologyViewModel PipelineMethodology { get; set; }

        [MaxLength(250)]
        public string InspectionMethod { get; set; }


        [MaxLength(50)]
        public string InspectionScope { get; set; }

        public ICollection<PipelineMethodologyInspectionIntervalViewModel> PipelineMethodologyInspectionIntervals { get; set; }


    }
    public class PipelineMethodologyInspectionIntervalViewModel
    {
        [Key]
        public int ID { get; set; }

        public int PipelineMethodologyInspectionId { get; set; }
        public PipelineMethodologyInspectionViewModel PipelineMethodologyInspection { get; set; }

        [MaxLength(100)]
        public string MaximumRisk { get; set; }

        public int? Interval { get; set; }
        [MaxLength(100)]
        public string TimeUnit { get; set; }
    }
}
