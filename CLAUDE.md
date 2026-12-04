# CLAUDE.md — direksiyon-antrenoru

Türkiye direksiyon (uygulama) sınavına hazırlayan 2D simülasyon/antrenör. Oyun değil, **sınav antrenörü**.
Ana plan: `docs/yol-haritasi-4.md` · Özellik havuzu: `docs/yol-haritasi-4-ozellik-havuzu.md`

Kullanıcıyla **Türkçe** konuş. Kod tanımlayıcıları (sınıf, metot, değişken) İngilizce; yorumlar Türkçe olabilir.

## Teknoloji
- Unity **6.3 LTS (6000.3.30f1)**, 2D (Universal 2D şablonu, URP), C#
- Hedef: **Android** önce (Unity 6.3 en az Android 7.1 / API 25 destekler; Play Store hedef API'si 35+)
- Editör: VS Code + "Unity" eklentisi (Microsoft) + Unity paketi "Visual Studio Editor" ≥ 2.0.20
- Girdi: Input System paketi (çoklu dokunma: direksiyon + pedallar aynı anda)
- Test: Unity Test Framework (NUnit), Edit Mode testleri
- Unity sürümüne özgü API'lerden emin değilsen tahmin etme: context7 ile 6000.3 belgesine bak.

## Altın kurallar (pazarlıksız)
1. **Koda gömülü metin yok.** Ekranda görünen her yazı dil dosyasında (`Assets/Data/Localization/tr.json`), kodda yalnızca anahtar (`"park.hint.steer_full_right"`). Hata mesajları ve sınav görevlisi cümleleri dahil.
2. **İçerik veridir, kod değil.** Taşıt, manevra, sınav akışı, kurallar, araç bilgisi soruları ve ülke paketi veri dosyalarında (JSON). Yeni manevra/soru eklemek = yeni veri dosyası; kod değişikliği gerekmemeli.
3. **Fizik ve kural mantığı saf C#.** `Ehliyet.Core` derlemesi `UnityEngine`'e referans vermez (`noEngineReferences: true`). Unity tarafı yalnızca girdi okur, Core'u çağırır, sonucu çizer/çalar.
4. **Core'daki her davranış birim testli.** Yeni fizik/kural kodu testsiz birleştirilmez. Hata düzeltirken önce hatayı gösteren testi yaz.
5. **Kendi basit araç modelimiz.** Unity'nin WheelCollider/araç fiziği ya da Rigidbody2D sürüş için kullanılmaz. Çarpışma sorgusu için Physics2D kullanılabilir ama aracı Core hareket ettirir.
6. **Sınav kuralları tek dosyada.** Hata kodları, renk grubu (kırmızı/sarı/mavi) ve eşikler `rules.json`'da. Sınav sistemi değişirse yalnız bu dosya değişir.
7. **Telif/marka:** Gerçek araç markası, MEB logosu, resmî formun birebir kopyası yok. Kriterler kendi cümlelerimizle.
8. **Doğrulanmamış resmî bilgi "doğrulanacak" diye işaretlenir.** `rules.json`'da her kuralın `source` ve `verified` alanı olur.

## Mimari ve klasörler
```
Assets/
  Scripts/
    Core/            Ehliyet.Core.asmdef      — saf C#, UnityEngine yok
      Vehicles/      IVehicle, VehicleDefinition, BicycleModel (Ackermann), Engine, Clutch, Gearbox (Manual/Automatic)
      Maneuvers/     ManeuverDefinition, ManeuverSession, başarı kriterleri
      Exam/          ExamFlow (aşama listesi), ExamRules, ErrorRecord, Scorer
      Localization/  ILocalizer (anahtar → metin), basit JSON tabanlı uygulama
      Data/          JSON → model dönüştürücüler (veri modelleri burada)
    Game/            Ehliyet.Game.asmdef      — Unity tarafı (MonoBehaviour, görsel, ses, titreşim, girdi)
  Tests/
    Core/            Ehliyet.Core.Tests.asmdef — Edit Mode, yalnız Editor platformu, nunit referansı
  Data/              (Resources altında veya TextAsset referansıyla yüklenir)
    Countries/TR/
      country.json        trafik yönü (sağ), direksiyon tarafı (sol), birimler, dil, sınav akışları
      rules.json          hata kodları, renk grubu, eşikler, kaynak, doğrulandı mı
      vehicles/b-manual.json, b-automatic.json
      maneuvers/parallel-park.json, hill-start.json
      exam-flows/b.json   Sınav Günü aşama sırası
      vehicle-knowledge/  araç bilgisi soruları + görsel üzerindeki dokunma alanları
    Localization/tr.json
  Scenes/
docs/                yol haritaları, doğrulama notları
```
- Bağımlılık yönü: `Game → Core`. Core hiçbir şeye (Unity'ye) bağlı değil. Testler `Core`'a bağlı.
- Soyutlamalar baştan: **taşıt** (B şimdi; motosiklet/kamyon sonra aynı arayüzle), **manevra** (sahne düzeni + kriterler + hoca adımları), **sınav akışı** (aşama listesi), **ülke paketi** (akış + manevralar + kurallar + araç bilgisi + dil + trafik yönü + birimler). Şimdilik tek paket: TR.
- Core'da birimler SI: metre, saniye, radyan, m/s. km/sa ve derece yalnız gösterimde.
- Core zamanı dışarıdan alır: `Step(float dt, Inputs inputs)`. `Time.deltaTime` Game tarafında okunur. Rastgelelik gerekirse tohumlu ve dışarıdan verilir (testler belirlenimci olsun).
- JSON ayrıştırma: `com.unity.nuget.newtonsoft-json` paketi (Core asmdef'te `overrideReferences` ile `Newtonsoft.Json.dll`). Android'de `StreamingAssets` yerine TextAsset kullan (doğrudan dosya okuma çalışmaz).

## Fizik modeli (özet, ayrıntı yol haritasında)
- Araç: bisiklet modeli; dingil mesafesi, azami direksiyon açısı, boyutlar taşıt verisinden.
- Motor: rölanti ~800 dev/dk; manuelde yük altında ~500'ün altı → stop.
- Debriyaj: 0 (basılı) → 1 (bırakılmış), kavrama noktası bölgesi; iletilen tork = kavrama × motor torku.
- Otomatik: D'de rölantide sürünme, stop yok; frenden gaza geçişte geri kayma.
- Yokuş: eğim kuvveti geri çeker; geri kayma mesafesi ölçülür (eşik `rules.json`'da).
- Bu sabitlerin hepsi veri dosyasında ayarlanabilir; koda sabit sayı gömme.

## Komutlar
- Testler (Unity kapalıyken, proje kökünde):
  `"<Unity yolu>" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults TestResults-EditMode.xml -logFile -`
  Unity açıkken: Window › General › Test Runner › EditMode › Run All.
- Derleme: File › Build Profiles › Android › Build And Run (telefon USB ile bağlı, USB hata ayıklama açık).
- Claude Code Unity editörünü göremez; sahne/inspector işleri için kullanıcıya adım yaz. (Unity MCP ilk sahne telefonda çalıştıktan sonra eklenecek.)

## Çalışma şekli
- Küçük adımlar: her adımın sonunda Unity'de derlenir, testler geçer, commit atılır.
- `.meta` dosyaları her zaman asset'le birlikte commit edilir; Unity dışında dosya taşırken/silerken `.meta`'yı da taşı/sil.
- `Library/`, `Temp/`, `.csproj`, `.sln` repoya girmez (`.gitignore`).
- Keystore, şifre, API anahtarı repoya girmez.
- Sahne ve prefab dosyalarını (YAML) elle düzenleme; Unity'de yapılacak işi kullanıcıya adım adım yaz.

## Durum
- Gün 1: kurulum, iskelet, Git/GitHub, telefonda boş sahne.
- Sıradaki (Gün 2): paralel park — taşıt/manevra soyutlaması, bisiklet modeli, direksiyon, dubalar, çarpışma.
