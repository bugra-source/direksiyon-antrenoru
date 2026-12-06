# Performans notları

Ölçüm yöntemi: `PerformanceSettings.perfLoop` açık release APK; park sahnesinde "Hoca göstersin"
kaydı kabin görünümünde arka arkaya oynar, 10 sn'de bir `PERF` satırı (`adb logcat -s Unity`).
Sıcaklık: `adb shell dumpsys battery` (pil sıcaklığı), kısma: `adb shell dumpsys thermalservice`.
Her yapılandırma 10 dk.

**Geçme ölçütü:** ortalama ≥ 29 fps, en kötü 1 sn ≥ 25 fps, son 2 dk ortalaması ≥ 28.

| # | Yapılandırma | Tarih | Telefon | Ort. fps | En kötü 1 sn | %99 kare (ms) | Son 2 dk | Sıcaklık (baş → son) | Kısma | Sonuç |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Aynasız kabin | 6 Ara | Xiaomi 23021RAAEG (Adreno 610) | 29,9 | 29,9 | 33,4 | 29,9 | 31 → 33 °C | yok (0) | **geçti** |
| 2 | + sol ayna (20 Hz, 256×128) | 6 Ara | Xiaomi 23021RAAEG (Adreno 610) | 29,9 | 29,9 | 33,5 | 29,9 | 29 → 30 °C | yok (0) | **geçti** |
| 3 | + sağ ayna (her biri 20 Hz, 256×128) | 6 Ara | Xiaomi 23021RAAEG (Adreno 610) | 29,9 | 29,9 | 33,5 | 29,9 | 31 → 32 °C | yok (0) | **geçti** |
| 4 | + iç ayna | | | | | | | | | |

## Notlar
- Ekran 2400×1080, render scale 0,8, hedef 30 fps.
- Ölçüm sırasında telefon şarjdaydı (adb USB); sıcaklık pil sıcaklığıdır.
- Ölçüm 3: logcat sürekli dosyaya yazıldı; 65 satır (t=10–650) eksiksiz. İki ayna toplam 40 çizim/sn (her biri 20 Hz). İlk satır (açılış) hesaba katılmadı.
- Ölçüm 2: ayna gerçekte 20,0 Hz çizildi (PERF `mirrorHz`). **Eksik veri:** logcat arabelleği dolduğu için t=50–290 sn arası satırlar kayboldu; t=10–40 (ölçüm sırasında görüldü) ve t=300–660 (37 satır) var. Sıcaklık ve odak kaydı tüm süreyi kapsıyor (kısma yok). Betik düzeltildi: sonraki ölçümlerde logcat sürekli dosyaya yazılıyor.
- Ölçüm 1: ilk 10 sn'lik satır (açılış takılması: ort 22,5) hesaba katılmadı; kalan 59 satır sabit.
