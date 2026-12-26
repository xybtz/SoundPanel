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

En güncel `SoundPanelSetup-*.zip` dosyasını [GitHub Releases](https://github.com/xybtz/SoundPanel/releases) sayfasından indirip çıkart; içindeki kurulum dosyasını çalıştır. Kurulum dosyası kendi .NET bileşenlerini içerir; ayrıca .NET Runtime kurman gerekmez. Kurulum sırasında VB-CABLE sürücüsünü yüklemeyi seçebilirsin. Seçersen kurulum, sürücüyü VB-Audio’nun resmi sunucusundan indirir ve çalıştırmadan önce SHA-256 değerini doğrular. Bu adım için internet gerekir; sürücü kurulumu yönetici izni isteyebilir ve Windows yeniden başlatma talep edebilir.

VB-CABLE, VB-Audio tarafından yayımlanan bağış destekli bir yazılımdır. Sürücü seçeneği işaretlenirse üreticinin paketi kurulum sırasında indirilir; kaynak ve lisans bilgileri yükleyicide gösterilir. Sürücüyü ayrıca [vb-audio.com/Cable](https://vb-audio.com/Cable/) adresinden edinebilirsin.

Yeni Windows indirmelerinde SmartScreen itibar uyarısı çıkabilir. Devam etmeden önce dosyanın bu deponun [Releases](https://github.com/xybtz/SoundPanel/releases) sayfasından geldiğini kontrol et.

## Kaynaktan derleme

Gereksinimler: Windows, .NET 10 SDK ve Inno Setup 6 veya 7.

```powershell
pwsh -File .\scripts\prepare-release.ps1
```

Script, Windows x64 için kendi kendine yeterli uygulama çıktısını oluşturur ve kurulum dosyasını derler. VB-CABLE Driver Pack 46, kullanıcı sürücü yüklemeyi seçerse kurulum sırasında VB-Audio’nun resmi sunucusundan indirilir ve sabitlenmiş SHA-256 değeri doğrulanır. Paket kaynak depoya eklenmez veya kurulum dosyasına gömülmez.

## Katkıda bulun

Hata bildirimi ve katkı pull request’leri memnuniyetle karşılanır. Ses sorunlarında Windows ve uygulama sürümünü, ayrıca tekrarlama adımlarını paylaş. Özel kayıtlarını veya kişisel ses dosyalarını depoya yükleme.

## Lisans

SoundPanel kaynak kodu [MIT Lisansı](LICENSE) ile yayımlanır. Üçüncü taraf bileşenlerin lisansları farklı olabilir; ayrıntılar için [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) dosyasına bak.

## Kod imzalama

Mevcut kurulum dosyaları imzasızdır. SignPath Foundation başvurumuzu, SoundPanel henüz yeterli topluluk kullanımı ve görünürlüğe ulaşmadığı için kabul etmedi. Proje büyüdüğünde yeniden başvuracağız. O zamana kadar dosyaları yalnızca [GitHub Releases](https://github.com/xybtz/SoundPanel/releases) sayfasından indirip yayımlanan SHA-256 değerini doğrula. Yeni indirmelerde SmartScreen itibar uyarısı çıkabilir. Ayrıntılar için [kod imzalama politikasına](CODE_SIGNING.md) bak.
