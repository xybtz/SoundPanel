using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Runtime.CompilerServices;

namespace SoundPanelUltra;

internal static class LanguageService
{
    private static readonly ConditionalWeakTable<DependencyObject, TextSources> OriginalTexts = new();
    public static IReadOnlyList<LanguageOption> Options { get; } = new[]
    {
        new LanguageOption("tr", "Türkçe"),
        new LanguageOption("en", "English"),
        new LanguageOption("ru", "Русский"),
        new LanguageOption("zh", "中文")
    };

    private static readonly Dictionary<string, Dictionary<string, string>> Translations = new()
    {
        ["en"] = new(StringComparer.Ordinal)
        {
            ["SOUNDPANEL"] = "SOUNDPANEL", ["AUDIO CONTROL"] = "AUDIO CONTROL",
            ["SES PANOSU"] = "SOUND BOARD", ["Hızlı sesler"] = "Quick sounds", ["Ses ekle"] = "Add sound",
            ["＋ ile ses ekle. Kutucuğa tıklayınca ses sanal mikrofona gider."] = "Add a sound with ＋. Click a tile to send it to the virtual microphone.",
            ["Çal"] = "Play", ["Sesi kaldır"] = "Remove sound", ["■  Çalmayı durdur"] = "■  Stop playback",
            ["KISAYOLLAR"] = "SHORTCUTS", ["Ses çal"] = "Play sound", ["Durdur"] = "Stop", ["Yönlendir"] = "Route", ["Gürültü filtresi"] = "Noise filter", ["Kısayolları düzenle"] = "Edit shortcuts",
            ["Ses kontrolü"] = "Audio control", ["Sesini tek bir yerden yönet."] = "Manage your sound from one place.",
            ["ÇIKIŞ SESİ"] = "OUTPUT VOLUME", ["Kulaklık seviyesi"] = "Headphone level", ["ÇIKIŞ AYGITI"] = "OUTPUT DEVICE",
            ["SOL KANAL"] = "LEFT CHANNEL", ["SAĞ KANAL"] = "RIGHT CHANNEL", ["%100 üzeri yükseltme ses bozulmasına yol açabilir."] = "Boosting above 100% may distort audio.",
            ["MİKROFON"] = "MICROPHONE", ["Canlı yönlendirme"] = "Live routing", ["FİZİKSEL MİKROFON SEVİYESİ"] = "PHYSICAL MIC LEVEL",
            ["%100 üzeri yazılımsal yükseltmedir; filtre açık olmalıdır."] = "Above 100% uses software gain; noise filtering must be on.",
            ["SESİN GİDECEĞİ SANAL KABLO"] = "VIRTUAL CABLE OUTPUT", ["Kulaklık sesini mikrofona ver"] = "Send headphone audio to mic",
            ["Hedef aygıtı seç, sonra yönlendirmeyi başlat."] = "Select a target device, then start routing.", ["GÜRÜLTÜ AZALTMA"] = "NOISE REDUCTION",
            ["Yapay zekâ mikrofon filtresi"] = "AI microphone filter", ["MİKROFON GİRİŞİ"] = "MICROPHONE INPUT",
            ["Hafif"] = "Light", ["Orta"] = "Medium", ["Ultra"] = "Ultra", ["Hafif filtreleme · daha doğal ses"] = "Light filtering · more natural sound",
            ["Orta filtreleme · dengeli ses"] = "Medium filtering · balanced sound", ["Ultra filtreleme · en güçlü temizleme"] = "Ultra filtering · strongest cleanup",
            ["Gürültü azaltmayı başlat"] = "Start noise reduction", ["Gürültü azaltmayı durdur"] = "Stop noise reduction",
            ["Filtrelenmiş mikrofon sesi sanal kabloya gönderilir."] = "Filtered microphone audio is sent to the virtual cable.", ["SoundPanel"] = "SoundPanel",
            ["Yüksek ses uyarısı"] = "High volume warning", ["Fazla ses kulaklarınıza zarar verebilir. Ses seviyesini dikkatli kullanın."] = "Loud audio can damage your hearing. Use volume carefully.", ["Bir daha gösterme"] = "Do not show again", ["Anladım"] = "Got it",
            ["Sese ad ver"] = "Name this sound", ["Ses kutucuğuna ad ver"] = "Name this sound tile", ["Vazgeç"] = "Cancel", ["Ekle"] = "Add",
            ["Kısayol ayarları"] = "Shortcut settings", ["Kısayollar"] = "Shortcuts", ["Bir satırın düğmesine basıp yeni tuş kombinasyonunu gir."] = "Click a row's button and press the new key combination.",
            ["Ctrl, Alt veya Shift içeren bir kombinasyon kullan."] = "Use a combination that includes Ctrl, Alt, or Shift.", ["Kaydet"] = "Save"
        },
        ["ru"] = new(StringComparer.Ordinal)
        {
            ["SOUNDPANEL"] = "SOUNDPANEL", ["AUDIO CONTROL"] = "УПРАВЛЕНИЕ ЗВУКОМ", ["SES PANOSU"] = "ЗВУКОВАЯ ПАНЕЛЬ", ["Hızlı sesler"] = "Быстрые звуки", ["Ses ekle"] = "Добавить звук",
            ["＋ ile ses ekle. Kutucuğa tıklayınca ses sanal mikrofona gider."] = "Добавьте звук кнопкой ＋. Нажмите плитку, чтобы отправить звук в виртуальный микрофон.", ["Çal"] = "Воспроизвести", ["Sesi kaldır"] = "Удалить звук", ["■  Çalmayı durdur"] = "■  Остановить воспроизведение",
            ["KISAYOLLAR"] = "СОЧЕТАНИЯ КЛАВИШ", ["Ses çal"] = "Воспроизвести", ["Durdur"] = "Стоп", ["Yönlendir"] = "Направить", ["Gürültü filtresi"] = "Шумоподавление", ["Kısayolları düzenle"] = "Настроить сочетания",
            ["Ses kontrolü"] = "Управление звуком", ["Sesini tek bir yerden yönet."] = "Управляйте звуком в одном месте.", ["ÇIKIŞ SESİ"] = "ГРОМКОСТЬ ВЫХОДА", ["Kulaklık seviyesi"] = "Уровень наушников", ["ÇIKIŞ AYGITI"] = "УСТРОЙСТВО ВЫВОДА",
            ["SOL KANAL"] = "ЛЕВЫЙ КАНАЛ", ["SAĞ KANAL"] = "ПРАВЫЙ КАНАЛ", ["%100 üzeri yükseltme ses bozulmasına yol açabilir."] = "Усиление выше 100% может исказить звук.", ["MİKROFON"] = "МИКРОФОН", ["Canlı yönlendirme"] = "Передача в реальном времени", ["FİZİKSEL MİKROFON SEVİYESİ"] = "УРОВЕНЬ ФИЗИЧЕСКОГО МИКРОФОНА",
            ["%100 üzeri yazılımsal yükseltmedir; filtre açık olmalıdır."] = "Выше 100% используется программное усиление; фильтр должен быть включён.", ["SESİN GİDECEĞİ SANAL KABLO"] = "ВЫХОД В ВИРТУАЛЬНЫЙ КАБЕЛЬ", ["Kulaklık sesini mikrofona ver"] = "Передать звук наушников в микрофон", ["Hedef aygıtı seç, sonra yönlendirmeyi başlat."] = "Выберите устройство, затем запустите передачу.",
            ["GÜRÜLTÜ AZALTMA"] = "ШУМОПОДАВЛЕНИЕ", ["Yapay zekâ mikrofon filtresi"] = "Фильтр микрофона на основе ИИ", ["MİKROFON GİRİŞİ"] = "ВХОД МИКРОФОНА", ["Hafif"] = "Лёгкий", ["Orta"] = "Средний", ["Ultra"] = "Ультра", ["Hafif filtreleme · daha doğal ses"] = "Лёгкая фильтрация · естественный звук", ["Orta filtreleme · dengeli ses"] = "Средняя фильтрация · сбалансированный звук", ["Ultra filtreleme · en güçlü temizleme"] = "Ультра · максимальное шумоподавление",
            ["Gürültü azaltmayı başlat"] = "Включить шумоподавление", ["Gürültü azaltmayı durdur"] = "Отключить шумоподавление", ["Filtrelenmiş mikrofon sesi sanal kabloya gönderilir."] = "Обработанный звук микрофона передаётся в виртуальный кабель.", ["SoundPanel"] = "SoundPanel", ["Yüksek ses uyarısı"] = "Предупреждение о громкости", ["Fazla ses kulaklarınıza zarar verebilir. Ses seviyesini dikkatli kullanın."] = "Громкий звук может повредить слух. Будьте осторожны с уровнем громкости.", ["Bir daha gösterme"] = "Больше не показывать", ["Anladım"] = "Понятно",
            ["Sese ad ver"] = "Название звука", ["Ses kutucuğuna ad ver"] = "Назовите звуковую плитку", ["Vazgeç"] = "Отмена", ["Ekle"] = "Добавить", ["Kısayol ayarları"] = "Настройки сочетаний", ["Kısayollar"] = "Сочетания клавиш", ["Bir satırın düğmesine basıp yeni tuş kombinasyonunu gir."] = "Нажмите кнопку в строке и введите новое сочетание клавиш.", ["Ctrl, Alt veya Shift içeren bir kombinasyon kullan."] = "Используйте сочетание с Ctrl, Alt или Shift.", ["Kaydet"] = "Сохранить"
        },
        ["zh"] = new(StringComparer.Ordinal)
        {
            ["SOUNDPANEL"] = "SOUNDPANEL", ["AUDIO CONTROL"] = "音频控制", ["SES PANOSU"] = "音效面板", ["Hızlı sesler"] = "快捷音效", ["Ses ekle"] = "添加音效",
            ["＋ ile ses ekle. Kutucuğa tıklayınca ses sanal mikrofona gider."] = "点击 ＋ 添加音效。点击音效块即可发送到虚拟麦克风。", ["Çal"] = "播放", ["Sesi kaldır"] = "删除音效", ["■  Çalmayı durdur"] = "■  停止播放", ["KISAYOLLAR"] = "快捷键", ["Ses çal"] = "播放音效", ["Durdur"] = "停止", ["Yönlendir"] = "转发", ["Gürültü filtresi"] = "降噪", ["Kısayolları düzenle"] = "编辑快捷键",
            ["Ses kontrolü"] = "音频控制", ["Sesini tek bir yerden yönet."] = "在一个地方管理声音。", ["ÇIKIŞ SESİ"] = "输出音量", ["Kulaklık seviyesi"] = "耳机音量", ["ÇIKIŞ AYGITI"] = "输出设备", ["SOL KANAL"] = "左声道", ["SAĞ KANAL"] = "右声道", ["%100 üzeri yükseltme ses bozulmasına yol açabilir."] = "超过 100% 的增强可能导致声音失真。", ["MİKROFON"] = "麦克风", ["Canlı yönlendirme"] = "实时转发", ["FİZİKSEL MİKROFON SEVİYESİ"] = "实体麦克风音量", ["%100 üzeri yazılımsal yükseltmedir; filtre açık olmalıdır."] = "超过 100% 为软件增益；请保持降噪开启。", ["SESİN GİDECEĞİ SANAL KABLO"] = "虚拟音频线输出", ["Kulaklık sesini mikrofona ver"] = "将耳机声音发送到麦克风", ["Hedef aygıtı seç, sonra yönlendirmeyi başlat."] = "选择目标设备，然后开始转发。",
            ["GÜRÜLTÜ AZALTMA"] = "降噪", ["Yapay zekâ mikrofon filtresi"] = "AI 麦克风滤波器", ["MİKROFON GİRİŞİ"] = "麦克风输入", ["Hafif"] = "轻度", ["Orta"] = "中度", ["Ultra"] = "强力", ["Hafif filtreleme · daha doğal ses"] = "轻度过滤 · 声音更自然", ["Orta filtreleme · dengeli ses"] = "中度过滤 · 效果均衡", ["Ultra filtreleme · en güçlü temizleme"] = "强力过滤 · 最大程度降噪", ["Gürültü azaltmayı başlat"] = "开始降噪", ["Gürültü azaltmayı durdur"] = "停止降噪", ["Filtrelenmiş mikrofon sesi sanal kabloya gönderilir."] = "处理后的麦克风声音将发送到虚拟音频线。", ["SoundPanel"] = "SoundPanel",
            ["Yüksek ses uyarısı"] = "高音量警告", ["Fazla ses kulaklarınıza zarar verebilir. Ses seviyesini dikkatli kullanın."] = "音量过大可能损害听力。请谨慎调节音量。", ["Bir daha gösterme"] = "不再显示", ["Anladım"] = "知道了", ["Sese ad ver"] = "为音效命名", ["Ses kutucuğuna ad ver"] = "为音效块命名", ["Vazgeç"] = "取消", ["Ekle"] = "添加", ["Kısayol ayarları"] = "快捷键设置", ["Kısayollar"] = "快捷键", ["Bir satırın düğmesine basıp yeni tuş kombinasyonunu gir."] = "点击一行的按钮，然后按下新的快捷键组合。", ["Ctrl, Alt veya Shift içeren bir kombinasyon kullan."] = "组合键必须包含 Ctrl、Alt 或 Shift。", ["Kaydet"] = "保存"
        }
    };

    static LanguageService()
    {
        Add("Kulaklık sesini mikrofona yönlendir", "Route headphone audio to mic", "Передавать звук наушников в микрофон", "将耳机声音转发到麦克风");
        Add("Gürültü filtresini aç/kapat", "Toggle noise filter", "Включить или выключить шумовой фильтр", "切换降噪滤波器");
        Add("Ses panosunu durdur", "Stop sound board", "Остановить звуковую панель", "停止音效面板");
        Add("Kulaklık sesini mikrofona ver", "Send headphone audio to mic", "Передать звук наушников в микрофон", "将耳机声音发送到麦克风");
        Add("Tek tuşla aç / kapat", "Toggle with one key", "Включение и выключение одной клавишей", "按一次快捷键即可切换");
        Add("Hafif filtreleme · daha doğal ses", "Light filtering · more natural sound", "Лёгкая фильтрация · естественный звук", "轻度过滤 · 声音更自然");
        Add("Orta filtreleme · dengeli ses", "Medium filtering · balanced sound", "Средняя фильтрация · сбалансированный звук", "中度过滤 · 效果均衡");
        Add("Ultra filtreleme · en güçlü temizleme", "Ultra filtering · strongest cleanup", "Ультра · максимальное шумоподавление", "强力过滤 · 最大程度降噪");
        Add("Filtrelenmiş mikrofon sesi sanal kabloya gönderilir.", "Filtered microphone audio is sent to the virtual cable.", "Обработанный звук микрофона передаётся в виртуальный кабель.", "处理后的麦克风声音将发送到虚拟音频线。");
        Add("Filtre başlatılamadı.", "Could not start the filter.", "Не удалось запустить фильтр.", "无法启动滤波器。");
        Add("Ses panosunu mikrofona göndermek için VB-CABLE giriş aygıtı seçili olmalı.", "Select a VB-CABLE input device to send the sound board to the microphone.", "Чтобы отправить звук на микрофон, выберите вход VB-CABLE.", "要将音效发送到麦克风，请选择 VB-CABLE 输入设备。");
        Add("Ses dosyası ekleyerek başla.", "Add a sound file to get started.", "Для начала добавьте звуковой файл.", "添加音频文件以开始使用。");
        Add("Çalma durduruldu.", "Playback stopped.", "Воспроизведение остановлено.", "播放已停止。");
        Add("Önce kullanacağın fiziksel mikrofonu seç.", "Select the physical microphone you want to use first.", "Сначала выберите физический микрофон.", "请先选择要使用的实体麦克风。");
        Add("VB-CABLE giriş aygıtı bulunamadı. Çıkış hedefini seç veya VB-CABLE kurulumunu kontrol et.", "VB-CABLE input device not found. Select an output target or check the VB-CABLE installation.", "Вход VB-CABLE не найден. Выберите выход или проверьте установку VB-CABLE.", "未找到 VB-CABLE 输入设备。请选择输出目标或检查 VB-CABLE 安装。");
        Add("Filtrelenmiş mikrofon sesi sanal kabloya gönderilir.", "Filtered microphone audio is sent to the virtual cable.", "Обработанный звук микрофона передаётся в виртуальный кабель.", "处理后的麦克风声音将发送到虚拟音频线。");
        Add("Kulaklığını Çıkış Aygıtı listesinden seç.", "Select your headphones from the Output Device list.", "Выберите наушники в списке устройств вывода.", "请在输出设备列表中选择耳机。");
        Add("VB-CABLE sanal aygıtı bulunamadı. VB-CABLE sürücüsünün kurulu ve etkin olduğunu kontrol et.", "VB-CABLE virtual device not found. Check that its driver is installed and enabled.", "Виртуальное устройство VB-CABLE не найдено. Проверьте установку и включение драйвера.", "未找到 VB-CABLE 虚拟设备。请检查驱动程序是否已安装并启用。");
        Add("Kulaklık çıkışını kaynak olarak seç; sanal kablo hedefi ayrı olmalı.", "Select your headphone output as the source; the virtual cable must be a separate target.", "Выберите выход наушников как источник; виртуальный кабель должен быть отдельной целью.", "请选择耳机输出作为来源；虚拟音频线应单独作为目标。");
        Add("Ses dosyaları", "Audio files", "Аудиофайлы", "音频文件");
        Add("Tüm dosyalar", "All files", "Все файлы", "所有文件");
        Add("Ses panosuna ses ekle", "Add sound to sound board", "Добавить звук на панель", "向音效面板添加音效");
        Add("Yüksek ses uyarısı", "High volume warning", "Предупреждение о громкости", "高音量警告");
        Add("Ses aygıtı hatası", "Audio device error", "Ошибка аудиоустройства", "音频设备错误");
        Add("Gürültü azaltma", "Noise reduction", "Шумоподавление", "降噪");
        Add("Ses panosu", "Sound board", "Звуковая панель", "音效面板");
        Add("Atama iptal edildi.", "Assignment cancelled.", "Назначение отменено.", "已取消分配。");
        Add("Kombinasyonda Ctrl, Alt veya Shift de olmalı.", "The combination must include Ctrl, Alt, or Shift.", "Сочетание должно включать Ctrl, Alt или Shift.", "快捷键组合必须包含 Ctrl、Alt 或 Shift。");
        Add("Bu tuş atanamıyor. Başka bir tuş dene.", "This key cannot be assigned. Try another key.", "Эту клавишу нельзя назначить. Попробуйте другую.", "无法分配此按键。请尝试其他按键。");
        Add("{0}: tuş kombinasyonuna bas… (iptal için Esc)", "{0}: press a key combination… (Esc to cancel)", "{0}: нажмите сочетание клавиш… (Esc — отмена)", "{0}：按下快捷键组合…（按 Esc 取消）");
        Add("{0} birden fazla işleme atanmış. Her işleme farklı bir kombinasyon ver.", "{0} is assigned to multiple actions. Assign a different combination to each action.", "{0} назначено нескольким действиям. Назначьте каждому действию своё сочетание.", "{0} 已分配给多个操作。请为每个操作设置不同的组合键。");
        Add("Kısayolları kaydet", "Save shortcuts", "Сохранить сочетания", "保存快捷键");
        Add("Ses panosu hatası", "Sound board error", "Ошибка звуковой панели", "音效面板错误");
        Add("Mikrofon yönlendirmesi", "Microphone routing", "Передача микрофона", "麦克风转发");
        Add("Ses yönlendirmesi başlatılamadı", "Could not start audio routing", "Не удалось запустить передачу звука", "无法启动音频转发");
        Add("Ses dosyası çalınamadı", "Could not play audio file", "Не удалось воспроизвести аудиофайл", "无法播放音频文件");
        Add("Ses aygıtları yüklenemedi", "Could not load audio devices", "Не удалось загрузить аудиоустройства", "无法加载音频设备");
        Add("Mikrofon aygıtları okunamadı", "Could not read microphone devices", "Не удалось прочитать устройства микрофона", "无法读取麦克风设备");
        Add("Mikrofon seviyesi ayarlanamadı", "Could not set microphone level", "Не удалось настроить уровень микрофона", "无法设置麦克风音量");
        Add("Mikrofon seviyesi okunamadı", "Could not read microphone level", "Не удалось прочитать уровень микрофона", "无法读取麦克风音量");
        Add("Ses dosyası ekleyerek başla.", "Add a sound file to get started.", "Для начала добавьте звуковой файл.", "添加音频文件以开始使用。");
        Add("Ses çal", "Play sound", "Воспроизвести", "播放音效");
        Add("Durdur", "Stop", "Стоп", "停止");
        Add("Yönlendir", "Route", "Направить", "转发");
        Add("Gürültü filtresi", "Noise filter", "Шумовой фильтр", "降噪滤波器");
        Add("Mikrofon seviyesi okunamadı: {0}", "Could not read microphone level: {0}", "Не удалось прочитать уровень микрофона: {0}", "无法读取麦克风音量：{0}");
        Add("Etkin: {0} · mikrofon kazancı {1}%.", "Active: {0} · microphone gain {1}%.", "Активно: {0} · усиление микрофона {1}%.", "已启用：{0} · 麦克风增益 {1}%。");
        Add("Mikrofon seviyesi ayarlanamadı: {0}", "Could not set microphone level: {0}", "Не удалось настроить уровень микрофона: {0}", "无法设置麦克风音量：{0}");
        Add("Etkin: {0} → {1}. Uygulamada mikrofon olarak CABLE Output seç.", "Active: {0} → {1}. Select CABLE Output as the microphone in your app.", "Активно: {0} → {1}. Выберите CABLE Output как микрофон в приложении.", "已启用：{0} → {1}。请在应用中选择 CABLE Output 作为麦克风。");
        Add("RNNoise filtresi başlatılamadı: {0}", "Could not start the RNNoise filter: {0}", "Не удалось запустить фильтр RNNoise: {0}", "无法启动 RNNoise 滤波器：{0}");
        Add("Ses aygıtları yüklenemedi: {0}", "Could not load audio devices: {0}", "Не удалось загрузить аудиоустройства: {0}", "无法加载音频设备：{0}");
        Add("Mikrofon aygıtları okunamadı: {0}", "Could not read microphone devices: {0}", "Не удалось прочитать устройства микрофона: {0}", "无法读取麦克风设备：{0}");
        Add("Bu ses aygıtı açılamadı: {0}", "Could not open this audio device: {0}", "Не удалось открыть это аудиоустройство: {0}", "无法打开此音频设备：{0}");
        Add("Ses dosyası çalınamadı: {0}", "Could not play audio file: {0}", "Не удалось воспроизвести аудиофайл: {0}", "无法播放音频文件：{0}");
        Add("Ses yönlendirmesi başlatılamadı: {0}", "Could not start audio routing: {0}", "Не удалось запустить передачу звука: {0}", "无法启动音频转发：{0}");
        Add("Mikrofona gönderiliyor: {0}", "Sending to microphone: {0}", "Передаётся в микрофон: {0}", "正在发送到麦克风：{0}");
        Add("Yönlendirme hedefi: {0}", "Routing target: {0}", "Цель передачи: {0}", "转发目标：{0}");
        Add("Yönlendirme etkin.", "Routing is active.", "Передача активна.", "转发已启用。");
        Add("Aktif: {0} · {1}", "Active: {0} · {1}", "Активно: {0} · {1}", "已启用：{0} · {1}");
        Add("{0} ses hazır. Bir kutucuğa tıklayınca sanal mikrofona gider.", "{0} sounds ready. Click a tile to send it to the virtual microphone.", "Готово звуков: {0}. Нажмите плитку, чтобы отправить звук в виртуальный микрофон.", "已就绪 {0} 个音效。点击音效块发送到虚拟麦克风。");
        Add("{0} kayıtlı ses hazır.", "{0} saved sounds ready.", "Сохранено звуков: {0}.", "已保存 {0} 个音效。");
        Add("{0} kayıtlı ses hazır. Bir kutucuğa tıklayarak mikrofona gönder.", "{0} saved sounds ready. Click a tile to send it to the microphone.", "Сохранено звуков: {0}. Нажмите плитку, чтобы отправить звук в микрофон.", "已保存 {0} 个音效。点击音效块发送到麦克风。");
        Add("Kullanımda", "In use", "Используются", "正在使用");
        Add("%100 üzeri güçlendirmeyi kullanmak için gürültü azaltmayı başlat. Ses CABLE Output'a gönderilir.", "Start noise reduction to use gain above 100%. Audio is sent to CABLE Output.", "Чтобы усиление было выше 100%, включите шумоподавление. Звук отправляется в CABLE Output.", "如需使用超过 100% 的增益，请开启降噪。声音将发送到 CABLE Output。");
        Add("Önce kullanacağın fiziksel mikrofonu seç.", "Select the physical microphone you want to use first.", "Сначала выберите физический микрофон.", "请先选择要使用的实体麦克风。");
        Add("VB-CABLE giriş aygıtı bulunamadı. Çıkış hedefini seç veya VB-CABLE kurulumunu kontrol et.", "VB-CABLE input device not found. Select an output target or check the VB-CABLE installation.", "Вход VB-CABLE не найден. Выберите выход или проверьте установку VB-CABLE.", "未找到 VB-CABLE 输入设备。请选择输出目标或检查 VB-CABLE 安装。");
        Add("Ses panosunu mikrofona göndermek için VB-CABLE giriş aygıtı seçili olmalı.", "Select a VB-CABLE input device to send the sound board to the microphone.", "Чтобы отправить звук на микрофон, выберите вход VB-CABLE.", "要将音效发送到麦克风，请选择 VB-CABLE 输入设备。");
        Add("Kulaklığını Çıkış Aygıtı listesinden seç.", "Select your headphones from the Output Device list.", "Выберите наушники в списке устройств вывода.", "请在输出设备列表中选择耳机。");
        Add("VB-CABLE sanal aygıtı bulunamadı. VB-CABLE sürücüsünün kurulu ve etkin olduğunu kontrol et.", "VB-CABLE virtual device not found. Check that its driver is installed and enabled.", "Виртуальное устройство VB-CABLE не найдено. Проверьте установку и включение драйвера.", "未找到 VB-CABLE 虚拟设备。请检查驱动程序是否已安装并启用。");
        Add("Kulaklık çıkışını kaynak olarak seç; sanal kablo hedefi ayrı olmalı.", "Select your headphone output as the source; the virtual cable must be a separate target.", "Выберите выход наушников как источник; виртуальный кабель должен быть отдельной целью.", "请选择耳机输出作为来源；虚拟音频线应单独作为目标。");
        Add("Yönlendirmeyi durdur", "Stop routing", "Остановить передачу", "停止转发");
        Add("sanal mikrofon", "virtual microphone", "виртуальный микрофон", "虚拟麦克风");
        Add("Ses aygıtı hatası", "Audio device error", "Ошибка аудиоустройства", "音频设备错误");
        Add("Ses panosu hatası", "Sound board error", "Ошибка звуковой панели", "音效面板错误");
        Add("Mikrofon yönlendirmesi", "Microphone routing", "Передача микрофона", "麦克风转发");
        Add("Gürültü azaltma", "Noise reduction", "Шумоподавление", "降噪");
        Add("Ses panosu", "Sound board", "Звуковая панель", "音效面板");
    }

    private static void Add(string source, string english, string russian, string chinese)
    {
        Translations["en"][source] = english;
        Translations["ru"][source] = russian;
        Translations["zh"][source] = chinese;
    }

    public static string Language { get; set; } = "tr";

    public static string Translate(string source)
    {
        foreach (var table in Translations.Values)
        {
            var original = table.FirstOrDefault(pair => pair.Value == source).Key;
            if (original is not null) { source = original; break; }
        }
        return Translations.TryGetValue(Language, out var selected) && selected.TryGetValue(source, out var value) ? value : source;
    }

    public static string Format(string source, params object?[] args) => string.Format(Translate(source), args);

    public static void Apply(Window window)
    {
        var nodes = new List<DependencyObject>();
        Collect(window, nodes, new HashSet<DependencyObject>());
        foreach (var node in nodes)
        {
            var sources = OriginalTexts.GetValue(node, _ => new TextSources());
            if (node is Window itemWindow)
            {
                sources.Title ??= itemWindow.Title;
                itemWindow.Title = TranslateFromSource(sources.Title);
            }
            if (node is TextBlock text && BindingOperations.GetBindingBase(text, TextBlock.TextProperty) is null)
            {
                sources.Text ??= text.Text;
                text.Text = TranslateFromSource(sources.Text);
            }
            if (node is ContentControl content && BindingOperations.GetBindingBase(content, ContentControl.ContentProperty) is null && content.Content is string value)
            {
                sources.Content ??= value;
                content.Content = TranslateFromSource(sources.Content);
            }
            if (node is FrameworkElement element && element.ToolTip is string tip)
            {
                sources.ToolTip ??= tip;
                element.ToolTip = TranslateFromSource(sources.ToolTip);
            }
        }
    }

    private static string TranslateFromSource(string source) =>
        Translations.TryGetValue(Language, out var selected) && selected.TryGetValue(source, out var value) ? value : source;

    private sealed class TextSources
    {
        public string? Title { get; set; }
        public string? Text { get; set; }
        public string? Content { get; set; }
        public string? ToolTip { get; set; }
    }

    private static void Collect(DependencyObject node, List<DependencyObject> nodes, HashSet<DependencyObject> visited)
    {
        if (!visited.Add(node)) return;
        nodes.Add(node);
        var children = LogicalTreeHelper.GetChildren(node).OfType<DependencyObject>().ToArray();
        foreach (var child in children) Collect(child, nodes, visited);
    }
}

internal sealed record LanguageOption(string Code, string DisplayName);
