using System.Globalization;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SimRacingSdk.R3e.Setups.Models;

namespace SimRacingSdk.R3e.DataManager.SetupMaps;

// Min, Step and Max are held as text so the cells can update on every keystroke: a double binding would
// reformat "0." or "-" as they're typed.
public partial class SetupControlRowViewModel : ObservableObject
{
    private static readonly Regex GearPairPattern = new(@"^\d+:\d+$");
    private static readonly char[] OptionSeparators = [','];

    // The row as it was when the car was loaded or copied, so rows changed since then can be highlighted: an
    // untouched row beside an edited one shows where a value went into the wrong row.
    private R3eSetupControlSetting? uneditedSetting;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CanHaveRange), nameof(CanHaveOptions), nameof(CanHaveGearCount), nameof(IsEdited))]
    private R3eSetupControlAvailability availability;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEdited))]
    private string gearCountText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEdited))]
    private string maxText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEdited))]
    private string minText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEdited))]
    private string optionsText = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(AcceptSuggestionCommand))]
    private RangeSuggestion? selectedSuggestion;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsEdited))]
    private string stepText = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasSuggestions))]
    private IReadOnlyList<RangeSuggestion> suggestions = [];

    public SetupControlRowViewModel(R3eSetupControlDefinition definition)
    {
        this.Definition = definition;
    }

    public bool CanHaveGearCount => this.Definition.Kind == R3eSetupValueKind.GearSet
                                    && this.Availability != R3eSetupControlAvailability.NotFitted;

    // A fixed compound still has its one option recorded, so the map says which compound the car runs.
    public bool CanHaveOptions => this.Definition.Kind is R3eSetupValueKind.Choice or R3eSetupValueKind.GearSet
                                  && this.Availability != R3eSetupControlAvailability.NotFitted;

    public bool CanHaveRange => this.Availability == R3eSetupControlAvailability.Adjustable && this.TakesRange;

    public R3eSetupControlDefinition Definition { get; }
    public int? GearCount => ParseWholeNumber(this.GearCountText);
    public bool HasSuggestions => this.Suggestions.Count > 0;
    public bool IsEdited => this.uneditedSetting is not null && !IsSameSetting(this.ToSetting(), this.uneditedSetting);
    public string Name => this.Definition.Name;
    public IReadOnlyList<string> Options => this.ParseOptions() ?? [];
    public SetupRange? Range => ParseNumber(this.MinText) is { } min
                                && StepExpression.Evaluate(this.StepText) is { } step
                                && ParseNumber(this.MaxText) is { } max
        ? new SetupRange(min, step, max)
        : null;

    public string Section => this.Definition.Section;
    public string Tab => this.Definition.Tab.ToString();
    public bool TakesGearPairs => this.Definition.Kind == R3eSetupValueKind.GearSet;
    public bool TakesOptions => this.Definition.Kind == R3eSetupValueKind.Choice;
    public bool TakesRange => this.Definition.Kind is R3eSetupValueKind.Number or R3eSetupValueKind.LevelTable;
    public string Unit => this.Definition.MetricUnit;

    public void LoadFrom(R3eSetupControlSetting setting)
    {
        this.Availability = setting.Availability;
        this.GearCountText = setting.GearCount?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        this.MinText = FormatNumber(setting.Min);
        this.StepText = FormatNumber(setting.Step);
        this.MaxText = FormatNumber(setting.Max);
        this.OptionsText = string.Join(", ", setting.Options ?? []);
    }

    public void MarkUnedited()
    {
        this.uneditedSetting = this.ToSetting();
        this.OnPropertyChanged(nameof(this.IsEdited));
    }

    public void FillCommonValuesIfBlank()
    {
        this.FillCommonRangeIfBlank();
        this.FillCommonOptionsIfBlank();
    }

    private void FillCommonRangeIfBlank()
    {
        var commonRange = CommonRanges.For(this.Definition.Control);
        if(commonRange is null || !this.CanHaveRange || !this.IsRangeBlank())
        {
            return;
        }

        this.MinText = FormatNumber(commonRange.Min);
        this.StepText = FormatNumber(commonRange.Step);
        this.MaxText = FormatNumber(commonRange.Max);
    }

    // Called when the Step cell loses focus, so "32.4-28.7" is shown as the 3.7 that gets saved.
    public void ResolveStepExpression()
    {
        if(StepExpression.IsDifference(this.StepText))
        {
            this.StepText = FormatNumber(StepExpression.Evaluate(this.StepText));
        }
    }

    public void SetOptions(IEnumerable<string> options)
    {
        this.OptionsText = string.Join(", ", options);
    }

    public void SetRange(SetupRange range)
    {
        this.Availability = R3eSetupControlAvailability.Adjustable;
        this.MinText = FormatNumber(range.Min);
        this.StepText = FormatNumber(range.Step);
        this.MaxText = FormatNumber(range.Max);
    }

    public string? Problem()
    {
        if(this.Definition.Kind == R3eSetupValueKind.GearSet)
        {
            return this.GearSetProblem();
        }

        if(this.Definition.Control == R3eSetupControl.ActiveMotorGeneratorPreset
           && this.Availability == R3eSetupControlAvailability.Adjustable)
        {
            return MotorGeneratorPresetOptions.Problem(this.Options);
        }

        if(!this.CanHaveRange)
        {
            return null;
        }

        var notANumber = this.NotANumberProblem("min", this.MinText)
                         ?? this.NotAStepProblem()
                         ?? this.NotANumberProblem("max", this.MaxText);
        if(notANumber is not null)
        {
            return notANumber;
        }

        if(this.HasBlankRangeField())
        {
            return $"{this.Tab} {this.Name} is Adjustable but its min, step or max is blank";
        }

        if(StepExpression.Evaluate(this.StepText) is <= 0)
        {
            return $"{this.Tab} {this.Name}'s step must be more than 0";
        }

        return ParseNumber(this.MinText) > ParseNumber(this.MaxText) ? $"{this.Tab} {this.Name}'s min is above its max" : null;
    }

    public R3eSetupControlSetting ToSetting()
    {
        return new R3eSetupControlSetting
        {
            Control = this.Definition.Control,
            Availability = this.Availability,
            GearCount = this.CanHaveGearCount ? ParseWholeNumber(this.GearCountText) : null,
            Min = this.CanHaveRange ? ParseNumber(this.MinText) : null,
            Step = this.CanHaveRange ? StepExpression.Evaluate(this.StepText) : null,
            Max = this.CanHaveRange ? ParseNumber(this.MaxText) : null,
            Options = this.CanHaveOptions ? this.ParseOptions() : null
        };
    }

    private static string FormatNumber(double? value)
    {
        return value?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
    }

    private static bool IsSameSetting(R3eSetupControlSetting setting, R3eSetupControlSetting other)
    {
        return setting with { Options = null } == other with { Options = null }
               && (setting.Options ?? []).SequenceEqual(other.Options ?? []);
    }

    private static bool IsBlankOrNumber(string text)
    {
        return string.IsNullOrWhiteSpace(text) || ParseNumber(text) is not null;
    }

    private static double? ParseNumber(string text)
    {
        return double.TryParse(text.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var value) ? value : null;
    }

    private static int? ParseWholeNumber(string text)
    {
        return int.TryParse(text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? value : null;
    }

    private string? GearSetProblem()
    {
        if(!this.CanHaveGearCount)
        {
            return null;
        }

        var gearCount = ParseWholeNumber(this.GearCountText);
        if(!string.IsNullOrWhiteSpace(this.GearCountText) && gearCount is not > 0)
        {
            return $"{this.Name}'s gear count '{this.GearCountText}' isn't a whole number above 0";
        }

        var pairs = this.ParseOptions() ?? [];
        var badPair = pairs.FirstOrDefault(pair => !GearPairPattern.IsMatch(pair));
        if(badPair is not null)
        {
            return $"{this.Name}'s '{badPair}' isn't a tooth pair like 18:34";
        }

        var risingPair = RisingPairProblem(pairs);
        if(risingPair is not null)
        {
            return $"{this.Name}'s {risingPair}";
        }

        return pairs.Count > 0 && pairs.Count < gearCount
            ? $"{this.Name} lists {pairs.Count} tooth pairs for {gearCount} gears"
            : null;
    }

    // Equal neighbours are allowed: some cars genuinely list the same pair twice.
    private static string? RisingPairProblem(IReadOnlyList<string> pairs)
    {
        for(var index = 1; index < pairs.Count; index++)
        {
            var previousRatio = RatioOf(pairs[index - 1]);
            var ratio = RatioOf(pairs[index]);
            if(ratio > previousRatio)
            {
                return $"'{pairs[index]}' ({FormatRatio(ratio)}) is a higher ratio than '{pairs[index - 1]}' ({FormatRatio(previousRatio)}) before it; "
                       + "pairs must run from the highest ratio down";
            }
        }

        return null;
    }

    private static double RatioOf(string pair)
    {
        var teeth = pair.Split(':');
        var driving = double.Parse(teeth[0], CultureInfo.InvariantCulture);
        var driven = double.Parse(teeth[1], CultureInfo.InvariantCulture);
        return driving > 0 ? driven / driving : double.PositiveInfinity;
    }

    private static string FormatRatio(double ratio)
    {
        return ratio.ToString("0.000", CultureInfo.InvariantCulture);
    }

    // Options still holding another availability's defaults count as blank, so switching Adjustable to Fixed
    // swaps "Auto, #1, #2, #3" for "None" rather than keeping them.
    private void FillCommonOptionsIfBlank()
    {
        var commonOptions = CommonOptions.For(this.Definition.Control, this.Availability);
        var isBlank = string.IsNullOrWhiteSpace(this.OptionsText) || CommonOptions.IsDefault(this.Definition.Control, this.Options);
        if(commonOptions is null || !isBlank)
        {
            return;
        }

        this.SetOptions(commonOptions);
    }

    private bool IsRangeBlank()
    {
        return string.IsNullOrWhiteSpace(this.MinText)
               && string.IsNullOrWhiteSpace(this.StepText)
               && string.IsNullOrWhiteSpace(this.MaxText);
    }

    private bool HasBlankRangeField()
    {
        return string.IsNullOrWhiteSpace(this.MinText)
               || string.IsNullOrWhiteSpace(this.StepText)
               || string.IsNullOrWhiteSpace(this.MaxText);
    }

    private string? NotANumberProblem(string fieldName, string text)
    {
        return IsBlankOrNumber(text) ? null : $"{this.Tab} {this.Name}'s {fieldName} '{text}' isn't a number";
    }

    private string? NotAStepProblem()
    {
        return string.IsNullOrWhiteSpace(this.StepText) || StepExpression.Evaluate(this.StepText) is not null
            ? null
            : $"{this.Tab} {this.Name}'s step '{this.StepText}' isn't a number or a difference like 32.4-28.7";
    }

    // Values a row can no longer hold are cleared rather than left greyed out; saving drops them anyway.
    partial void OnAvailabilityChanged(R3eSetupControlAvailability value)
    {
        this.ClearValuesItCanNoLongerHave();
        this.FillCommonValuesIfBlank();
        this.RefreshSuggestions();
    }

    partial void OnMinTextChanged(string value)
    {
        this.RefreshSuggestions();
    }

    partial void OnStepTextChanged(string value)
    {
        this.RefreshSuggestions();
    }

    partial void OnMaxTextChanged(string value)
    {
        this.RefreshSuggestions();
    }

    private void RefreshSuggestions()
    {
        this.Suggestions = this.CanHaveRange && this.Range is { } range ? RangeSuggestions.For(range) : [];
        this.SelectedSuggestion = this.Suggestions.FirstOrDefault();
    }

    [RelayCommand(CanExecute = nameof(CanAcceptSuggestion))]
    private void AcceptSuggestion()
    {
        this.SetRange(this.SelectedSuggestion!.Range);
    }

    private bool CanAcceptSuggestion()
    {
        return this.SelectedSuggestion is not null;
    }

    private void ClearValuesItCanNoLongerHave()
    {
        if(!this.CanHaveRange)
        {
            this.MinText = string.Empty;
            this.StepText = string.Empty;
            this.MaxText = string.Empty;
        }

        if(!this.CanHaveOptions)
        {
            this.OptionsText = string.Empty;
        }

        if(!this.CanHaveGearCount)
        {
            this.GearCountText = string.Empty;
        }
    }

    private List<string>? ParseOptions()
    {
        var options = this.OptionsText
            .Split(OptionSeparators, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToList();
        return options.Count > 0 ? options : null;
    }
}
