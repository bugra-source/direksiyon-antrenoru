# Sinyal + bakış kaydı (park 5a, 5ğ, 5h, 5ı) — ayrıntılı plan

> **Onaylandı (7 Ara).** Uygulanan kapsam: yalnız adım 1–4. Adım 5 (hoca gösterimi) ve APK bu turda yok; push yok.

## 0. Onayla gelen ekler
1. **"Done" sayısal eşikle:** gövde, alan sınırının `exitClearance` (0,10 m) kadar dışına çıkmış **ve** "Bitirdim"den beri net `exitForwardDistance` (1,0 m) ileri gitmiş olmalı. İki eşik de `parallel-park.json`'da `tahmin` künyesiyle.
2. **Test:** park sırasında direksiyon ortadan geçince sinyalin kapanması.
3. **Çıkışta sıkışma** davranışı `docs/gece-notlari.md`'ye yazılır; karar kullanıcıda.

## 1. Bağlam
Ek-4 formunda rengi doğrulanmış ama bugün **ölçülmeyen** sekiz madde var; dördü park:

| Kod | Ek-4 | Renk | Bugün |
|---|---|---|---|
| `park.approach_signal` | 5a: alana yaklaşırken sinyal vermeme | kırmızı | ölçülmüyor |
| `park.exit_mirrors` | 5ğ: alandan çıkarken aynaları kontrol etmeme | kırmızı | ölçülmüyor |
| `park.exit_signal` | 5h: alandan çıkarken sinyal vermeme | kırmızı | ölçülmüyor |
| `park.exit_shoulder` | 5ı: alandan çıkarken omuz üstü bakış yapmama | sarı | ölçülmüyor |

Kodlar, renkler ve hata metinleri `rules.json` ve `tr.json`'da hazır. Eksik olan: sinyal, bakış kaydı, kontrol kuralı ve park'ta "alandan çıkış" aşaması. Bu iş Sınav modunu park'ta gerçek forma yaklaştırır ve uygulamayı ayıran özelliği ("aynalara bakarak park") ölçülebilir yapar.

## 2. Kullanıcı kararları (7 Ara)
1. **Kapsam:** park + ortak altyapı. Yokuş 18b/18c/18ç "yokuşta kabin" işiyle gelir; 18a için ileride yaklaşma aşaması gerekir.
2. **Ayna kontrolü = aynaya dokunmak.** Kabinde ekrandaki aynaya dokununca ~1 sn büyür ve bakış kaydedilir. Üstten görünümde aynalar görünmediği için küçük "Sol / İç / Sağ ayna" düğmeleri çıkar.
3. **Alandan çıkış aşaması eklenir.** "Bitirdim" sonrası araç alandan ileri çıkar: önce sol sinyal, aynalar, sol omuz. Sonuç (Sınav paneli) çıkış bitince.
4. **Sinyal gerçek araç gibi.** Sol/Sağ aç/kapa; direksiyon o yöne kırılıp ortaya dönünce kendiliğinden kapanır; elle de kapatılır. Yanıp sönen ok + tık sesi.

**Kapsam dışı:** yokuş maddeleri (18a–18ç), dörtlü flaşör, "gereksiz sinyal" ya da "sinyali açık unutma" hatası (formda yok), park 5f/5g/5i (stop, beceri, tehlike), bakışı baş takibiyle algılama.

## 3. Kurallar ve yorumlarımız
| Madde | Ne zaman değerlendirilir | Ne aranır | Eksikse |
|---|---|---|---|
| 5a | park aşamasında **ilk geri hamlenin başladığı an** | sağ sinyal açık | `park.approach_signal` |
| 5h | "Bitirdim"den sonra **ilk ileri hamlenin başladığı an** | sol sinyal açık | `park.exit_signal` |
| 5ğ | aynı an | "Bitirdim"den beri **sol ayna ve iç ayna**ya bakılmış | `park.exit_mirrors` |
| 5ı | aynı an | "Bitirdim"den beri **sol omuz**a bakılmış | `park.exit_shoulder` |

Yorum notları (resmî metin bu ayrıntıyı vermiyor; veride `tahmin` künyesiyle yazılır, değiştirmek kod gerektirmez):
- "Hamle başladı" = araç duruyor sayılma hızını (`stationarySpeed`, 0,2 km/sa) aştı. Sinyal o anda açık olmalı. Sonradan açmak sayılmaz.
- "Aynalar" (çoğul) = çıkış yönündeki dış ayna + iç ayna. Sağ aynaya bakmak gerekmez ama sayılmaz da bozulmaz.
- Çıkış bakışları "Bitirdim"den önce yapılırsa sayılmaz: kontrol, park bittikten sonra ve kalkmadan önce yapılır.
- Her madde bir kez değerlendirilir. Tekrar denemede ("Baştan") sıfırlanır.
- Çıkışta geri küçük hamle yapmak serbest; değerlendirme ilk **ileri** hamlede.
- Kendiliğinden kapanma 5a'yı etkilemez: sağa kırmadan önce ilk geri hamle başlar, sinyal o an açıktır; sonra direksiyon ortalanınca sinyal kapanır (gerçek araç gibi).

## 4. Kullanıcı akışı (park, her mod)
1. Sahne açılır, araç alanın ilerisinde durur.
2. **Sağ sinyal** → geri park (mevcut kurallar aynı). Hoca modunda geri gitmeden önce yönerge: "Geri gitmeden önce sağ sinyali ver."
3. **"Bitirdim"** → park ölçülür (mevcut: alanda, kaldırıma ≤ 50 cm, vb.). Ekranda "Alandan çık: sol sinyal, aynalar, sol omuz, sonra ileri."
4. **Çıkış:** sol sinyal, sol aynaya ve iç aynaya dokun, "Sol omuz", ileri çık. Hoca modunda yapılacaklar satırı işaretlenerek ilerler: `Sol sinyal ✓ · Sol ayna ✓ · İç ayna · Sol omuz · İleri çık`.
5. Araç alandan tamamen çıkınca deneme biter → Hoca/Pratik'te "Doğru park ettin ve alandan çıktın!" ya da hata listesi; Sınav'da GEÇTİ / KALDI paneli.
- Hata sınırı aşılırsa (ör. 5a kırmızı) Sınav paneli **hemen** açılır (mevcut davranış).
- Kullanıcı çıkış yapmazsa deneme bitmez; "Baştan" ile yeniden başlar.

## 5. Veri
**Taşıt verisi** (`b-automatic.json`, `b-manual.json`), yeni `signal` bölümü:
```json
"signal": {
  "armWheelAngle":    { "value": 8,    "unit": "deg", "source": "Sinyal kolu direksiyon belirgin kırılınca kurulur; teker açısı karşılığı (ayar)", "status": "tahmin" },
  "cancelWheelAngle": { "value": 2,    "unit": "deg", "source": "Direksiyon ortaya dönünce kapanır (ayar)", "status": "tahmin" },
  "blinkPeriod":      { "value": 0.75, "unit": "s",   "source": "Tipik sinyal hızı dakikada ~80 yanıp sönme", "status": "tahmin" }
}
```
Doğrulama: `0 < cancel < arm < maxWheelAngle`, `blinkPeriod > 0`.

**Manevra verisi** (`parallel-park.json`), yeni `checks` bölümü:
```json
"checks": {
  "approachSignal": { "value": "right", "unit": "side", "source": "Ek-4 m. 5a; değerlendirme anı = ilk geri hamle (yorum)", "status": "tahmin" },
  "exitSignal":     { "value": "left",  "unit": "side", "source": "Ek-4 m. 5h; an = Bitirdim sonrası ilk ileri hamle (yorum)", "status": "tahmin" },
  "exitMirrors":    { "value": ["left", "interior"], "unit": "mirror_list", "source": "Ek-4 m. 5ğ 'aynalar'; çıkış yönündeki dış ayna + iç ayna (yorum)", "status": "tahmin" },
  "exitShoulder":   { "value": "left",  "unit": "side", "source": "Ek-4 m. 5ı; trafik sağdan akar, çıkış sola (yorum)", "status": "tahmin" }
}
```
Status `tahmin` çünkü "ne zaman ve hangi ayna" bizim yorumumuz; kodların rengi `rules.json`'da `dogrulandi` kalır.

**Kural kaynağı** (`rules.json`): dört kodun `source` metnindeki "(henüz ölçülmüyor)" ibaresi kaldırılır; renk ve durum değişmez.

**Dil** (`tr.json`), yeni anahtarlar (örnek):
- `control.signal_left` / `control.signal_right` (ok işareti + "Sinyal")
- `view.mirror_left` / `view.mirror_interior` / `view.mirror_right` ("Sol ayna", "İç ayna", "Sağ ayna")
- `park.hint.signal_right` ("Geri gitmeden önce sağ sinyali ver.")
- `park.exit.instruction` ("Alandan çık: sol sinyal, aynalar, sol omuz, sonra ileri.")
- `park.exit.check.*` (sinyal, sol ayna, iç ayna, sol omuz, ileri çık)
- `park.success` güncellenir ("Doğru park ettin ve alandan çıktın!"); "henüz ölçülmüyor" kalkar.
- Gösterim yönergeleri: `demo.park.signal_right`, `demo.park.finish`, `demo.park.exit_*`.

## 6. Core (saf C#, testli)
**`Vehicles/TurnSignal`**
- `SignalSide { None, Left, Right }`
- `State`, `Toggle(side)` (aynı yön → kapat; öbür yön → geç ve kurulumu sıfırla), `Step(wheelAngle)` → kendiliğinden kapandıysa `true`, `Reset()`.
- Kurulum: sağ sinyalde teker açısı ≥ `armWheelAngle` olunca kurulur; kuruluyken ≤ `cancelWheelAngle`'a dönünce kapanır. Sol için işaretler ters (+ = sağ sözleşmesi).
- `SignalDefinition` + `VehicleDefinitionLoader`/`Validator` (isteğe bağlı bölüm değil: iki taşıtta da zorunlu).

**`Exam/ObservationLog`** (CLAUDE.md'deki "bakış kaydı")
- `Glance { LeftMirror, InteriorMirror, RightMirror, LeftShoulder, RightShoulder }`
- `Time` (simülasyon saniyesi, `Advance(dt)` ile), `RecordGlance(g)`, `RecordSignal(side)`, `Signal` (şu anki), `GlancedSince(g, since)`, `Clear()`.
- Kayıtlar listede tutulur (ileride Sınav Günü özeti ve "bakmadan manevra" için).

**`Maneuvers/ObservationCheck`**
- `ObservationRequirement { Signal, Mirrors[], Shoulder, SignalCode, MirrorsCode, ShoulderCode }`
- `Missing(requirement, log, since)` → eksik kodlar (sinyal anlık; ayna ve omuz `since`'ten beri).

**`Data/ParamReader`**
- `ReadChoice(name, allowed[])` (künyeli tek metin, ör. `"right"`) ve `ReadChoiceList(name, allowed[])` (künyeli metin listesi). Yanlış değer ya da boş liste `DataException`.

**`Maneuvers/ParallelParkSession`** (durum makinesi)
- `ParkPhase { Parking, Exiting, Done }`; kurucu `ObservationLog` ve `checks` alır.
- `Parking`: mevcut sayımlar + ilk geri hamlede 5a.
- `Finish()`: mevcut park ölçümü, sonra `Exiting`; `_exitSince = log.Time`. `Finished` (park ölçüldü) ayrı kalır, `Phase` eklenir.
- `Exiting`: içeride hamle/giriş sayımı yapılmaz; temaslar sayılır; ilk ileri hamlede 5h, 5ğ, 5ı; gövde alanla artık kesişmiyorsa ve araç ileri gitmişse `Done`.
- `Succeeded` = `Done` ve ihlal yok. `CanFinish` aynı.

**`Assist/InputRecording`**
- `InputSegment`'e isteğe bağlı alanlar: `Signal` (`"left" | "right" | "off"`), `Glance` (bakış adı), `Action` (`"finish"`); parçanın ilk adımında bir kez uygulanır.
- Yükleyici bilinmeyen değeri reddeder; oynatma bu olayları `TryNext` ile dışarı verir.
- (İsteğe bağlı) `InputRecorder` sinyal/bakış olaylarını da kaydeder: kullanıcının kendi denemesi gösterime dönüştürülebilsin.

## 7. Game
**Sahne ve bağlantı**
- `ManeuverScene`: `TurnSignal` ve `ObservationLog` sahibi. `OnStep`'te `log.Advance(dt)` ve `signal.Step(state.WheelAngle)`; kapanma olunca `log.RecordSignal(None)`. `ToggleSignal(side)`, `RecordGlance(g)`; `OnReset`'te sıfırlama.
- `ParallelParkScene`: oturuma log ve `checks`'i verir; `IsAttemptEnded` / `IsAttemptComplete` → `Phase == Done`.
- `SimulationRunner.Show(segment)`: gösterimde `Signal` / `Glance` / `Action` parçalarını sahneye uygular. `ReplayFinished → Finish` bağı kalkar (finish artık kayıtta).

**Sinyal düğmeleri** (`UI/SignalButtons`)
- Aday yerleşim: direksiyon sürgüsü panelinin üst köşelerinde "◀" ve "▶" (gerçek araçta sinyal kolu direksiyonun yanında). Panelin geri kalanı sürgü olarak kalır.
- Açıkken amber yanıp söner (`blinkPeriod`); kapanınca normal.
- **Tık sesi:** açılışta üretilen kısa ses (`EngineLoopSynth` gibi, hazır kayıt yok); yarım periyotta bir. Ses ayarı `Assets/Data/Audio/` altında yeni veri dosyasında.
- Ok karakterleri yazı tipinde yoksa "Sol / Sağ" yazılır (editörde ekran görüntüsüyle bakılır).
- Hoca, Pratik ve Sınav'da var; Hoca gösteriminde düğmeler gösterimi izler.

**Aynaya dokunma**
- `MirrorRenderer` çerçevelerine dokunma bileşeni: dokununca `RecordGlance`, çerçeve `mirrorZoomScale` (1,5×) kadar `mirrorZoomSeconds` (1 sn) büyür, sonra eski boyuna döner. Ayarlar `CameraSettings`'te. Büyürken çizim çözünürlüğü değişmez.
- Omuza bakılırken aynalar gizli olduğu için o sırada dokunulamaz (doğal).
- **Üstten görünüm:** üç küçük düğme "Sol ayna / İç ayna / Sağ ayna". Aday yer: kabindeki aynaların ekran konumlarına yakın; alanı ve dubaları kapatmamalı. Kesin yer editörde ekran görüntüsüyle belirlenir. Sınav'da üstten görünüm kilitli olduğu için çıkmaz.

**Omuz**
- `ShoulderLook.GlanceStarted(side)` → `LeftShoulder / RightShoulder`.

**Yönerge ve sonuç**
- `ParkHud`: Hoca modunda geri gitmeden önce sinyal ipucu; çıkışta yapılacaklar satırı (✓ işaretli). Her modda "Bitirdim"den sonra "Alandan çık" yönergesi. Pratik ve Sınav'da yapılacaklar satırı yok, yalnız hata satırı.
- `ExamResultPanel`: değişmez; tetik `IsAttemptEnded` artık çıkış sonunda.

## 8. Hoca gösterimi
- `parallel-park-demo.json`'a eklenecek sıra: sağ sinyal → (mevcut park) → `finish` → sol sinyal → sol ayna → iç ayna → sol omuz aç / kapat → ileri, sola kırarak çık → direksiyonu düzelt.
- Çıkış yolu simülasyonda aranır (dubaya değmeden, en az hamleyle); bulunan yol `tahmin` künyesiyle yazılır, hoca doğrulamadı.
- Bulunamazsa geri küçük hamle + ileri sola kırma denenir; o da olmazsa gösterim çıkışta durur ve bu söylenir.
- Test: gösterim baştan sona hiçbir hata kodu üretmeden `Done`'a ulaşır (mevcut `ParkDemo_ParksCorrectly…` testi genişler).

## 9. Testler
**Core (yeni ya da genişleyen)**
- `TurnSignalTests`: aç/kapa; öbür yöne geçiş; sağa kır → ortaya dön → kapanır; kurulmadan ortada kalırsa kapanmaz; ters yöne kırmak kurmaz; sol için ayna davranış; `Reset`.
- `ObservationLogTests`: zaman ilerler; `GlancedSince` sınırları (önce/sonra/aynı an); sinyal geçmişi; `Clear`.
- `ObservationCheckTests`: her eksik ayrı kod; hepsi tamam → boş; bakış `since`'ten önceyse sayılmaz; yanlış yönde sinyal eksik sayılır.
- `ParamReader` testleri: `ReadChoice`, `ReadChoiceList` (geçersiz değer, boş liste, eksik künye).
- Taşıt yükleyici: `signal` bölümü, birim çevirisi, doğrulama hataları.
- Park yükleyici: `checks` bölümü.
- `ParallelParkSessionTests`: 5a var/yok; sağ sinyal geri hamleden **sonra** açılırsa yine 5a; çıkış aşamasına geçiş; çıkışta her eksik ayrı; bakışlar Bitirdim'den önceyse sayılmaz; çıkışta geri küçük hamle serbest; çıkışta duba teması sayılır; `Done` ancak alan dışında; `Succeeded` ancak `Done` + ihlalsiz; çıkışta içeride hamle sayılmaz.
- `InputRecording` testleri: yeni alanların okunması ve oynatmada bir kez verilmesi; bilinmeyen değer reddi.
- Gösterim testi (yukarıda).
- `ExamVerdict` testleri değişmez.

**Game** (`Ehliyet.Game.Tests`): sinyal yanıp sönme fazı ve ayna büyütme zamanlayıcısı için saf yardımcılar varsa onların testleri.

## 10. Adımlar (her biri ayrı commit; derleme temiz, testler yeşil; push yok)
1. **Core sinyal + bakış kaydı:** `TurnSignal`, `ObservationLog`, taşıt `signal` verisi, `ParamReader` seçim okuyucuları + testler.
2. **Core park kuralları + çıkış aşaması:** `checks` verisi, `ObservationCheck`, `ParallelParkSession` aşamaları, `rules.json` kaynak metinleri + testler.
3. **Game bağlantı + sinyal arayüzü:** sahne sahipliği, sinyal düğmeleri, yanıp sönme, tık sesi. Editörde ekran görüntüsü.
4. **Game bakış arayüzü:** aynaya dokunma + büyütme, üstten görünüm ayna düğmeleri, omuz bağlantısı, `ParkHud` yönergeleri ve yapılacaklar satırı.
5. **Hoca gösterimi:** `InputRecording` alanları, gösterim kaydı + çıkış yolu araması + test.
6. **Editör doğrulaması:** Sınav'da üç senaryo (aşağıda), Hoca'da gösterim, Pratik'te üstten ayna düğmeleri.
7. **APK → telefonda sen denersin;** notlar (`CLAUDE.md` "Ölçülmeyenler" satırı dahil, `docs/gece-notlari.md`). Push yalnız "push et" deyince.

Her adım öncesi Unity açık ve MCP sunucusu çalışır olmalı (Unity yeniden açıldıysa Window › MCP for Unity › Start Server). Core adımları Unity'siz `dotnet` ile de denetlenebilir.

## 11. Riskler ve açık noktalar
- **Ekran kalabalığı:** iki sinyal + üstten görünümde üç ayna düğmesi. 844×390'da ekran görüntüsüyle yerleştirilir; dokunma hedefi en az 44 px. Sığmazsa sinyal düğmeleri tek bir "◀ Sinyal ▶" çubuğunda birleşir.
- **Yanlışlıkla ayna dokunuşu:** aynalar sürgülerin yakınında; yanlış dokunuş yalnız "bakıldı" sayar. Telefonda bakılacak.
- **5a kırmızı:** sinyali unutan Sınav kullanıcısı ilk geri hamlede KALDI alır (gerçek sınav gibi). Pratik'te yalnız hata satırı, Hoca'da önceden ipucu.
- **Sınav park süresi uzar** (çıkış eklendi); bilinçli.
- **Gösterim çıkış yolu** bulunamayabilir (bkz. 8).
- **Yazı tipi:** "◀ ▶ ✓" karakterleri yerleşik yazı tipinde olmayabilir; editörde bakılır, gerekirse düz metin.
- **Sonradan karar gerekebilecekler:** çıkışta iç ayna şart mı (şimdilik evet), sinyalin "o an açık" yerine "son N sn içinde açılmış" sayılması (şimdilik o an), sağ aynaya bakmanın ayrıca istenmesi (şimdilik hayır). Hepsi veride, kod değişmeden ayarlanır.
- **Yokuş:** bu işte değişmez; 18b/18c/18ç "ölçülmüyor" kalır, `CLAUDE.md`'de böyle yazılır.

## 12. Doğrulama
- Her adımda EditMode testleri yeşil (şu an 398), konsol hatasız.
- Editörde Sınav'da:
  - (a) sağ sinyal + park + Bitirdim + sol sinyal + sol ayna + iç ayna + sol omuz + çıkış → **GEÇTİ**, hata yok.
  - (b) sinyalsiz ilk geri hamle → 5a kırmızı → **KALDI** paneli hemen.
  - (c) çıkışta omuz unutuldu → 5ı sarı; çıkış bitince **GEÇTİ** (1 sarı, sınır 2).
  - (d) çıkışta sinyal yok → 5h kırmızı → **KALDI** hemen.
- Hoca'da "Hoca göstersin": hatasız park + çıkış, yönergeler ve yapılacaklar satırı.
- Pratik'te üstten görünümde ayna düğmeleri çalışıyor, kabinde aynaya dokunma büyütüyor.
- Telefonda: senin denemen; "oldu" olmadan tamamlandı yazılmaz.
