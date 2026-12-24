# SoundPanel

[English](README.md) · **Türkçe** · [Русский](README.ru.md) · [简体中文](README.zh-CN.md)

SoundPanel; Windows bilgisayarda çıkış sesini ve mikrofon seviyesini ayarlamak, sesleri sanal mikrofona yönlendirmek, ses panosu kullanmak ve mikrofon gürültüsünü azaltmak için hazırlanmış bir masaüstü uygulamasıdır.

## Özellikler

- Sol ve sağ ses kanallarını ayrı ayrı ayarlama ve yazılımsal ses yükseltme
- Mikrofon seviyesi kontrolü ve canlı ses yönlendirme
- İsim verilebilen, kaydedilen ve kısayol atanabilen ses panosu
- Hafif, orta ve ultra seviyelerde RNNoise mikrofon gürültü azaltma
- Türkçe, İngilizce, Rusça ve Basitleştirilmiş Çince arayüz
- VB-CABLE sürücüsünü isteğe bağlı kurabilen Windows yükleyicisi

## İndir ve kur

En güncel `SoundPanelSetup-*.zip` dosyasını [GitHub Releases](https://github.com/xybtz/SoundPanel/releases) sayfasından indirip çıkart; içindeki kurulum dosyasını çalıştır. Kurulum dosyası kendi .NET bileşenlerini içerir; ayrıca .NET Runtime kurman gerekmez. Kurulum sırasında VB-CABLE sürücüsünü yüklemeyi seçebilirsin. Sürücü kurulumu yönetici izni isteyebilir ve Windows yeniden başlatma talep edebilir.

VB-CABLE, VB-Audio tarafından yayımlanan bağış destekli bir yazılımdır. Kurulumda üreticinin orijinal paketi kullanılır; kaynak ve lisans bilgileri yükleyicide gösterilir. Sürücüyü ayrıca [vb-audio.com/Cable](https://vb-audio.com/Cable/) adresinden edinebilirsin.

Yeni Windows indirmelerinde SmartScreen itibar uyarısı çıkabilir. Devam etmeden önce dosyanın bu deponun [Releases](https://github.com/xybtz/SoundPanel/releases) sayfasından geldiğini kontrol et.

## Kaynaktan derleme

Gereksinimler: Windows, .NET 10 SDK ve Inno Setup 6 veya 7.

```powershell
pwsh -File .\scripts\prepare-release.ps1
```

Script, Windows x64 için kendi kendine yeterli uygulama çıktısını oluşturur, VB-Audio’nun resmi sunucusundan VB-CABLE Driver Pack 46’yı indirip SHA-256 değerini doğrular ve kurulum dosyasını derler. Sürücü paketi kaynak depoya eklenmez; yok sayılan `build` klasöründe tutulur.

## Katkıda bulun

Hata bildirimi ve katkı pull request’leri memnuniyetle karşılanır. Ses sorunlarında Windows ve uygulama sürümünü, ayrıca tekrarlama adımlarını paylaş. Özel kayıtlarını veya kişisel ses dosyalarını depoya yükleme.

## Lisans

SoundPanel kaynak kodu [MIT Lisansı](LICENSE) ile yayımlanır. Üçüncü taraf bileşenlerin lisansları farklı olabilir; ayrıntılar için [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) dosyasına bak.
