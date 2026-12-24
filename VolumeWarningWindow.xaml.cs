using System.Windows;

namespace SoundPanelUltra;

public partial class VolumeWarningWindow : Window
{
    public bool DontShowAgain => DontShowAgainCheckBox.IsChecked == true;

    public VolumeWarningWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => LanguageService.Apply(this);
    }

    private void Acknowledge_Click(object sender, RoutedEventArgs e) => Close();
}
