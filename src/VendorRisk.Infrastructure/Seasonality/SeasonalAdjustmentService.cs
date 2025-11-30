using System.Text.Json;
using VendorRisk.Application.Abstractions;
using VendorRisk.Domain.Risk;
using VendorRisk.Domain.ValueObjects;

namespace VendorRisk.Infrastructure.Seasonality;

public sealed class SeasonalAdjustmentService : ISeasonalAdjustmentService
{
    private readonly SeasonalConfig _config;

    public SeasonalAdjustmentService()
    {
        var path = Path.Combine(
            AppContext.BaseDirectory,
            "Seasonality",
            "Data",
            "SeasonalRiskAdjustments.json");

        if (!File.Exists(path))
        {
            _config = new SeasonalConfig(Array.Empty<SeasonalPeriod>());
            return;
        }

        try
        {
            var json = File.ReadAllText(path);
            var cfg = JsonSerializer.Deserialize<SeasonalConfig>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            _config = cfg ?? new SeasonalConfig(Array.Empty<SeasonalPeriod>());
        }
        catch
        {
            _config = new SeasonalConfig(Array.Empty<SeasonalPeriod>());
        }
    }

    public DimensionRisk[] AdjustDimensions(DimensionRisk[] dimensions)
    {
        var period = GetActivePeriod();
        if (period is null)
            return dimensions;

        return dimensions
            .Select(d => AdjustDimension(d, period))
            .ToArray();
    }

    public RiskScore AdjustFinalScore(RiskScore score)
    {
        var period = GetActivePeriod();
        if (period is null)
            return score;

        var multiplier = (period.FinancialMultiplier + period.OperationalMultiplier + period.SecurityMultiplier) / 3.0;

        var adjusted = score.Value * multiplier;
        adjusted = Math.Clamp(adjusted, 0.0, 1.0);

        return RiskScore.From(adjusted);
    }

    private static DimensionRisk AdjustDimension(DimensionRisk dim, SeasonalPeriod period)
    {
        double multiplier = GetMultiplier(dim.Dimension, period);
        double adjusted = Math.Clamp(dim.Score * multiplier, 0.0, 1.0);
        var level = adjusted switch
        {
            <= 0.25 => RiskLevel.Low,
            <= 0.50 => RiskLevel.Medium,
            <= 0.75 => RiskLevel.High,
            _ => RiskLevel.Critical
        };

        return new DimensionRisk(dim.Dimension, adjusted, level, dim.Reasons);
    }

    private static double GetMultiplier(RiskDimension dimension, SeasonalPeriod period) =>
        dimension switch
        {
            RiskDimension.Financial => period.FinancialMultiplier,
            RiskDimension.Operational => period.OperationalMultiplier,
            RiskDimension.Security or RiskDimension.Compliance => period.SecurityMultiplier,
            _ => 1.0
        };

    private SeasonalPeriod? GetActivePeriod()
    {
        var today = DateTime.UtcNow.Date;
        foreach (var p in _config.Periods)
        {
            if (IsInRange(today, p.Start, p.End))
                return p;
        }
        return null;
    }

    private static bool IsInRange(DateTime today, string startMd, string endMd)
    {
        var start = ParseMonthDay(startMd);
        var end = ParseMonthDay(endMd);

        DateTime startDate = new(today.Year, start.Month, start.Day);
        DateTime endDate = new(today.Year, end.Month, end.Day);

        return today >= startDate && today <= endDate;
    }

    private static (int Month, int Day) ParseMonthDay(string md)
    {
        var parts = md.Split('-', StringSplitOptions.RemoveEmptyEntries);
        return (int.Parse(parts[0]), int.Parse(parts[1]));
    }

    private sealed record SeasonalConfig(SeasonalPeriod[] Periods);

    private sealed record SeasonalPeriod(
        string Name,
        string Start,
        string End,
        double FinancialMultiplier,
        double OperationalMultiplier,
        double SecurityMultiplier);
}
