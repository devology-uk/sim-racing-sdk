using System.Globalization;

namespace SimRacingSdk.R3e.DataManager.SetupMaps;

// The setup screen rounds what it shows, so a step read off it can be slightly out, or a Min or Max
// mistyped. A range whose last click wouldn't show as Max on screen is the tell, and these are the fixes
// that would make it land there.
public static class RangeSuggestions
{
    private const int Decimals = 4;
    private const int MinimumScreenDecimals = 1;
    private const double SameValueTolerance = 1e-9;

    public static IReadOnlyList<RangeSuggestion> For(SetupRange range)
    {
        var span = range.Max - range.Min;
        if(range.Step <= 0 || span <= 0)
        {
            return [];
        }

        var clicks = span / range.Step;
        if(LastClickShowsAsMax(range, NearestClicks(clicks)))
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

    // A step worked out from two rounded screen values (53 - 35.5 = 17.5 for a true 17.5125) passes a
    // loose click-count tolerance but drifts off Max by the last click, so compare at the screen's precision.
    private static bool LastClickShowsAsMax(SetupRange range, int clicks)
    {
        var lastClick = Math.Round(range.Min + range.Step * clicks, ScreenDecimals(range), MidpointRounding.AwayFromZero);
        return Math.Abs(lastClick - range.Max) <= SameValueTolerance;
    }

    private static int ScreenDecimals(SetupRange range)
    {
        return Math.Max(MinimumScreenDecimals, Math.Max(DecimalPlacesOf(range.Min), DecimalPlacesOf(range.Max)));
    }

    private static int DecimalPlacesOf(double value)
    {
        var text = Format(value);
        var point = text.IndexOf('.');
        return point < 0 ? 0 : text.Length - point - 1;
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
