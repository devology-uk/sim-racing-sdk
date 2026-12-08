using System.Globalization;

namespace SimRacingSdk.R3e.DataManager.SetupMaps;

// The setup screen rounds what it shows, so a step read off it can be slightly out, or a Min or Max
// mistyped. A range that doesn't divide into a whole number of steps is the tell, and these are the fixes
// that would make it whole.
public static class RangeSuggestions
{
    private const int Decimals = 4;
    private const double WholeTolerance = 0.01;

    public static IReadOnlyList<RangeSuggestion> For(SetupRange range)
    {
        var span = range.Max - range.Min;
        if(range.Step <= 0 || span <= 0)
        {
            return [];
        }

        var clicks = span / range.Step;
        if(IsWhole(clicks))
        {
            return [];
        }

        var nearestClicks = NearestClicks(clicks);
        return ClickCountsAround(clicks)
               .Select(count => StepFor(range, count))
               .Append(MaxFor(range, nearestClicks))
               .Append(MinFor(range, nearestClicks))
               .DistinctBy(suggestion => suggestion.Range)
               .ToList();
    }

    private static bool IsWhole(double clicks)
    {
        return Math.Abs(clicks - Math.Round(clicks)) <= WholeTolerance;
    }

    private static int NearestClicks(double clicks)
    {
        return Math.Max(1, (int)Math.Round(clicks));
    }

    private static IEnumerable<int> ClickCountsAround(double clicks)
    {
        var nearest = NearestClicks(clicks);
        var other = clicks < nearest ? nearest - 1 : nearest + 1;
        return other >= 1 ? [nearest, other] : [nearest];
    }

    private static RangeSuggestion StepFor(SetupRange range, int clicks)
    {
        var step = Math.Round((range.Max - range.Min) / clicks, Decimals);
        return new RangeSuggestion($"Step {Format(step)} ({ClicksLabel(clicks)})", range with { Step = step });
    }

    private static RangeSuggestion MaxFor(SetupRange range, int clicks)
    {
        var max = Math.Round(range.Min + range.Step * clicks, Decimals);
        return new RangeSuggestion($"Max {Format(max)} (step {Format(range.Step)}, {ClicksLabel(clicks)})", range with { Max = max });
    }

    private static RangeSuggestion MinFor(SetupRange range, int clicks)
    {
        var min = Math.Round(range.Max - range.Step * clicks, Decimals);
        return new RangeSuggestion($"Min {Format(min)} (step {Format(range.Step)}, {ClicksLabel(clicks)})", range with { Min = min });
    }

    private static string ClicksLabel(int clicks)
    {
        return clicks == 1 ? "1 click" : $"{clicks} clicks";
    }

    private static string Format(double value)
    {
        return value.ToString("0.####", CultureInfo.InvariantCulture);
    }
}
