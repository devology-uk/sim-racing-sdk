using System.Globalization;
using System.Text.RegularExpressions;

namespace SimRacingSdk.R3e.DataManager.SetupMaps;

// Lets a step be typed as two neighbouring screen values ("32.4-28.7") instead of working the gap out by hand.
// The gap is rounded to the operands' decimal places, so 32.4-28.7 gives 3.7, not 3.6999999999999993.
public static class StepExpression
{
    private static readonly Regex DifferencePattern = new(@"^\s*(?<first>-?\d*\.?\d+)\s*-\s*(?<second>-?\d*\.?\d+)\s*$");

    public static double? Evaluate(string text)
    {
        return ParseNumber(text) ?? EvaluateDifference(text);
    }

    public static bool IsDifference(string text)
    {
        return ParseNumber(text) is null && EvaluateDifference(text) is not null;
    }

    private static double? EvaluateDifference(string text)
    {
        var match = DifferencePattern.Match(text);
        if(!match.Success)
        {
            return null;
        }

        var first = match.Groups["first"].Value;
        var second = match.Groups["second"].Value;
        var gap = Math.Abs(double.Parse(first, CultureInfo.InvariantCulture) - double.Parse(second, CultureInfo.InvariantCulture));
        return Math.Round(gap, Math.Max(DecimalPlacesOf(first), DecimalPlacesOf(second)));
    }

    private static int DecimalPlacesOf(string number)
    {
        var pointIndex = number.IndexOf('.');
        return pointIndex < 0 ? 0 : number.Length - pointIndex - 1;
    }

    private static double? ParseNumber(string text)
    {
        return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : null;
    }
}
