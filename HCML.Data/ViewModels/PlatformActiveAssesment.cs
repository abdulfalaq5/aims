using System.Collections.Generic;
using HCML.Pipeline.Models;
using HCML.Proto;
using HCML.Structure.Models;
using HCML.Structure.ViewModels;

namespace HCML.Data.ViewModels
{
    public class PlatformActiveAssesment : ActiveAssesment
    {
        public PlatformActiveAssesment(int iD, int? equipmentid, string name, int platformId, string title, IEnumerable<AssesmentDataInspectionDetail> gp)
        : base(equipmentid, iD,name,title)
        {
            PlatformId = platformId;
            Gp = gp;
        }
        public int PlatformId { get; }

        public IEnumerable<AssesmentDataInspectionDetail> Gp { get; }
    }

    public class ActiveAssesment
    {
        public ActiveAssesment(int? equipmentId, int id, string name, string title)
        {
            EquipmentId = equipmentId;
            ID = id;
            Name = name;
            Title = title;
        }

       

        public int? EquipmentId { get; protected set; }
        public int ID { get; protected set; }
        public string Name { get; protected set; }
        public string Title { get; protected set; }
    }

    public class PipelineActiveAssesment : ActiveAssesment
    {
        public PipelineActiveAssesment(int? equipmentId, int id, string name, string title, int pipelineId,IEnumerable<PipelineRbiRunInspectionDetail> gp ) 
            : base(equipmentId, id, name, title)
        {
            PipelineId = pipelineId;
            Gp = gp;
        }
        public int PipelineId { get; }
        
        public IEnumerable<PipelineRbiRunInspectionDetail> Gp { get; }


    }

    public sealed class MechanicalActiveAssesment : ActiveAssesment
    {
        public MechanicalActiveAssesment(int? equipmentId, int id, string name, string title) : base(equipmentId, id, name, title)
        {
        }

        public string InspectionScope { get;set;}
    }

    public class CraneActiveAssesment : ActiveAssesment
    {
        public CraneActiveAssesment(int? equipmentId, int id, string name, string title, int craneId,
            CraneRbiResult rbiResult) : base(equipmentId, id, name, title)
        {
            CraneId = craneId;
            RbiResult = rbiResult;
        }

        private CraneRbiResult RbiResult {  get;  set; }

        public int CraneId { get; }
        
        private Matrix GetInterval
        {
            get { return new CraneRiskMatrix().GetInterval(RbiResult.ScoreLofBin, RbiResult.ScoreCofBinLetter); }
        }
        public int NextInspectionYear
        {
            get
            {
                int interval;
                if (int.TryParse(GetInterval.Value, out interval))
                {
                    return RbiResult.LastInspectionYear + interval;
                }
                return 0;
            }
        }
       
        public IEnumerable<CraneRbiRunInspectionDetail> Gp
        {
            get
            {

                return new List<CraneRbiRunInspectionDetail>()
                {
new CraneRbiRunInspectionDetail("PUI",$"PUI - {(RbiResult.LastInspectionYear+1)}", (RbiResult.LastInspectionYear+1)),
new CraneRbiRunInspectionDetail("MI","MI - Monthly", NextInspectionYear),
new CraneRbiRunInspectionDetail("QI","QI - Quarterly", NextInspectionYear),
new CraneRbiRunInspectionDetail("AI",$"AI - {RbiResult.LastInspectionYear+1}", (RbiResult.LastInspectionYear+1)),
new CraneRbiRunInspectionDetail("PCI",$"PCI - {NextInspectionYear}", NextInspectionYear),
new CraneRbiRunInspectionDetail("FT",$"FT - {NextInspectionYear}", NextInspectionYear),
                };

            }
        }
        

    }
}