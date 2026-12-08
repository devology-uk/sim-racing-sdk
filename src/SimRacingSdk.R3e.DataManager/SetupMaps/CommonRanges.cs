using SimRacingSdk.R3e.Setups.Models;

namespace SimRacingSdk.R3e.DataManager.SetupMaps;

// Ranges that every car mapped so far shares, filled into an adjustable row whose range is still blank so that
// mapping a car only means checking them. Metric display values, brake bias as the front share.
// Third spring rates are the BMW M4 DTM's: they vary by car, but a starting point beats blank cells.
// Regeneration and Discharge are the Formula RaceRoom X-22's.
public static class CommonRanges
{
    private static readonly SetupRange AbsLevel = new(0.1, 0.01, 0.9);
    private static readonly SetupRange DamperClicks = new(1, 1, 18);

    private static readonly Dictionary<R3eSetupControl, SetupRange> Ranges = new()
    {
        [R3eSetupControl.BrakeBias] = new SetupRange(0, 0.5, 100),
        [R3eSetupControl.BrakePressure] = new SetupRange(80, 1, 100),
        [R3eSetupControl.FrontToeIn] = new SetupRange(-5, 1, 5),
        [R3eSetupControl.RearToeIn] = new SetupRange(-5, 1, 5),
        [R3eSetupControl.FrontSlowBump] = DamperClicks,
        [R3eSetupControl.FrontSlowRebound] = DamperClicks,
        [R3eSetupControl.FrontFastBump] = DamperClicks,
        [R3eSetupControl.FrontFastRebound] = DamperClicks,
        [R3eSetupControl.RearSlowBump] = DamperClicks,
        [R3eSetupControl.RearSlowRebound] = DamperClicks,
        [R3eSetupControl.RearFastBump] = DamperClicks,
        [R3eSetupControl.RearFastRebound] = DamperClicks,
        [R3eSetupControl.FrontThirdSpringRate] = new SetupRange(762.6, 20, 962.6),
        [R3eSetupControl.FrontThirdSpringSlowBump] = DamperClicks,
        [R3eSetupControl.FrontThirdSpringSlowRebound] = DamperClicks,
        [R3eSetupControl.FrontThirdSpringFastBump] = DamperClicks,
        [R3eSetupControl.FrontThirdSpringFastRebound] = DamperClicks,
        [R3eSetupControl.RearThirdSpringRate] = new SetupRange(255.1, 20, 455.1),
        [R3eSetupControl.RearThirdSpringSlowBump] = DamperClicks,
        [R3eSetupControl.RearThirdSpringSlowRebound] = DamperClicks,
        [R3eSetupControl.RearThirdSpringFastBump] = DamperClicks,
        [R3eSetupControl.RearThirdSpringFastRebound] = DamperClicks,
        [R3eSetupControl.EngineBrakingReduction] = new SetupRange(1, 1, 20),
        [R3eSetupControl.EngineMap] = new SetupRange(1, 1, 5),
        [R3eSetupControl.FrontTyrePressure] = new SetupRange(140, 1, 250),
        [R3eSetupControl.RearTyrePressure] = new SetupRange(140, 1, 250),
        [R3eSetupControl.FrontCamber] = new SetupRange(-5, 0.1, 5),
        [R3eSetupControl.RearCamber] = new SetupRange(-5, 0.1, 5),
        [R3eSetupControl.AbsFront] = AbsLevel,
        [R3eSetupControl.AbsRear] = AbsLevel,
        [R3eSetupControl.TractionControlCut] = new SetupRange(0, 1, 100),
        [R3eSetupControl.TractionControlSlip] = new SetupRange(0.2, 0.01, 0.5),
        [R3eSetupControl.TractionControlLateral] = new SetupRange(0.15, 0.01, 0.55),
        [R3eSetupControl.Regeneration] = new SetupRange(0, 10, 100),
        [R3eSetupControl.Discharge] = new SetupRange(0, 10, 100)
    };

    public static SetupRange? For(R3eSetupControl control)
    {
        return Ranges.GetValueOrDefault(control);
    }
}
