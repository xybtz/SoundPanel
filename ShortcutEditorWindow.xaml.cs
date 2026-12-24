using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;

namespace SoundPanelUltra;

public partial class ShortcutEditorWindow : Window
{
    private ShortcutBinding? _captureTarget;

    public ShortcutEditorWindow(IList<ShortcutBinding> bindings)
    {
        InitializeComponent();
        ShortcutList.ItemsSource = bindings;
        Loaded += (_, _) => LanguageService.Apply(this);
    }

    private void EditGesture_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.Button { Tag: ShortcutBinding binding })
            return;

        _captureTarget = binding;
        CaptureStatus.Text = LanguageService.Format("{0}: tuş kombinasyonuna bas… (iptal için Esc)", binding.Label);
        if (sender is System.Windows.Controls.Button button)
            button.Focus();
    }

    private void ShortcutEditor_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (_captureTarget is null)
            return;

        e.Handled = true;
        if (e.Key == Key.Escape)
        {
            CaptureStatus.Text = LanguageService.Translate("Atama iptal edildi.");
            _captureTarget = null;
            return;
        }

        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key is Key.LeftCtrl or Key.RightCtrl or Key.LeftAlt or Key.RightAlt or Key.LeftShift or Key.RightShift or Key.LWin or Key.RWin)
            return;

        var modifiers = Keyboard.Modifiers & (ModifierKeys.Control | ModifierKeys.Alt | ModifierKeys.Shift);
        if (modifiers == ModifierKeys.None)
        {
            CaptureStatus.Text = LanguageService.Translate("Kombinasyonda Ctrl, Alt veya Shift de olmalı.");
            return;
        }

        var virtualKey = KeyInterop.VirtualKeyFromKey(key);
        if (virtualKey == 0)
        {
            CaptureStatus.Text = LanguageService.Translate("Bu tuş atanamıyor. Başka bir tuş dene.");
            return;
        }

        _captureTarget.VirtualKey = virtualKey;
        _captureTarget.KeyName = key.ToString();
        _captureTarget.Modifiers = (uint)modifiers;
        CaptureStatus.Text = $"{_captureTarget.Label}: {_captureTarget.GestureText}";
        _captureTarget = null;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var bindings = ShortcutList.ItemsSource?.Cast<ShortcutBinding>().ToList() ?? new List<ShortcutBinding>();
        var duplicate = bindings.GroupBy(binding => binding.GestureText, StringComparer.OrdinalIgnoreCase)
            .FirstOrDefault(group => group.Count() > 1);
        if (duplicate is not null)
        {
            CaptureStatus.Text = LanguageService.Format("{0} birden fazla işleme atanmış. Her işleme farklı bir kombinasyon ver.", duplicate.Key);
            return;
        }

        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
