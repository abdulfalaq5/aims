using Aims.Application.Services;
using CsvHelper.Configuration.Attributes;
using HCML.Mechanical.ViewModels;

namespace HCML.Web.Models;

public class ExportInspectionPlanDto
{
    [Index(0)]
    public string Funcloc { get; set; }
    [Index(1)]
    public string SAPNumber { get; set; }
    [Index(2)]
    public string ActivityType { get; set; }
    [Index(3)]
    public string Remarks { get; set; }

    public ExportInspectionPlanDto()
    {
            
    }
    public ExportInspectionPlanDto(InspectionAssessmentCalculation model, MechanicalComponentViewModel component)
    {
        Funcloc = component.FuncLoc;
        SAPNumber = component.SAPNumber;
        ActivityType = model.InspectionScope;
        Remarks = model.MitigationRecommendation;
    }
}