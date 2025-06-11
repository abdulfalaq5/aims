
interface ISummaryData {
	lof: number;
	cof: number;
	totalPl: number;
	platformNames: string;
	ids?: string;
	url?: string;

}
interface ISimpliedSummary {
	rank: string;
	totalAsset: number;
	totalAssetPlanDate: number;
	totalAssetPlanDateWithInspection: number;
	url?: string;

}

class ReportCategories {
	static readonly DesignDocument: String = "DesignDocument";
	static readonly InspectionReport = "InspectionReport";
	static readonly StructuralAssessmentDocument = "StructuralAssessmentDocument";
	static readonly Drawing = "Drawing";
	static readonly Misc = "Misc";
}
export  { ISimpliedSummary, ISummaryData, ReportCategories }