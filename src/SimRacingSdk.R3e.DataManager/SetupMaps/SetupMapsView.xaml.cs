using System.Windows;
using System.Windows.Controls;

namespace SimRacingSdk.R3e.DataManager.SetupMaps;

public partial class SetupMapsView : UserControl
{
    public SetupMapsView()
    {
        this.InitializeComponent();
    }

    private void OnStepCellLostFocus(object sender, RoutedEventArgs e)
    {
        if(sender is FrameworkElement { DataContext: SetupControlRowViewModel row })
        {
            row.ResolveStepExpression();
        }
    }
}
