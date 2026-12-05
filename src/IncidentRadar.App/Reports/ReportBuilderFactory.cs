namespace IncidentRadar.App.Reports;

public class ReportBuilderFactory : IReportBuilderFactory
{
    private readonly IReadOnlyDictionary<string, IReportBuilder> _builders;

    public ReportBuilderFactory(IEnumerable<IReportBuilder> builders)
    {
        _builders = builders.ToDictionary(builder => builder.Format);
    }

    public IReportBuilder GetReportBuilder(string outputFormat)
    {
        if (!_builders.TryGetValue(outputFormat, out var builder))
        {
            throw new ArgumentOutOfRangeException(
                nameof(outputFormat), outputFormat, "Неподдерживаемый формат отчёта.");
        }

        return builder;
    }
}
