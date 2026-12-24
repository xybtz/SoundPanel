using System.Windows;

namespace SoundPanelUltra;

public partial class SoundNameWindow : Window
{
    public string SoundName => NameTextBox.Text;

    public SoundNameWindow(string suggestedName)
    {
        InitializeComponent();
        Loaded += (_, _) => LanguageService.Apply(this);
        NameTextBox.Text = suggestedName;
        NameTextBox.SelectAll();
        Loaded += (_, _) => NameTextBox.Focus();
    }

    private void Add_Click(object sender, RoutedEventArgs e)
    {
        if (!string.IsNullOrWhiteSpace(NameTextBox.Text))
            DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
