# Direksiyon Antrenörü

> Türkiye B sınıfı direksiyon sınavının manevra alanlarına hazırlayan mobil simülasyon. Unity 6.3 (URP) · C# · Android.
>
> *A mobile trainer for the maneuver sections of the Turkish driving test (parallel parking, hill start), built in Unity 6.3 URP with a custom, unit-tested pure-C# vehicle physics core.*

**Durum:** aktif geliştirme, prototip (4 Aralık 2026'da başladı). İlk kullanıcı testleri yapıldı.

Arayüz tasarımı (hedef görünüm; oyun içi ekran görüntüleri eklenecek):

| Ana menü | Hoca modu (üstten) | Kabin + aynalar |
|---|---|---|
| ![Ana menü](docs/img/ana-menu.png) | ![Hoca modu](docs/img/surus-ustten-hoca.png) | ![Kabin](docs/img/surus-kabin-aynali.png) |

## Ne yapıyor?

Açık dünya değil; her manevra kısa, ayrı bir sahne:

- **Paralel (geri) park:** dubalar, kaldırım, sınavdaki gibi en fazla 2 hamle ve kaldırıma mesafe kuralları.
- **Eğimli yolda kalkış:** debriyaj + gaz ile kalkış, geri kayma ölçümü, stop etme.
- **Manuel ve otomatik vites.**
- **İki görünüm, aynı mantık:**
  - *Hoca modu:* üstten ortografik kamera, ipuçları ve kaydedilmiş girdilerin yeniden oynatıldığı "hoca gösterimi".
  - *Pratik/Sınav modu:* birinci şahıs kabin; sol, sağ ve iç ayna kameraları, "omuza bak" düğmeleri.
- **Sınav gibi değerlendirme:** hatalar resmî değerlendirme formundaki gibi kırmızı / sarı / mavi gruplanır; 1 kırmızı, 2 sarı veya 5 mavi hata = başarısız. Sinyal ve ayna/omuz bakışları kaydedilir.

## Teknik öne çıkanlar

- **Kendi araç fiziği (`Ehliyet.Core`):** Unity'den bağımsız saf C# derlemesi (`noEngineReferences`). Ackermann bisiklet modeli, motor (rölanti/stop), debriyaj kavrama bölgesi, manuel/otomatik vites kutusu, yokuş kuvveti. Unity'nin WheelCollider/Rigidbody'si kullanılmıyor.
- **Belirlenimci simülasyon:** Core 50 Hz sabit adımla çalışır (`Step(dt, inputs)`); FPS'ten bağımsız aynı sonuç. Bu sayede "hoca gösterimi" sadece girdileri kaydedip yeniden oynatıyor.
- **Kendi çarpışma sistemi:** 2D düzlemde OBB / ayırıcı eksen testi (SAT).
- **Birim testleri:** Core'daki her davranış NUnit EditMode testleriyle kapsanıyor (**470+ test**).
- **Veri odaklı:** sınav kuralları, eşikler ve hata renkleri `rules.json`'da; her kuralın kaynağı ve doğrulama durumu (`dogrulandi` / `eski_metin` / `dogrulanamadi`) yazılı. Araç, manevra ve sınav akışı JSON verisi; ekrandaki tüm metinler dil dosyasında (`tr.json`).
- **Mobil performans:** 3 ayna kamerası düşük çözünürlüklü RenderTexture ve 20 Hz yenileme ile; orta seviye Android'de ~30 fps, ısınma/throttle ölçümleri yapıldı.
- **Modlar:** Hoca (ipuçları + gösterim), Pratik (kabin, ipucu yok), Sınav (üstten bakış kilitli, sonuç ekranı); modlar ve manevra listesi veriden (`modes.json`, `country.json`).
- **Prosedürel motor sesi:** hazır kayıt yerine devire bağlı, açılışta üretilen ses döngüsü.
- **Dokunmatik kontroller:** iki başparmakla sürüş (direksiyon + ileri/geri kaydırıcı), yokuşta ayrı debriyaj ve gaz kaydırıcıları.

## Mimari

```
Assets/Scripts/
  Core/   Ehliyet.Core   saf C#: Vehicles, Geometry (OBB/SAT), Maneuvers, Exam (kurallar, hata sayımı, bakış kaydı), Data
  Game/   Ehliyet.Game   Unity tarafı: girdi, kameralar (üstten / kabin / ayna / omuz), arayüz
Assets/Tests/Core/       Ehliyet.Core.Tests (EditMode)
Assets/Data/Countries/TR/  rules.json, araç ve manevra verileri
```

Bağımlılık yönü: `Game → Core`. Core Unity'yi bilmez; kamera modları soyut bir arayüz arkasında.

## Teknolojiler

Unity 6.3 LTS · Universal Render Pipeline · C# · Input System · Unity Test Framework (NUnit) · Newtonsoft.Json · Android (IL2CPP, ARM64)

## Çalıştırma

1. Unity 6.3 LTS (6000.3.30f1) ile projeyi aç.
2. Testler: Window › General › Test Runner › EditMode › Run All
   (veya komut satırından `Unity.exe -batchmode -projectPath . -runTests -testPlatform EditMode`).
3. Android: File › Build Profiles › Android › Build And Run.

## Yol haritası

- [x] Araç fiziği çekirdeği + testler
- [x] Paralel park ve yokuşta kalkış sahneleri
- [x] Kabin kamerası, aynalar, omuza bakma
- [x] Kırmızı/sarı/mavi hata sistemi, sinyal ve bakış kaydı
- [x] Ana menü ve Hoca / Pratik / Sınav modları
- [ ] Direksiyon ve pedal arayüzünün yeniden tasarımı
- [ ] L park, dar alanda geri dönüş, ani fren, araç bilgisi
- [ ] "Sınav Günü": sahneleri zincirleyen tam prova modu
- [ ] Akan trafik sahneleri (yayaya yol verme vb.)

## Not

Bağımsız bir proje; MEB ile bağlantısı yoktur. Değerlendirme kriterleri resmî formdan kendi cümlelerimizle uyarlanmıştır. Uygulama gerçek sınavın tamamını değil, manevra alanlarını ve araç bilgisini çalıştırır.

## Geliştirici

Buğra — Unity / C#

## Telif / Copyright

© 2026 Buğra. Tüm hakları saklıdır. Bu repo açık kaynak değildir; kod yalnızca inceleme amacıyla gösterilmektedir. İzinsiz kopyalanamaz, dağıtılamaz, değiştirilerek yayımlanamaz ve ticari amaçla kullanılamaz.

© 2026 Buğra. All rights reserved. This repository is not open source; the code is shown for review purposes only. No permission is granted to copy, distribute, modify or use it commercially.
