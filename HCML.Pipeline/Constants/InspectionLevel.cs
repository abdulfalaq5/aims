using System.ComponentModel.DataAnnotations;
using HCML.Proto;

namespace HCML.Pipeline.Constants
{
    public class InspectionLevel
    {
        
    }


    public class PipelineInspectionActivity : InspectionActivities
    {
        public PipelineInspectionActivity()
        {
            
        }
        protected PipelineInspectionActivity(string key, string[] activities): base(key,activities)
        {
        }
        public  override InspectionActivities GetActivities(string level)
        {
            switch (level)
            {
                case "I-1": return I1;
                case "I-2": return I2;
                case "I-3": return I3;
                case "I-4" : return I4;
                case "I-5" : return I5;
                case "I-6" : return I6;
                case "I-7" : return I7;
                default: return I1;
            }
        }
        
        public static PipelineInspectionActivity I1 = new PipelineInspectionActivity("I-1", new[] {
            "I-1",
        });
        public static PipelineInspectionActivity I2 = new PipelineInspectionActivity("I-2", new[] {
            "I-2",
        });
        public static PipelineInspectionActivity I3 = new PipelineInspectionActivity("I-3", new[] {
            "I-3",
        });
        public static PipelineInspectionActivity I4 = new PipelineInspectionActivity("I-4", new[] {
            "I-4",
        });
        public static PipelineInspectionActivity I5 = new PipelineInspectionActivity("I-5", new[] {
            "I-5",
        });
        public static PipelineInspectionActivity I6 = new PipelineInspectionActivity("I-6", new[] {
            "I-6",
        });
        public static PipelineInspectionActivity I7 = new PipelineInspectionActivity("I-7", new[] {
            "I-7",
        });
    }
}