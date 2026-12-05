# Performans notları

Ölçüm yöntemi: `PerformanceSettings.perfLoop` açık release APK; park sahnesinde "Hoca göstersin"
kaydı kabin görünümünde arka arkaya oynar, 10 sn'de bir `PERF` satırı (`adb logcat -s Unity`).
Sıcaklık: `adb shell dumpsys battery` (pil sıcaklığı), kısma: `adb shell dumpsys thermalservice`.
Her yapılandırma 10 dk.

**Geçme ölçütü:** ortalama ≥ 29 fps, en kötü 1 sn ≥ 25 fps, son 2 dk ortalaması ≥ 28.

| # | Yapılandırma | Tarih | Telefon | Ort. fps | En kötü 1 sn | %99 kare (ms) | Son 2 dk | Sıcaklık (baş → son) | Kısma | Sonuç |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | Aynasız kabin | | | | | | | | | |
| 2 | + sol ayna | | | | | | | | | |
| 3 | + sağ ayna | | | | | | | | | |
| 4 | + iç ayna | | | | | | | | | |

## Notlar
