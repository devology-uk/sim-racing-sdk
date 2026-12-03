using System.ComponentModel;
using SimRacingSdk.R3e.Setups.Models;

namespace SimRacingSdk.R3e.DataManager.SetupMaps;

// Most cars share one damper click count, so typing Front Slow Bump's max copies it to every other adjustable
// damper, third spring dampers included, and a damper made adjustable later picks it up too.
// Other dampers can still be set on their own afterwards for the odd car that differs.
public sealed class DamperMaxFollower
{
    private static readonly R3eSetupControl[] FollowerControls =
    [
        R3eSetupControl.FrontSlowRebound,
        R3eSetupControl.FrontFastBump,
        R3eSetupControl.FrontFastRebound,
        R3eSetupControl.RearSlowBump,
        R3eSetupControl.RearSlowRebound,
        R3eSetupControl.RearFastBump,
        R3eSetupControl.RearFastRebound,
        R3eSetupControl.FrontThirdSpringSlowBump,
        R3eSetupControl.FrontThirdSpringSlowRebound,
        R3eSetupControl.FrontThirdSpringFastBump,
        R3eSetupControl.FrontThirdSpringFastRebound,
        R3eSetupControl.RearThirdSpringSlowBump,
        R3eSetupControl.RearThirdSpringSlowRebound,
        R3eSetupControl.RearThirdSpringFastBump,
        R3eSetupControl.RearThirdSpringFastRebound
    ];

    private readonly List<SetupControlRowViewModel> followers;
    private readonly SetupControlRowViewModel leader;
    private bool isPaused;

    public DamperMaxFollower(IReadOnlyList<SetupControlRowViewModel> rows)
    {
        this.leader = rows.First(row => row.Definition.Control == R3eSetupControl.FrontSlowBump);
        this.followers = rows.Where(row => FollowerControls.Contains(row.Definition.Control)).ToList();

        this.leader.PropertyChanged += this.OnLeaderChanged;
        foreach(var follower in this.followers)
        {
            follower.PropertyChanged += this.OnFollowerChanged;
        }
    }

    // Loading a saved map must keep its own values rather than have the leader overwrite them.
    public void WhilePaused(Action action)
    {
        this.isPaused = true;
        try
        {
            action();
        }
        finally
        {
            this.isPaused = false;
        }
    }

    private void OnLeaderChanged(object? sender, PropertyChangedEventArgs e)
    {
        if(this.isPaused || e.PropertyName != nameof(SetupControlRowViewModel.MaxText))
        {
            return;
        }

        foreach(var follower in this.followers)
        {
            this.CopyLeaderMaxTo(follower);
        }
    }

    private void OnFollowerChanged(object? sender, PropertyChangedEventArgs e)
    {
        if(this.isPaused || e.PropertyName != nameof(SetupControlRowViewModel.Availability) || sender is not SetupControlRowViewModel follower)
        {
            return;
        }

        this.CopyLeaderMaxTo(follower);
    }

    private void CopyLeaderMaxTo(SetupControlRowViewModel follower)
    {
        if(!this.leader.CanHaveRange || !follower.CanHaveRange || string.IsNullOrWhiteSpace(this.leader.MaxText))
        {
            return;
        }

        follower.MaxText = this.leader.MaxText;
    }
}
