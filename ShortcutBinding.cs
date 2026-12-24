using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace SoundPanelUltra;

public sealed class ShortcutBinding : INotifyPropertyChanged
{
    private int _virtualKey;
    private string _keyName;
    private uint _modifiers;

    public string ActionId { get; }
    private readonly string _label;
    public string Label => LanguageService.Translate(_label);

    public int VirtualKey
    {
        get => _virtualKey;
        set { if (_virtualKey != value) { _virtualKey = value; OnPropertyChanged(); OnPropertyChanged(nameof(GestureText)); } }
    }

    public string KeyName
    {
        get => _keyName;
        set { if (_keyName != value) { _keyName = value; OnPropertyChanged(); OnPropertyChanged(nameof(GestureText)); } }
    }

    public uint Modifiers
    {
        get => _modifiers;
        set { if (_modifiers != value) { _modifiers = value; OnPropertyChanged(); OnPropertyChanged(nameof(GestureText)); } }
    }

    public string GestureText
    {
        get
        {
            var parts = new List<string>();
            if ((Modifiers & 0x0002) != 0) parts.Add("Ctrl");
            if ((Modifiers & 0x0001) != 0) parts.Add("Alt");
            if ((Modifiers & 0x0004) != 0) parts.Add("Shift");
            if ((Modifiers & 0x0008) != 0) parts.Add("Win");
            parts.Add(KeyName);
            return string.Join("+", parts);
        }
    }

    public ShortcutBinding(string actionId, string label, int virtualKey, string keyName, uint modifiers)
    {
        ActionId = actionId;
        _label = label;
        _virtualKey = virtualKey;
        _keyName = keyName;
        _modifiers = modifiers;
    }

    public ShortcutBinding Copy() => new(ActionId, Label, VirtualKey, KeyName, Modifiers);

    public event PropertyChangedEventHandler? PropertyChanged;
    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
