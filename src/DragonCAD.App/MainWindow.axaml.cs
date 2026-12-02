using Avalonia.Controls;
using Avalonia.Interactivity;

namespace DragonCAD.App;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Navigate(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not string workspace)
            return;

        WorkspaceTitle.Text = workspace;
        WorkspaceEyebrow.Text = "WORKSPACE";
        WorkspaceSubtitle.Text = workspace == "Command Center"
            ? "Your product engineering work, connected in one place."
            : $"{workspace} workspace foundation. This area will be built on the shared DragonCAD project model.";
    }

    private void OpenElectronics(object? sender, RoutedEventArgs e)
    {
        WorkspaceTitle.Text = "Electronics CAD";
        WorkspaceEyebrow.Text = "ENGINEERING";
        WorkspaceSubtitle.Text = "Schematic capture and PCB design will be the first full engineering workflow.";
    }
}
