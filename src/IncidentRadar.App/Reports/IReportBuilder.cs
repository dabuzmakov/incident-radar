using IncidentRadar.App.Analysis;

namespace IncidentRadar.App.Reports;

public interface IReportBuilder
{
    string Format { get; }
    string Extension { get; }

    public string CreateReport(AnalysisResult analysisResult);
}
