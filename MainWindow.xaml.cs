using System.Windows;
using System.IO;
using System.Text.Json;
using System.Collections.ObjectModel;
using System.Runtime.InteropServices;
using System.Windows.Interop;
using NAudio.CoreAudioApi;
using NAudio.Wave;
using RNNoise.NET;

namespace SoundPanelUltra;

public partial class MainWindow : Window
{
    private const int WmHotkey = 0x0312;
    private const uint ModAlt = 0x0001;
    private const uint ModControl = 0x0002;
    private const uint ModNoRepeat = 0x4000;
    private const int HotkeyBaseId = 100;
    private readonly string _settingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SoundPanelUltra",
        "settings.json");
    private bool _dontShowVolumeWarning;
    private bool _wasAboveNormal;
    private readonly ObservableCollection<AudioOutputOption> _outputDevices = new();
    private readonly ObservableCollection<AudioInputOption> _inputDevices = new();
    private MMDeviceEnumerator? _deviceEnumerator;
    private bool _updatingAudioControls;
    private readonly ObservableCollection<AudioClip> _soundboardClips = new();
    private WasapiPlayer? _soundboardPlayer;
    private AudioFileReader? _soundboardReader;
    private string? _currentlyPlayingClipPath;
    private WasapiRecorder? _micRouteRecorder;
    private WasapiPlayer? _micRoutePlayer;
    private BufferedWaveProvider? _micRouteBuffer;
    private WasapiRecorder? _noiseRecorder;
    private WasapiPlayer? _noisePlayer;
    private BufferedWaveProvider? _noiseBuffer;
    private Denoiser? _noiseDenoiser;
    private float _noiseBlend = 0.35f;
    private float _micSoftwareGain = 1f;
    private bool _updatingMicGain;
    private List<ShortcutBinding> _shortcutBindings = CreateDefaultShortcuts();
    private HwndSource? _hotkeySource;
    private IntPtr _hotkeyWindowHandle;
    private readonly HashSet<int> _registeredHotkeys = new();

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint virtualKey);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    public MainWindow()
    {
        LanguageService.Language = LoadLanguage();
        _dontShowVolumeWarning = LoadDontShowAgain();
        InitializeComponent();
        LanguageCombo.ItemsSource = LanguageService.Options;
        LanguageCombo.SelectedValue = LanguageService.Language;
        OutputDeviceCombo.ItemsSource = _outputDevices;
        SoundTiles.ItemsSource = _soundboardClips;
        LoadOutputDevices();
        var virtualCableTargets = _outputDevices.Where(d =>
                d.FriendlyName.Contains("CABLE Input", StringComparison.OrdinalIgnoreCase) ||
                d.FriendlyName.Contains("VB-Audio", StringComparison.OrdinalIgnoreCase))
            .OrderBy(d => d.FriendlyName.Contains("CABLE Input", StringComparison.OrdinalIgnoreCase) ? 0 : 1)
            .ThenBy(d => d.FriendlyName, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
        MicRouteDeviceCombo.ItemsSource = virtualCableTargets;
        MicRouteDeviceCombo.SelectedItem = virtualCableTargets.FirstOrDefault(d =>
            d.FriendlyName.StartsWith("CABLE Input", StringComparison.OrdinalIgnoreCase)) ?? virtualCableTargets.FirstOrDefault();
        LoadInputDevices();
        LoadSoundboardClips();
        LoadShortcuts();
        UpdateShortcutHint();
        SourceInitialized += (_, _) => RegisterGlobalHotkeys();
        Closing += (_, _) =>
        {
            UnregisterGlobalHotkeys();
            StopNoiseSuppression();
            StopMicRouting();
            StopSoundPlayback();
            foreach (var option in _outputDevices)
                option.Device.Dispose();
            foreach (var option in _inputDevices)
                option.Device.Dispose();
            _deviceEnumerator?.Dispose();
        };
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e) => LanguageService.Apply(this);

    private void LanguageCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (!IsLoaded || LanguageCombo.SelectedValue is not string language)
            return;

        LanguageService.Language = language;
        LanguageCombo.IsDropDownOpen = false;
        SaveSettings();
        LanguageService.Apply(this);
        UpdateShortcutHint();
        MicRouteButton.Content = LanguageService.Translate(_micRouteRecorder is null
            ? "Kulaklık sesini mikrofona ver" : "Yönlendirmeyi durdur");
        if (_micRouteRecorder is null && MicRouteDeviceCombo.SelectedItem is AudioOutputOption target)
            MicRouteHint.Text = LanguageService.Format("Yönlendirme hedefi: {0}", target.FriendlyName);
        else if (_micRouteRecorder is not null)
            MicRouteHint.Text = LanguageService.Translate("Yönlendirme etkin.");
        NoiseButton.Content = LanguageService.Translate(_noiseRecorder is null
            ? "Gürültü azaltmayı başlat" : "Gürültü azaltmayı durdur");
        if (_noiseRecorder is null)
            NoiseHint.Text = LanguageService.Translate("Filtrelenmiş mikrofon sesi sanal kabloya gönderilir.");
        else if (NoiseInputCombo.SelectedItem is AudioInputOption microphone && MicRouteDeviceCombo.SelectedItem is AudioOutputOption virtualCable)
            NoiseHint.Text = LanguageService.Format("Etkin: {0} → {1}. Uygulamada mikrofon olarak CABLE Output seç.", microphone.FriendlyName, virtualCable.FriendlyName);
        if (_currentlyPlayingClipPath is null)
            SoundboardHint.Text = _soundboardClips.Count == 0
                ? LanguageService.Translate("Ses dosyası ekleyerek başla.")
                : LanguageService.Format("{0} kayıtlı ses hazır.", _soundboardClips.Count);
        else if (_soundboardClips.FirstOrDefault(clip => clip.Path == _currentlyPlayingClipPath) is { } playingClip)
            SoundboardHint.Text = LanguageService.Format("Mikrofona gönderiliyor: {0}", playingClip.Name);
        NoiseLevelDescription.Text = LanguageService.Translate(_noiseBlend <= 0.4f
            ? "Hafif filtreleme · daha doğal ses"
            : _noiseBlend < 1f ? "Orta filtreleme · dengeli ses" : "Ultra filtreleme · en güçlü temizleme");
    }

    private void TitleBar_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
            return;
        }

        if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed)
            DragMove();
    }

    private void MinimizeWindow_Click(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void MaximizeWindow_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
        MaximizeWindowButton.Content = WindowState == WindowState.Maximized ? "❐" : "□";
    }

    private void CloseWindow_Click(object sender, RoutedEventArgs e) => Close();

    private void RegisterGlobalHotkeys()
    {
        if (_hotkeyWindowHandle == IntPtr.Zero)
            _hotkeyWindowHandle = new WindowInteropHelper(this).Handle;
        if (_hotkeySource is null)
        {
            _hotkeySource = HwndSource.FromHwnd(_hotkeyWindowHandle);
            _hotkeySource?.AddHook(HandleHotkeyMessage);
        }

        ClearRegisteredHotkeys();

        var failed = new List<string>();
        for (var index = 0; index < _shortcutBindings.Count; index++)
        {
            var binding = _shortcutBindings[index];
            RegisterShortcut(HotkeyBaseId + index, binding.VirtualKey, binding.Modifiers, binding.GestureText, failed);
        }

        UpdateShortcutHint(failed);
    }

    private void RegisterShortcut(int id, int virtualKey, uint modifiers, string label, List<string> failed)
    {
        if (RegisterHotKey(_hotkeyWindowHandle, id, modifiers | ModNoRepeat, (uint)virtualKey))
            _registeredHotkeys.Add(id);
        else
            failed.Add(label);
    }

    private IntPtr HandleHotkeyMessage(IntPtr hwnd, int message, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (message != WmHotkey)
            return IntPtr.Zero;

        var index = wParam.ToInt32() - HotkeyBaseId;
        if (index >= 0 && index < _shortcutBindings.Count)
        {
            var binding = _shortcutBindings[index];
            if (binding.ActionId == "mic-route")
                MicRouteButton_Click(MicRouteButton, new RoutedEventArgs());
            else if (binding.ActionId == "noise-filter")
                NoiseButton_Click(NoiseButton, new RoutedEventArgs());
            else if (binding.ActionId == "stop-sound")
                StopSound_Click(StopSoundButton, new RoutedEventArgs());
            else if (binding.ActionId.StartsWith("sound-", StringComparison.Ordinal) &&
                     int.TryParse(binding.ActionId.AsSpan("sound-".Length), out var soundNumber) &&
                     soundNumber > 0 && soundNumber <= _soundboardClips.Count)
                PlaySound(_soundboardClips[soundNumber - 1]);
        }

        handled = true;
        return IntPtr.Zero;
    }

    private void UnregisterGlobalHotkeys()
    {
        _hotkeySource?.RemoveHook(HandleHotkeyMessage);
        _hotkeySource = null;
        ClearRegisteredHotkeys();
    }

    private void ClearRegisteredHotkeys()
    {
        foreach (var id in _registeredHotkeys)
            UnregisterHotKey(_hotkeyWindowHandle, id);
        _registeredHotkeys.Clear();
    }

    private void EditShortcuts_Click(object sender, RoutedEventArgs e)
    {
        var editedBindings = _shortcutBindings.Select(binding => binding.Copy()).ToList();
        var editor = new ShortcutEditorWindow(editedBindings) { Owner = this };
        ClearRegisteredHotkeys();
        try
        {
            if (editor.ShowDialog() == true)
            {
                _shortcutBindings = editedBindings;
                SaveSettings();
            }
        }
        finally
        {
            RegisterGlobalHotkeys();
        }
    }

    private void UpdateShortcutHint(IReadOnlyList<string>? failed = null)
    {
        var soundBindings = _shortcutBindings.Where(binding => binding.ActionId.StartsWith("sound-", StringComparison.Ordinal));
        var soundText = string.Join("  ", soundBindings.Select(binding => binding.GestureText));
        var micText = _shortcutBindings.FirstOrDefault(binding => binding.ActionId == "mic-route")?.GestureText ?? "—";
        var noiseText = _shortcutBindings.FirstOrDefault(binding => binding.ActionId == "noise-filter")?.GestureText ?? "—";
        var stopText = _shortcutBindings.FirstOrDefault(binding => binding.ActionId == "stop-sound")?.GestureText ?? "—";
        HotkeyHint.Text = $"{soundText}  {LanguageService.Translate("Ses çal")}\n{stopText}  {LanguageService.Translate("Durdur")}\n{micText}  {LanguageService.Translate("Yönlendir")}\n{noiseText}  {LanguageService.Translate("Gürültü filtresi")}";
        if (failed is { Count: > 0 })
            HotkeyHint.Text += $"\n{LanguageService.Translate("Kullanımda")}: {string.Join(", ", failed)}";
    }

    private static List<ShortcutBinding> CreateDefaultShortcuts()
    {
        var bindings = new List<ShortcutBinding>
        {
            new("mic-route", "Kulaklık sesini mikrofona yönlendir", 'M', "M", ModControl | ModAlt),
            new("noise-filter", "Gürültü filtresini aç/kapat", 'N', "N", ModControl | ModAlt),
            new("stop-sound", "Ses panosunu durdur", 'S', "S", ModControl | ModAlt)
        };
        for (var index = 1; index <= 9; index++)
        {
            var keyName = $"D{index}";
            bindings.Add(new ShortcutBinding($"sound-{index}", $"Ses kutucuğu {index}", '0' + index, keyName, ModControl | ModAlt));
        }
        return bindings;
    }

    private void MasterVolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (MasterVolumeText is null)
            return;

        var volume = (int)Math.Round(MasterVolumeSlider.Value);
        MasterVolumeText.Text = $"{volume}%";

        if (!_updatingAudioControls && SelectedOutput is { } output)
            output.Device.AudioEndpointVolume.MasterVolumeLevelScalar = (float)Math.Clamp(MasterVolumeSlider.Value / 100.0, 0.0, 1.0);

        var isAboveNormal = volume > 100;
        if (isAboveNormal && !_wasAboveNormal && !_dontShowVolumeWarning && IsLoaded)
        {
            var warning = new VolumeWarningWindow { Owner = this };
            warning.ShowDialog();
            if (warning.DontShowAgain)
            {
                _dontShowVolumeWarning = true;
                SaveDontShowAgain();
            }
        }

        _wasAboveNormal = isAboveNormal;
    }

    private void ChannelVolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (LeftVolumeText is null || RightVolumeText is null)
            return;

        LeftVolumeText.Text = $"{(int)Math.Round(LeftVolumeSlider.Value)}%";
        RightVolumeText.Text = $"{(int)Math.Round(RightVolumeSlider.Value)}%";

        if (!_updatingAudioControls && SelectedOutput is { } output && output.Device.AudioEndpointVolume.Channels.Count >= 2)
        {
            output.Device.AudioEndpointVolume.Channels[0].VolumeLevelScalar = (float)(LeftVolumeSlider.Value / 100.0);
            output.Device.AudioEndpointVolume.Channels[1].VolumeLevelScalar = (float)(RightVolumeSlider.Value / 100.0);
        }
    }

    private AudioOutputOption? SelectedOutput => OutputDeviceCombo.SelectedItem as AudioOutputOption;

    private void NoiseLevel_Checked(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.RadioButton { Tag: string tag } ||
            !float.TryParse(tag, System.Globalization.CultureInfo.InvariantCulture, out var blend))
            return;

        _noiseBlend = blend;
        if (NoiseLevelDescription is null)
            return;
        NoiseLevelDescription.Text = blend switch
        {
            <= 0.4f => LanguageService.Translate("Hafif filtreleme · daha doğal ses"),
            < 1f => LanguageService.Translate("Orta filtreleme · dengeli ses"),
            _ => LanguageService.Translate("Ultra filtreleme · en güçlü temizleme")
        };
    }

    private void NoiseInputCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (NoiseInputCombo.SelectedItem is not AudioInputOption microphone || MicGainSlider is null)
            return;

        try
        {
            _updatingMicGain = true;
            MicGainSlider.Value = microphone.Device.AudioEndpointVolume.MasterVolumeLevelScalar * 100.0;
            MicGainText.Text = $"{(int)Math.Round(MicGainSlider.Value)}%";
            _micSoftwareGain = 1f;
        }
        catch (Exception ex)
        {
            NoiseHint.Text = LanguageService.Format("Mikrofon seviyesi okunamadı: {0}", ex.Message);
        }
        finally
        {
            _updatingMicGain = false;
        }
    }

    private void MicGainSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (MicGainText is null)
            return;

        var level = (int)Math.Round(MicGainSlider.Value);
        MicGainText.Text = $"{level}%";
        _micSoftwareGain = level > 100 ? level / 100f : 1f;

        if (_updatingMicGain || NoiseInputCombo.SelectedItem is not AudioInputOption microphone)
            return;

        try
        {
            microphone.Device.AudioEndpointVolume.MasterVolumeLevelScalar = Math.Clamp(level / 100f, 0f, 1f);
            if (level > 100 && _noiseRecorder is null)
                NoiseHint.Text = LanguageService.Translate("%100 üzeri güçlendirmeyi kullanmak için gürültü azaltmayı başlat. Ses CABLE Output'a gönderilir.");
            else if (_noiseRecorder is not null)
                NoiseHint.Text = LanguageService.Format("Etkin: {0} · mikrofon kazancı {1}%.", microphone.FriendlyName, level);
        }
        catch (Exception ex)
        {
            NoiseHint.Text = LanguageService.Format("Mikrofon seviyesi ayarlanamadı: {0}", ex.Message);
        }
    }

    private void NoiseButton_Click(object sender, RoutedEventArgs e)
    {
        if (_noiseRecorder is not null)
        {
            StopNoiseSuppression();
            return;
        }

        if (NoiseInputCombo.SelectedItem is not AudioInputOption microphone)
        {
            MessageBox.Show(LanguageService.Translate("Önce kullanacağın fiziksel mikrofonu seç."), LanguageService.Translate("Gürültü azaltma"), MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (MicRouteDeviceCombo.SelectedItem is not AudioOutputOption virtualCable)
        {
            MessageBox.Show(LanguageService.Translate("VB-CABLE giriş aygıtı bulunamadı. Çıkış hedefini seç veya VB-CABLE kurulumunu kontrol et."), LanguageService.Translate("Gürültü azaltma"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            _noiseDenoiser = new Denoiser();
            var floatFormat = WaveFormat.CreateIeeeFloatWaveFormat(48000, 1);
            _noiseRecorder = new WasapiRecorderBuilder()
                .WithDevice(microphone.Device)
                .WithFormat(floatFormat)
                .WithBufferLength(10)
                .Build();
            _noiseBuffer = new BufferedWaveProvider(floatFormat, TimeSpan.FromMilliseconds(750))
            {
                ReadFully = true,
                DiscardOnBufferOverflow = true
            };
            _noisePlayer = new WasapiPlayerBuilder()
                .WithDevice(virtualCable.Device)
                .WithSharedMode()
                .WithLatency(30)
                .Build();
            _noisePlayer.Init(_noiseBuffer);
            _noiseRecorder.DataAvailable += NoiseRecorder_DataAvailable;
            _noisePlayer.Play();
            _noiseRecorder.StartRecording();
            NoiseInputCombo.IsEnabled = false;
            MicRouteDeviceCombo.IsEnabled = false;
            NoiseButton.Content = LanguageService.Translate("Gürültü azaltmayı durdur");
            NoiseButton.Background = System.Windows.Media.Brushes.DarkRed;
            NoiseHint.Text = LanguageService.Format("Etkin: {0} → {1}. Uygulamada mikrofon olarak CABLE Output seç.", microphone.FriendlyName, virtualCable.FriendlyName);
        }
        catch (Exception ex)
        {
            StopNoiseSuppression();
            NoiseHint.Text = LanguageService.Translate("Filtre başlatılamadı.");
            MessageBox.Show(LanguageService.Format("RNNoise filtresi başlatılamadı: {0}", ex.Message), LanguageService.Translate("Gürültü azaltma"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void NoiseRecorder_DataAvailable(ReadOnlySpan<byte> audio, AudioClientBufferFlags flags, long devicePosition, long qpcPosition)
    {
        if (_noiseDenoiser is null || _noiseBuffer is null || audio.Length < sizeof(float))
            return;

        var sampleCount = audio.Length / sizeof(float);
        var samples = new float[sampleCount];
        MemoryMarshal.Cast<byte, float>(audio[..(sampleCount * sizeof(float))]).CopyTo(samples);
        var dry = (float[])samples.Clone();
        var processedCount = _noiseDenoiser.Denoise(samples.AsSpan(), finish: true);
        var mix = _noiseBlend;
        var gain = _micSoftwareGain;
        for (var i = 0; i < processedCount; i++)
            samples[i] = Math.Clamp((dry[i] * (1f - mix) + samples[i] * mix) * gain, -1f, 1f);

        _noiseBuffer.AddSamples(MemoryMarshal.AsBytes(samples.AsSpan(0, processedCount)));
    }

    private void StopNoiseSuppression()
    {
        try { _noiseRecorder?.StopRecording(); }
        catch { }
        _noiseRecorder?.Dispose();
        _noiseRecorder = null;
        _noisePlayer?.Stop();
        _noisePlayer?.Dispose();
        _noisePlayer = null;
        _noiseBuffer = null;
        _noiseDenoiser?.Dispose();
        _noiseDenoiser = null;
        if (NoiseButton is not null)
        {
            NoiseInputCombo.IsEnabled = true;
            MicRouteDeviceCombo.IsEnabled = true;
            NoiseButton.Content = LanguageService.Translate("Gürültü azaltmayı başlat");
            NoiseButton.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#7C5CFC")!;
            NoiseHint.Text = LanguageService.Translate("Filtrelenmiş mikrofon sesi sanal kabloya gönderilir.");
        }
    }

    private void LoadOutputDevices()
    {
        try
        {
            _deviceEnumerator = new MMDeviceEnumerator();
            using var defaultDevice = _deviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia);
            var defaultId = defaultDevice.ID;
            foreach (var device in _deviceEnumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active))
                _outputDevices.Add(new AudioOutputOption(device));

            OutputDeviceCombo.SelectedItem = _outputDevices.FirstOrDefault(d => d.Device.ID == defaultId)
                ?? _outputDevices.FirstOrDefault();
        }
        catch (Exception ex)
        {
            MessageBox.Show(LanguageService.Format("Ses aygıtları yüklenemedi: {0}", ex.Message), LanguageService.Translate("Ses aygıtı hatası"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void LoadInputDevices()
    {
        if (_deviceEnumerator is null)
            return;

        try
        {
            var devices = _deviceEnumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.Active).ToList();
            string? defaultId = null;
            try
            {
                using var defaultInput = _deviceEnumerator.GetDefaultAudioEndpoint(DataFlow.Capture, Role.Communications);
                defaultId = defaultInput.ID;
            }
            catch { }

            var physicalDevices = devices.Where(d => !d.FriendlyName.Contains("CABLE Output", StringComparison.OrdinalIgnoreCase)).ToList();
            foreach (var device in physicalDevices.Count > 0 ? physicalDevices : devices)
                _inputDevices.Add(new AudioInputOption(device));

            NoiseInputCombo.ItemsSource = _inputDevices;
            NoiseInputCombo.SelectedItem = _inputDevices.FirstOrDefault(d => d.Device.ID == defaultId)
                ?? _inputDevices.FirstOrDefault();
        }
        catch (Exception ex)
        {
            NoiseHint.Text = LanguageService.Format("Mikrofon aygıtları okunamadı: {0}", ex.Message);
        }
    }

    private void OutputDeviceCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (SelectedOutput is not { } output || MasterVolumeSlider is null)
            return;

        try
        {
            _updatingAudioControls = true;
            var endpoint = output.Device.AudioEndpointVolume;
            MasterVolumeSlider.Value = endpoint.MasterVolumeLevelScalar * 100.0;
            LeftVolumeSlider.Value = endpoint.Channels.Count > 0 ? endpoint.Channels[0].VolumeLevelScalar * 100.0 : 100;
            RightVolumeSlider.Value = endpoint.Channels.Count > 1 ? endpoint.Channels[1].VolumeLevelScalar * 100.0 : 100;
        }
        catch (Exception ex)
        {
            MessageBox.Show(LanguageService.Format("Bu ses aygıtı açılamadı: {0}", ex.Message), LanguageService.Translate("Ses aygıtı hatası"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _updatingAudioControls = false;
        }
    }

    private void AddSound_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = LanguageService.Translate("Ses panosuna ses ekle"),
            Filter = $"{LanguageService.Translate("Ses dosyaları")}|*.wav;*.mp3;*.m4a;*.aac;*.wma;*.aiff;*.aif|{LanguageService.Translate("Tüm dosyalar")}|*.*",
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
            return;

        var suggestedName = System.IO.Path.GetFileNameWithoutExtension(dialog.FileName);
        var nameDialog = new SoundNameWindow(suggestedName) { Owner = this };
        if (nameDialog.ShowDialog() != true || string.IsNullOrWhiteSpace(nameDialog.SoundName))
            return;

        _soundboardClips.Add(new AudioClip(dialog.FileName, nameDialog.SoundName.Trim()));
        SaveSettings();
        SoundboardHint.Text = LanguageService.Format("{0} ses hazır. Bir kutucuğa tıklayınca sanal mikrofona gider.", _soundboardClips.Count);
    }

    private void SoundTile_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.Button { Tag: AudioClip clip })
        {
            return;
        }
        PlaySound(clip);
    }

    private void PlaySound(AudioClip clip)
    {
        if (MicRouteDeviceCombo.SelectedItem is not AudioOutputOption virtualMic)
        {
            MessageBox.Show(LanguageService.Translate("Ses panosunu mikrofona göndermek için VB-CABLE giriş aygıtı seçili olmalı."), LanguageService.Translate("Ses panosu"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            StopSoundPlayback();
            _soundboardReader = new AudioFileReader(clip.Path);
            _soundboardPlayer = new WasapiPlayerBuilder()
                .WithDevice(virtualMic.Device)
                .WithSharedMode()
                .WithLatency(100)
                .Build();
            _soundboardPlayer.Init(_soundboardReader);
            _soundboardPlayer.Play();
            _currentlyPlayingClipPath = clip.Path;
            SoundboardHint.Text = LanguageService.Format("Mikrofona gönderiliyor: {0}", clip.Name);
        }
        catch (Exception ex)
        {
            StopSoundPlayback();
            MessageBox.Show(LanguageService.Format("Ses dosyası çalınamadı: {0}", ex.Message), LanguageService.Translate("Ses panosu hatası"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void StopSound_Click(object sender, RoutedEventArgs e)
    {
        StopSoundPlayback();
        SoundboardHint.Text = LanguageService.Translate("Çalma durduruldu.");
    }

    private void StopSoundPlayback()
    {
        _soundboardPlayer?.Stop();
        _soundboardPlayer?.Dispose();
        _soundboardPlayer = null;
        _soundboardReader?.Dispose();
        _soundboardReader = null;
        _currentlyPlayingClipPath = null;
    }

    private void DeleteSound_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not System.Windows.Controls.Button { Tag: AudioClip clip })
            return;

        if (string.Equals(_currentlyPlayingClipPath, clip.Path, StringComparison.OrdinalIgnoreCase))
            StopSoundPlayback();

        _soundboardClips.Remove(clip);
        SaveSettings();
        SoundboardHint.Text = _soundboardClips.Count == 0
            ? LanguageService.Translate("Ses dosyası ekleyerek başla.")
            : LanguageService.Format("{0} kayıtlı ses hazır.", _soundboardClips.Count);
    }

    private void MicRouteDeviceCombo_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (MicRouteDeviceCombo.SelectedItem is AudioOutputOption target && _micRouteRecorder is null)
            MicRouteHint.Text = LanguageService.Format("Yönlendirme hedefi: {0}", target.FriendlyName);
    }

    private void MicRouteButton_Click(object sender, RoutedEventArgs e)
    {
        if (_micRouteRecorder is not null)
        {
            StopMicRouting();
            return;
        }

        if (SelectedOutput is not { } source)
        {
            MessageBox.Show(LanguageService.Translate("Kulaklığını Çıkış Aygıtı listesinden seç."), LanguageService.Translate("Mikrofon yönlendirmesi"), MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        if (MicRouteDeviceCombo.SelectedItem is not AudioOutputOption target)
        {
            MessageBox.Show(LanguageService.Translate("VB-CABLE sanal aygıtı bulunamadı. VB-CABLE sürücüsünün kurulu ve etkin olduğunu kontrol et."), LanguageService.Translate("Mikrofon yönlendirmesi"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        if (source.Device.ID == target.Device.ID)
        {
            MessageBox.Show(LanguageService.Translate("Kulaklık çıkışını kaynak olarak seç; sanal kablo hedefi ayrı olmalı."), LanguageService.Translate("Mikrofon yönlendirmesi"), MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            _micRouteRecorder = new WasapiRecorderBuilder()
                .WithDevice(source.Device)
                .WithLoopbackCapture()
                .Build();
            _micRouteBuffer = new BufferedWaveProvider(_micRouteRecorder.WaveFormat, TimeSpan.FromSeconds(2))
            {
                ReadFully = true,
                DiscardOnBufferOverflow = true
            };
            _micRoutePlayer = new WasapiPlayerBuilder()
                .WithDevice(target.Device)
                .WithSharedMode()
                .WithLatency(100)
                .Build();
            _micRoutePlayer.Init(_micRouteBuffer);
            _micRouteRecorder.DataAvailable += (buffer, _, _, _) => _micRouteBuffer?.AddSamples(buffer);
            _micRoutePlayer.Play();
            _micRouteRecorder.StartRecording();
            MicRouteButton.Content = LanguageService.Translate("Yönlendirmeyi durdur");
            MicRouteButton.Background = System.Windows.Media.Brushes.DarkRed;
            MicRouteHint.Text = LanguageService.Format("Aktif: {0} · {1}", source.FriendlyName, LanguageService.Translate("sanal mikrofon"));
        }
        catch (Exception ex)
        {
            StopMicRouting();
            MessageBox.Show(LanguageService.Format("Ses yönlendirmesi başlatılamadı: {0}", ex.Message), LanguageService.Translate("Mikrofon yönlendirmesi"), MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void StopMicRouting()
    {
        try { _micRouteRecorder?.StopRecording(); }
        catch { }
        _micRouteRecorder?.Dispose();
        _micRouteRecorder = null;
        _micRoutePlayer?.Stop();
        _micRoutePlayer?.Dispose();
        _micRoutePlayer = null;
        _micRouteBuffer = null;
        if (MicRouteButton is not null)
        {
            MicRouteButton.Content = LanguageService.Translate("Kulaklık sesini mikrofona ver");
            MicRouteButton.Background = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#7C5CFC")!;
            MicRouteHint.Text = LanguageService.Translate("Tek tuşla aç / kapat");
        }
    }

    private bool LoadDontShowAgain()
    {
        try
        {
            if (File.Exists(_settingsPath))
                return JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(_settingsPath))?.DontShowVolumeWarning ?? false;
        }
        catch (IOException) { }
        catch (JsonException) { }

        return false;
    }

    private string LoadLanguage()
    {
        try
        {
            if (File.Exists(_settingsPath))
            {
                var language = JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(_settingsPath))?.Language;
                if (language is "en" or "ru" or "zh") return language;
            }
        }
        catch (IOException) { }
        catch (JsonException) { }
        return "tr";
    }

    private void SaveDontShowAgain()
    {
        try
        {
            SaveSettings();
        }
        catch (IOException) { }
    }

    private void LoadSoundboardClips()
    {
        try
        {
            if (!File.Exists(_settingsPath))
                return;

            var settings = JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(_settingsPath));
            if (settings?.SoundboardClips is null)
                return;

            foreach (var clip in settings.SoundboardClips)
            {
                if (!string.IsNullOrWhiteSpace(clip.Path) && File.Exists(clip.Path) && !string.IsNullOrWhiteSpace(clip.Name))
                    _soundboardClips.Add(new AudioClip(clip.Path, clip.Name));
            }
            if (_soundboardClips.Count > 0)
                SoundboardHint.Text = LanguageService.Format("{0} kayıtlı ses hazır. Bir kutucuğa tıklayarak mikrofona gönder.", _soundboardClips.Count);
        }
        catch (IOException) { }
        catch (JsonException) { }
    }

    private void LoadShortcuts()
    {
        try
        {
            if (!File.Exists(_settingsPath))
                return;

            var settings = JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(_settingsPath));
            if (settings?.Hotkeys is null)
                return;

            foreach (var saved in settings.Hotkeys)
            {
                var binding = _shortcutBindings.FirstOrDefault(item => item.ActionId == saved.ActionId);
                var hasModifier = (saved.Modifiers & (ModAlt | ModControl | 0x0004 | 0x0008)) != 0;
                if (binding is null || saved.VirtualKey <= 0 || !hasModifier || string.IsNullOrWhiteSpace(saved.KeyName))
                    continue;

                binding.VirtualKey = saved.VirtualKey;
                binding.KeyName = saved.KeyName;
                binding.Modifiers = saved.Modifiers;
            }
        }
        catch (IOException) { }
        catch (JsonException) { }
    }

    private void SaveSettings()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_settingsPath)!);
            var settings = new UserSettings
            {
                Language = LanguageService.Language,
                DontShowVolumeWarning = _dontShowVolumeWarning,
                SoundboardClips = _soundboardClips.Select(clip => new SavedAudioClip { Name = clip.Name, Path = clip.Path }).ToList(),
                Hotkeys = _shortcutBindings.Select(binding => new SavedHotkey
                {
                    ActionId = binding.ActionId,
                    VirtualKey = binding.VirtualKey,
                    KeyName = binding.KeyName,
                    Modifiers = binding.Modifiers
                }).ToList()
            };
            File.WriteAllText(_settingsPath, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (IOException) { }
    }

    private sealed class UserSettings
    {
        public string Language { get; set; } = "tr";
        public bool DontShowVolumeWarning { get; set; }
        public List<SavedAudioClip> SoundboardClips { get; set; } = new();
        public List<SavedHotkey> Hotkeys { get; set; } = new();
    }

    private sealed class SavedAudioClip
    {
        public string Name { get; set; } = string.Empty;
        public string Path { get; set; } = string.Empty;
    }

    private sealed class SavedHotkey
    {
        public string ActionId { get; set; } = string.Empty;
        public int VirtualKey { get; set; }
        public string KeyName { get; set; } = string.Empty;
        public uint Modifiers { get; set; }
    }

    private sealed class AudioOutputOption(MMDevice device)
    {
        public MMDevice Device { get; } = device;
        public string FriendlyName => Device.FriendlyName;
    }

    private sealed class AudioInputOption(MMDevice device)
    {
        public MMDevice Device { get; } = device;
        public string FriendlyName => Device.FriendlyName;
    }

    private sealed class AudioClip(string path, string name)
    {
        public string Path { get; } = path;
        public string Name { get; } = name;
    }
}
