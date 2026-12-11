# CLAUDE.md — direksiyon-antrenoru

Türkiye direksiyon (uygulama) sınavına hazırlayan simülasyon/antrenör. Oyun değil, **sınav antrenörü**.
Sahne 3D (Universal 3D, URP); fizik, kural ve çarpışma hesabı Core'da 2D düzlemde.
Arayüz/3D kararı: `docs/devir-notu-ek-arayuz-ve-3d.md` (eski notlarla çelişirse bu geçerli).
Ana plan: `docs/yol-haritasi-4.md` · Özellik havuzu: `docs/yol-haritasi-4-ozellik-havuzu.md`

## Ürün konsepti
- **Açık dünya / açık yol simülasyonu yok.** "Sahneden sahneye atlama": her manevra ayrı, kısa bir sahne (paralel park, yokuş, L park, dar alanda geri dönüş / U dönüşü, ani fren).
- "Sınav Günü" modu bu sahneleri sırayla zincirler (araç bilgisi → kalkış → yokuş → park → U dönüşü → ani fren → sonuç); geçişler sinematik kesme gibi. Akış veri dosyasındaki aşama listesidir.
- Gerçek sınav trafikte ve rota üstündeki uygulama alanlarında yapılıyor. Uygulama metinlerinde "sınavın tamamı" denmez; "manevra alanları ve araç bilgisi provası" denir.
- **İki görünüm, aynı mantık** (projeyi ayıran özellik):
  - **Hoca modu:** üstten ortografik kamera, hayalet rota, doğru açı ipuçları.
  - **Pratik / Sınav modu:** first-person kabin; sol, sağ ve iç ayna (ayrı kameralar, düşük çözünürlüklü RenderTexture). "Omuza bak" düğmesi; "Üstten bak" düğmesi (Sınav modunda kilitli). Gerçek sınavda geri kamera kapalı, park aynalarla yapılıyor.
- Görünüm yalnız Game katmanında değişir; Core hangi kameranın açık olduğunu bilmez.
- Akan trafik sahneleri (yayaya yol verme dahil) v1.1 sonrası; aynı Core ve sahne verisiyle.

## Kullanıcı ve çalışma şekli
- Buğra: tek kişilik indie geliştirici, Windows, Claude Code'da yeni ve öğrenerek ilerliyor.
- Kullanıcıyla **Türkçe** konuş: kısa, önce cevap sonra gerekçe. Unity editöründe yapılacak işi numaralı adımlarla yaz; takılırsa ekran görüntüsü gönderir.
- İddiaları doğrula, abartma; yanlış bir şey söylediysen açıkça düzelt.
- Akış: **Plan modu → kullanıcı onayı → uygulama.** Her adım (ör. "bisiklet modeli") için yeni oturum.
- Hata olunca önce sebebini açıkla, sonra düzelt.
- Telefonda test geçtikten sonra commit + push (kullanıcı ister ya da onaylarsa).
- Model: çoğu iş Sonnet 5.5; mimari, araç fiziği tasarımı ve büyük planlar Opus 5.5 ile (Plan modu).
- Eklentiler/MCP: context7, code-review, code-simplifier, **Unity MCP** (CoplayDev "MCP for Unity" v10.0.0, Unity'de kurulu). Sunucu HTTP: `http://127.0.0.1:8080/mcp`; Claude Code kaydı proje kökündeki `.mcp.json`'da (`UnityMCP`). Unity açık ve sunucu çalışırken Claude Code sahne/inspector işlerini MCP ile yapabilir; sahne/prefab YAML'ı yine elle düzenlenmez.
  - Dikkat: MCP for Unity'nin "Configure" düğmesi kaydı `~/.claude.json`'da `C:/Dev/...` (büyük C) anahtarına yazıyor; VS Code oturumu projeyi `c:/Dev/...` olarak açtığı için o kayıt görünmüyor. Bu yüzden kayıt `.mcp.json`'da tutulur.

Kullanıcıyla **Türkçe** konuş. Kod tanımlayıcıları (sınıf, metot, değişken) İngilizce; yorumlar Türkçe olabilir.

## Teknoloji
- Unity **6.3 LTS (6000.3.30f1)**, **Universal 3D şablonu (URP)**, C#. (Gün 1'de 2D şablonla açılan proje 3D ile yeniden açılır.)
- Görsel: sade şekiller (küp, silindir, düz renkler); kabin/sokak/park halindeki araçlar için ücretsiz düşük poligonlu paketler, **lisansı kontrol edilerek**.
- Hedef: **Android** önce (Unity 6.3 en az Android 7.1 / API 25 destekler — Unity 6.3 belgesi. Play Store'un istediği hedef API 35+ **doğrulanmadı**, yayına yakın kontrol edilecek)
- Editör: VS Code + "Unity" eklentisi (Microsoft) + Unity paketi "Visual Studio Editor" ≥ 2.0.20
- Girdi: Input System paketi (çoklu dokunma: direksiyon + pedallar aynı anda)
- Test: Unity Test Framework (NUnit), Edit Mode testleri
- Unity sürümüne özgü API'lerden emin değilsen tahmin etme: context7 ile 6000.3 belgesine bak.

## Altın kurallar (pazarlıksız)
1. **Koda gömülü metin yok.** Ekranda görünen her yazı dil dosyasında (`Assets/Data/Localization/tr.json`), kodda yalnızca anahtar (`"park.hint.steer_full_right"`). Hata mesajları ve sınav görevlisi cümleleri dahil.
2. **İçerik veridir, kod değil.** Taşıt, manevra, sınav akışı, kurallar, araç bilgisi soruları ve ülke paketi veri dosyalarında (JSON). Yeni manevra/soru eklemek = yeni veri dosyası; kod değişikliği gerekmemeli.
3. **Fizik ve kural mantığı saf C#.** `Ehliyet.Core` derlemesi `UnityEngine`'e referans vermez (`noEngineReferences: true`). Unity tarafı yalnızca girdi okur, Core'u çağırır, sonucu çizer/çalar.
4. **Core'daki her davranış birim testli.** Yeni fizik/kural kodu testsiz birleştirilmez. Hata düzeltirken önce hatayı gösteren testi yaz.
5. **Kendi basit araç modelimiz.** Unity'nin WheelCollider/araç fiziği, Rigidbody, Physics ve Physics2D sürüş ya da çarpışma için kullanılmaz. Çarpışma Core'da kendi geometrimizle: 2D düzlemde OBB/çokgen kesişimi (ayırıcı eksen testi), birim testli. Aracı Core hareket ettirir; Unity yalnız sonucu çizer.
6. **Sınav kuralları tek dosyada.** Hata kodları, renk grubu (kırmızı/sarı/mavi) ve eşikler `rules.json`'da. Sınav sistemi değişirse yalnız bu dosya değişir. Puan ya da ağırlık yok, **hata sayımı** var: 1 kırmızı, 2 sarı (aynı sarının iki kez yapılması dahil) ya da 5 mavi sınavı bitirir. Bu eşikler de koda değil `rules.json`'a yazılır.
7. **Telif/marka:** Gerçek araç markası, MEB logosu, resmî formun birebir kopyası yok. Kriterler kendi cümlelerimizle.
8. **Kamera modları soyut.** Game katmanında ortak bir kamera modu arayüzü (üstten, kabin, ayna kameraları, omuz bakışı). Yeni görünüm eklemek mevcut sürüş kodunu değiştirmemeli. Aynalar düşük çözünürlüklü; performans telefonda ölçülür (bkz. "Performans ve kalibrasyon").
9. **Her sabitin ve resmî bilginin durumu yazılır.** `rules.json`'daki her kural ve taşıt/manevra verisindeki her sabit `source` (kaynak) ve `status` alanı taşır. `status` şu dört değerden biridir:
   - `dogrulandi`: güncel resmî metinde görüldü
   - `eski_metin`: yalnız eski resmî metinde (ör. 2018 kılavuzu) görüldü, güncel metinle karşılaştırılmadı
   - `dogrulanamadi`: resmî olması gerekiyor ama yalnız ikincil kaynakta var ya da hiç bulunamadı
   - `tahmin`: resmî kaynak gerektirmeyen ayar/mühendislik değeri (ör. dingil mesafesi, tork eğrisi); `source` gerekçeyi yazar
   Taşıt verisinde her yaprak sabit: `{ "value": …, "unit": "m", "source": "…", "status": "tahmin" }`; yükleyici birimi SI'ye çevirir.
   Kırmızı hata listesi ve araç bilgisi soruları Ek-4 formu incelenince doldurulacak; o zamana kadar tahminle kural yazma.

## Mimari ve klasörler
```
Assets/
  Scripts/
    Core/            Ehliyet.Core.asmdef      — saf C#, UnityEngine yok
      Common/        Units, PhysicalConstants
      Vehicles/      IVehicle + DriverInputs/VehicleState/VehicleEvents, Car, VehicleDefinition(+Loader/Validator),
                     BicycleModel, SteeringActuator, Engine, Clutch, ManualGearbox/ManualDriveline,
                     AutomaticGearbox/TorqueConverter/AutomaticDriveline, LongitudinalDynamics, IRoadGrade
      Maneuvers/     ManeuverDefinition, ManeuverSession, başarı kriterleri
      Geometry/      Vector2D, OBB, Polygon, çarpışma sorguları (SAT)
      Exam/          ExamFlow (aşama listesi), ExamRules, ErrorRecord, Scorer, bakış kaydı (ayna/omuz)
      Localization/  ILocalizer (anahtar → metin), basit JSON tabanlı uygulama
      Data/          ParamReader (künyeli JSON okuma, JObject), UnitTable (birim → SI), ParamStatus, DataException
    Game/            Ehliyet.Game.asmdef      — Unity tarafı (MonoBehaviour, görsel, ses, titreşim, girdi)
      Cameras/       ICameraMode, TopDownCamera (ortografik), CabinCamera, MirrorCameras, ShoulderLook
      UI/            sürüş ekranı (direksiyon, pedallar, vites, sinyal), menüler
  Tests/
    Core/            Ehliyet.Core.Tests.asmdef — Edit Mode, yalnız Editor platformu, nunit referansı
  Data/              (Resources altında veya TextAsset referansıyla yüklenir)
    Countries/TR/
      country.json        trafik yönü (sağ), direksiyon tarafı (sol), birimler, dil, sınav akışları
      rules.json          hata kodları, renk grubu, eşikler (1 kırmızı / 2 sarı / 5 mavi), source, status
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
- Core düzlem sözleşmesi: (x, y) metre; yön ψ radyan, +x'ten saat yönü tersine pozitif; araç referans noktası arka dingil ortası; direksiyon girdisi +1 = tam sağ. Unity eşlemesi: Core (x, y) → Unity (x, z).
- Core zamanı dışarıdan alır: `IVehicle.Step(float dt, in DriverInputs inputs)`; Core uzun dt'yi kendi içinde alt adımlara böler. `Time.deltaTime` Game tarafında okunur. Rastgelelik gerekirse tohumlu ve dışarıdan verilir (testler belirlenimci olsun).
- JSON ayrıştırma: `com.unity.nuget.newtonsoft-json` paketi (Core asmdef'te `overrideReferences` ile `Newtonsoft.Json.dll`). Android'de `StreamingAssets` yerine TextAsset kullan (doğrudan dosya okuma çalışmaz).

## Arayüz (referans: Design sayfası, 3 ekran, yatay 844×390)
- Ana menü: solda "Sınava hazır ol.", Manuel/Otomatik seçici, Ayarlar, İlerleme; sağda 2×2 kart: Hoca (önerilen), Pratik, Sınav, Sınav Günü (kilitli).
- **Kontrol şeması manevraya göre** (veri: manevra JSON'unda `controls.scheme`); en çok **iki başparmak**. Neden: telefonda denenen tam pedallı düzen karmaşık ve pratik bulunmadı. Her şema arkada gerçek araç modelini sürer (`IDriveAssist`); fizik değişmez.
  - **Park (`creep`)** — otomatik model (`CreepDriveAssist`). Sol alt direksiyon sürgüsü (bırakınca ortalamaz), sağ alt tek "hareket" sürgüsü (yukarı ileri, aşağı geri, en fazla ~5 km/sa). **Parmak kalkınca araç durur** (güvenli ve öğretici; sürgünün kalması kaza gibi hissettirir). Marş, vites, pedallar, el freni gizli; gösterge D/R yeterli.
  - **Yokuş (`hill`)** — manuel model (`HillDriveAssist`), direksiyon ve el freni yok; Hoca yandan, Pratik ve Sınav kabinden. İlk tasarım (tek kaydırıcı, pedal sırası gömülü) yerine pedallar ayrıldı:
    - Sol başparmak **debriyaj** (96 px, kavrama bölgesi geniş boyalı + tutma noktası çizgisi; altta BASILI, üstte BIRAKIK). **Parmak kalkınca yerinde kalır** (yoksa fren düğmesine basacak el kalmaz). Sağ başparmak **gaz** (yaylı, devir ister). İkisi de göreli sürüklenir, yukarı = ilerle.
    - Orta altta **fren aç/kapa** (başta basılı, kırmızı; parmak değince geçer). Zor gelirse sola alınacak.
    - Sıra: fren basılı + debriyajı kavramaya → gaz → freni bırak → debriyajı yavaş bırak. `HillCoach` sıradaki adımı söyler; pedal sırasını sürücü uygular.
    - Üstte ayrı **yönerge şeridi** (sayaç, ipucu, geri kayma, atla); altta **ibreli devir çubuğu** (stop bölgesi, kalkış devri çentiği, debriyaj tork iletince KAVRADI ışığı).
    - Alıştırmada bekleme **10 sn** (kullanıcı kararı 6 Ara; `hill-start.json` → `practiceWaitTime`). Sınav kuralı 30 sn `rules.json`'da durur, Sınav modu onu kullanır ve oradaki "Beklemeyi atla" ilk denemede de çıkar; Hoca ve Pratik'te atla yalnız tekrarda. **Otomatik yokuş şimdilik yok.**
    - **"Hoca göstersin"**: `hill-start-demo.json` komut kaydı (debriyaj/gaz/fren) oynatılır; deneme sayılmaz.
    - **Motor sesi** (yalnız yokuş sahnesi): döngü `EngineLoopSynth` ile açılışta üretilir (hazır kayıt yok); perde devre bağlı, kavramada hafif çökme, stop'ta kesilme. Ayarlar `Assets/Data/Audio/engine-sound.json`.
    - Bilinen sınır: gaz kaydırıcısı yüksekken (0,8 ve üstü; 0,32 ve 0,5'te stop ediyor) debriyajı ani bırakmak stop ettirmez (modelde patinaj yok).
  - **Tam kontrol** (`pedals`: tüm pedallar, vites, marş, el freni) — **ileride**: sınava manuel hazırlanan kullanıcı için gerekli. Kod duruyor, menüler gelince ayar olacak; şimdilik yalnız `SimulationRunner.fullControl`.
- Sürüş ekranının kalanı (ileride): sinyaller/dörtlü, üst orta hız + devir + vites, hoca balonu, sol üst duraklat + manevra adı.
- Stil: koyu lacivert zemin, amber vurgu `#FBBF24`; hata renkleri sınavdaki gibi mavi/sarı/kırmızı.
- Tam kontrolde otomatikte debriyaj ve devir gizli, vites D/N/R/P. Solak ayarında yerleşim aynalanır. Dokunma hedefi en az 44 px. Metinler dil dosyasında.
- Reklam SDK'sı ve üyelik prototipe girmez (talep testinden sonra).

## Fizik modeli (özet, ayrıntı yol haritasında)
- Araç: bisiklet modeli; dingil mesafesi, azami direksiyon açısı, boyutlar taşıt verisinden.
- Motor: rölanti ~800 dev/dk; manuelde yük altında ~500'ün altı → stop.
- Debriyaj: 0 (basılı) → 1 (bırakılmış), kavrama noktası bölgesi; iletilen tork = kavrama × motor torku.
- Otomatik: D'de rölantide sürünme, stop yok; frenden gaza geçişte geri kayma.
- Yokuş: eğim kuvveti geri çeker; geri kayma mesafesi ölçülür (eşik `rules.json`'da). Yokuşta durduktan sonra **30 sn bekleme** var ve bu sırada **el freni kullanmak yasak**; araç pedallarla (manuelde fren/debriyaj, otomatikte fren) tutulur. Süre ve yasak da `rules.json`'da.
- Bu sabitlerin hepsi veri dosyasında ayarlanabilir; koda sabit sayı gömme.

## Performans ve kalibrasyon
Başlangıç bütçesi aşağıda; kesin değerleri Gün 5'te telefonda ölçerek Claude Code ayarlar.
- **Hedef:** orta seviye Android telefonda sabit **30 fps**, `Application.targetFrameRate = 30`.
- **Fizik sabit adımda:** Core 50 Hz sabit adımla çalışır (biriktirici ile, `Step(0.02f, inputs)`), çizimden bağımsız. FPS düşse de sürüş ve puanlama aynı sonucu verir.
- **URP:** mobil profil; gölge kapalı ya da çok hafif, ışık baked, post-processing kapalı.
- **Aynalar:** düşük çözünürlüklü RenderTexture (başlangıç **256×128**), her karede değil **20–30 Hz** yenilenir, kısa far clip; ayna kameralarında gölge ve post-processing kapalı.
- **Sahne:** düşük poligon, ortak materyal, az doku; kabin ve sokak sade.
- **Değerler koda gömülmez:** fps hedefi, ayna çözünürlüğü, yenileme hızı, far clip vb. bir `PerformanceSettings` ScriptableObject'te (ya da veri dosyasında) tutulur.

**Kalibrasyon (Gün 5):**
1. Önce aynasız kabini telefonda çalıştır; fps ve ısınmayı ölç (en az 10 dk sürüş).
2. Aynaları tek tek ekle (sol, sağ, iç); her eklemeden sonra tekrar ölç.
3. Bütçe aşılırsa sırayla düşür: ayna yenileme hızı → ayna çözünürlüğü → çizim mesafesi. Değerleri yalnız `PerformanceSettings`'te değiştir.
4. Sonuçları `docs/performans-notlari.md`'ye yaz: telefon modeli, ayarlar, ortalama/en düşük fps, ısınma, tarih.
5. Mümkünse düşük model bir telefonda da dene (arkadaş/aile telefonu); gerekirse "düşük" kalite profili ekle.

## Komutlar
- Proje klasörü: `C:\Dev\direksiyon-antrenoru` (Windows, OneDrive dışında). Komutlar PowerShell.
- Testler (Unity kapalıyken, proje kökünde):
  `& "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults TestResults-EditMode.xml -logFile -`
  Unity açıkken: Window › General › Test Runner › EditMode › Run All.
- Derleme: File › Build Profiles › Android › Build And Run (telefon USB ile bağlı, USB hata ayıklama açık).
- Batchmode testleri yalnız Unity kapalıyken çalışır; Unity MCP ise Unity açıkken çalışır. Unity açıksa testleri MCP üzerinden ya da kullanıcı Test Runner'dan çalıştırır.
- Kod Claude Code ile VS Code'da, yerelde yazılır. Unity açıkken editöre Unity MCP ile erişilir; MCP bağlı değilse (`claude mcp list`'te UnityMCP ✔ değilse) sahne/inspector işleri için kullanıcıya numaralı adım yaz.

## Çalışma şekli
- Küçük adımlar: her adımın sonunda Unity'de derlenir, testler geçer, commit atılır.
- `.meta` dosyaları her zaman asset'le birlikte commit edilir; Unity dışında dosya taşırken/silerken `.meta`'yı da taşı/sil.
- `Library/`, `Temp/`, `.csproj`, `.sln` repoya girmez (`.gitignore`).
- Keystore, şifre, API anahtarı repoya girmez.
- Sahne ve prefab dosyalarını (YAML) elle düzenleme; Unity'de yapılacak işi kullanıcıya adım adım yaz.

## Durum
- Gün 1 (4 Ara): 2D şablonla proje, VS Code, Git/GitHub, Android ayarları, telefonda ilk derleme tamam.
- Gün 1b: proje **Universal 3D (URP)** ile yeniden açılır (`docs/gun-1-adimlar.md`, Gün 1b bölümü).
- Gün 2 (5 Ara): `Ehliyet.Core` araç fiziği tamam, 121 EditMode testi yeşil. Giriş noktası: `new Car(VehicleDefinitionLoader.Load(json), road)` → her sabit adımda `car.Step(dt, inputs)`, çizim `car.State` ve `car.GetFootprint()`'tan.
  - Veri: `Assets/Data/Countries/TR/vehicles/b-manual.json`, `b-automatic.json` (tüm sabitler `tahmin`).
  - Kalkış tanısı (his ayarı için başlangıç noktası): düzde gazsız kalkış ≥3 s kavrama ister, %35 gazla 1,25 s yeter; %7 yokuşta %50 gaz ya da %35 + ≥3 s kavrama gerekir. Otomatik: düzde ~5 km/sa sürünme, ~%4'ten dik yokuşta gazsız geri kayar.
  - Batchmode test koşusu `ProjectSettings.asset`'teki `preloadedAssets`'ten Input System eylemlerini siliyor: commit'e alma, `git checkout` ile geri al.
- Gün 3 (5 Ara): `ParallelPark` sahnesi (tek build sahnesi), Core çarpışma (OBB/daire) ve `DrivingWorld`, üstten kamera (`ICameraMode`), dokunma kontrolleri, 173 EditMode testi yeşil. Telefonda 30 fps. Kullanıcı tam pedallı düzeni karmaşık ve pratik değil buldu → park sahnesi `creep` şemasına geçti. Telefonda onaylandı: çoklu dokunma ve 30 fps iyi, iki başparmaklık şema rahat.
- Yokuş sahnesi (5 Ara): `HillStart.unity` (%7, `maneuvers/hill-start.json`, kurallar `rules.json`'da, hepsi `eski_metin`), `HillStartSession` (bekleme / geri kaçırma / stop / sonuç), 207 EditMode testi yeşil. Park ve yokuş ortak döngüde: yeni manevra = yeni `ManeuverScene` alt sınıfı + veri. Menü gelene kadar geçici "Park / Yokuş" düğmesi. Telefonda açılıyor, 30 fps; **kaydırıcı hissi henüz telefonda onaylanmadı**.
- **Yokuş arayüzü v2 (5 Ara) — AŞAMA: öneri onaylandı, uygulanıyor.** Sıra (her biri ayrı commit, push yok): 1) Core + testler ✔, 2) arayüz ve sahne ✔, 3) motor sesi (devire bağlı perde, kavramada hafif çökme, stop'ta kesilme; telifsiz basit döngü, ayarlar veride) ✔ (226 test; ses kulakla henüz dinlenmedi), 4) telefonda deneme ← şu an: APK kuruldu, açılıyor, 30 fps, logda hata yok; **parmak hissi, fren düğmesine erişim ve ses için kullanıcı geri bildirimi bekleniyor.** Fren orta altta başlar; zor gelirse sola alınır.
  - Kullanıcı kararları: (1) debriyaj ve gaz ayrı: sol başparmak debriyaj kaydırıcısı (kavrama noktası işaretli, kavrama bölgesi geniş), sağ başparmak gaz; direksiyon yok. (2) Fren aç/kapa düğmesi ortada, başta basılı (kırmızı), dokununca bırakır/basar. (3) Sıra: fren basılı + debriyajı kavramaya getir → gaz → freni bırak → debriyajı yavaş bırak; geri kayma ve stop kuralları aynı. (4) Yönerge ayrı üst şeritte (tabelayla çakışmaz); devir çubuğunda ibre + kavrama noktası işareti. Testler geçecek, ayrı commit.
  - Onaylanan ayrıntılar: parmak kalkınca debriyaj olduğu yerde kalır, gaz sıfıra döner (yoksa fren düğmesine basacak el kalmaz); iki kaydırıcıda yukarı = ilerle (debriyaj altta tam basılı, üstte bırakılmış); devir çubuğunda ~500 altı kırmızı stop bölgesi, kalkış devri çentiği, debriyaj tork iletmeye başlayınca "KAVRADI" ışığı.
  - Teknik not: modelde kavrama pedal 0,70→0,20; %7'de tutma noktası ≈0,62, tutmadan kalkışa yalnız ≈0,62→0,57. "Geniş kavrama bölgesi" için kaydırıcı → pedal eşlemesi doğrusal olmayacak (veri: `hill-start.json`).
  - **Push yok:** kullanıcı söyleyene kadar yerel commit'ler (yokuş 1–6 ve sonrası) push edilmez.
- **Yokuş gerçekçilik turu (5 Ara) — AŞAMA: plan onaylandı ve uygulandı (bkz. gece turu).** Telefonda "gerçeğe yeterince benzemiyor" bulundu.
  - İstenen: (1) debriyaj tam basılıyken araç tırmanmasın, geri kaysın; (2) gazsız kavramada yokuş çıkılamasın; (3) yüksek gazla ani bırakış sarsıntı/patinaj/devir düşüşü ya da stop; (4) ses: devre bağlı perde, yükte devir düşüşü ve titreme, kavrama anı, stopta sarsıntı, marş.
  - Tanı: (1) Core'da ve editörde tam girdi yolunda **tekrarlanamadı** (duran araç 5 sn'de ~7 m geri kayıyor); olası açıklama: hareketteyken basınca momentumla ~3,5 s / ~5 m daha çıkması. Madde kapandı (bkz. gece turu). (2) doğrulandı: rölanti regülatörü (60 Nm) %7'de aracı gazsız çıkarıyor; ~30–32 Nm'de çıkamıyor ama düzde gazsız sürünme de stop'a dönüyor (ayar gerekli). (3) doğrulandı: gaz kaydırıcısı ≥0,8'de ani bırakış stop etmiyor, ~8 m/s² ile fırlıyor (çekiş sınırı yok).
  - Plan (her biri ayrı commit, testli): 1) ekranda tanı satırı + tahrik testleri, 2) rölanti torku ayarı, 3) çekiş sınırı + patinaj + sarsıntı, 4) ses ve sarsıntı efektleri + marş, 5) telefonda deneme. Push yok.
- **Gece turu (5 Ara, Buğra yokken) — AŞAMA: telefon testleri geçti (kullanıcı onayı, 6 Ara); push yok (kullanıcı söyleyene kadar).** Ayrıntı ve tam deneme listesi: `docs/gece-notlari.md`.
  - Yokuş gerçekçiliği (4 commit): rölanti torku 32 Nm (gazsız yokuş çıkılamıyor), çekiş sınırı + patinaj + gövde sarsıntısı, marş/kavrama/stop sesleri.
  - Park başarı kriteri (`ParallelParkSession`, "Bitirdim" düğmesi) ve hata sayacı prototipi (`ErrorLedger`). Hata renkleri `bilinmiyor`/`dogrulanamadi` → yalnız hoca uyarısı; renkli sayaçlar 0 kalır.
  - Hoca gösterimi: `Core/Assist/InputRecording` + `maneuvers/parallel-park-demo.json` (yol `tahmin`, hoca doğrulamadı), park ekranında "Hoca göstersin". Parkta "Baştan" aracı sıfırdan kurar (deterministik oynatma için).
  - 288 EditMode testi yeşil.
  - **2. madde ("basılı debriyajda tırmanma") kapandı:** büyük ihtimalle momentum (kesin doğrulanmadı). Kullanıcı telefonda tekrar görürse ekran kaydıyla yazacak. Debriyaj kaydırıcısının yönü kalıyor (kullanıcı kararı): üst = BIRAKIK, alt = BASILI; çevirme.
  - **Telefon denemesi geçti** (6 Ara): yokuşta gazsız bırakış, ani bırakış patinaj/sesler, park + "Bitirdim" + "Hoca göstersin", üst çubuk ve düğme yerleşimi. Sesler çalışıyor ama yapay bulunuyor (sonraya).
- **6 Ara:** yokuşa "Hoca göstersin" + 10 sn alıştırma beklemesi (commit `c1ae013`). Telefon testi geçti; tanı satırı kaldırıldı.
  - Kullanıcı geri bildirimi: **sesler hâlâ çok yapay**; sonraya bırakıldı (yokuş sesleri iyileştirilecek).
  - **Sıradaki büyük iş:** kabin kamerası + aynalar + telefonda performans ölçümü (önce kısa plan, onay beklenir).
- **Güncel Ek-4 (6 Ara) — AŞAMA: telefon testi geçti (Buğra onayı + adb ile deneme), push edildi.** `rules.json`: park 5a–i ve yokuş 18a–f renkleri `dogrulandi` (liste `docs/ek-4-guncel-hata-listesi.md`; PDF'te RG tarihi yok, MEB sitesinden indirildiği varsayıldı). Renkli sayaçlar açık.
  - Ölçülmeyenler: yokuşta durmadan önceki kontroller (18a ve 18b'nin bu kısmı), park stop (5f), beceri ve tehlike maddeleri. Yokuşta kalkış sinyali, aynalar ve omuz (18b, 18c, 18ç) 8 Ara'dan beri ölçülüyor. Park sinyal/ayna/omuz (5a, 5ğ, 5h, 5ı) 7 Ara'dan beri ölçülüyor. `outside_bay`, `forward_entry`, `early_start`, `handbrake`, `wheelspin` formda yok, hoca uyarısı.
  - 5d: geri giderken gövde köşesi kaldırımın yol tarafı kenarını geçerse (kenar = hiza, yorum). Kaldırım teması (5ç) yalnız tekerden; iz/lastik genişliği `tahmin`.
  - Yokuşta sarı hata denemeyi hemen bitirir (kullanıcı kararı); sayaç denemeye ait.
  - Görsel düzeltme turu (editörde doğrulandı; telefonda ayrıca onaylanmadı; push edildi): park tekerleri Core çarpışma izinde, gövdenin üstünde aynı ölçüde lastik izi; ihlal satırları sol sütunda; sol üstteki temas yazısı kaldırıldı; sayaçlar sağa bağlı, "Baştan"la arası boş. 16:9 ekranda üst çubuk hâlâ sığmaz (hesapla).
  - Tek geri geri kaldırım temasında 5d + 5ç sayılır (Kırmızı 2/1).
- **Kabin + aynalar (6 Ara) — AŞAMA: kod, ölçümler (5 ölçüm geçti) ve telefon denemesi tamam (Buğra "oldu", 6 Ara); push edildi.** Sonuç tablosu `docs/performans-notlari.md`.
  - Tamam: (1) taşıt verisinde `cabin` ölçüleri (hepsi `tahmin`), (2) kabin görünümü + "Üstten bak" (sınav kilidi: `ViewController.topViewLocked`), (3) `PerfProbe` + testler (342 yeşil), (4) ölçüm 1 geçti: 29,9 fps / 10 dk, (5) ayna altyapısı + sol ayna (editörde doğrulandı).
  - Adım 6–8 tamam: üç ayna 20 Hz, "Sol omuz"/"Sağ omuz" (basılı tut, 110°, baş dönünce aynalar gizlenir). Ölçüm 4'te t=300–310'da tek takılma (en kötü 1 sn 26,7), ölçüm 5'te tekrarlanmadı; kalite seviyesi Yüksek kaldı, iç ayna yalnız takılma tekrarlanırsa 10 Hz'e inecek. Kararlar: `docs/gece-notlari.md` (Kabin + aynalar bölümü). 349 test yeşil.
  - **Omuza bak aç/kapa (6 Ara, kullanıcı geri bildirimi):** düğmeler basılı tutma yerine dokun-aç / dokun-kapa (telefonda onaylandı); bakılan yanın düğmesi beyaza döner, öbür yana dokunmak doğrudan geçirir, üstten bakışa geçince öne döner. Eski davranış `CameraSettings.shoulderLookToggle = false` ile döner. 353 test yeşil.
  - Dikkat: ölçüm için `perfLoop` açılınca Unity'nin bellekteki ayar nesnesi diskteki geri almayı görmez; kapatmayı Unity içinden yap, commit öncesi `git diff` ile `perfLoop: 0` doğrula.
  - Telefondaki APK `perfLoop` kapalı sürüm (6 Ara); ölçüm gerekirse `perfLoop` yine Unity içinden açılıp kapatılır.
  - Ölçüm için: `PerformanceSettings.perfLoop` = true ile release APK (commit'leme, derleme sonrası `git restore`), telefon kilidi açık, 10 dk dokunulmaz.
  - Telefonda kullanıcı denedi ve onayladı (6 Ara): kabin yerleşimi, aynalar, omuza bak aç/kapa, düğme konumları. Henüz ayrıca denenmedi: hareket sürgüsüne basılıyken omuz düğmesi kullanımı, görsel düzeltme turu (`b29e264`).
- **Ana menü + modlar (6 Ara) — AŞAMA: tamam ve push edildi (`c3848fb`, 6 Ara); telefon denemesi onaylı (Buğra "oldu"), Sınav yokuşunda "Beklemeyi atla" dahil.** Plan onaylandı (Opus, Plan modu).
  - Ana menü `Scenes/MainMenu.unity` (build'de ilk sahne): mod kartları `Assets/Data/modes.json`'dan, manevra listesi `Countries/TR/country.json`'dan; kart → manevra paneli → sahne; sürüş ekranında "Menü". Seçim `ModeSession` (statik), sahne açılışında `ModeContext` okur; menüsüz açılırsa varsayılan mod (Hoca).
  - Modlar: **Hoca** (üstten açılır, kabine geçilebilir, "Hoca göstersin" + yokuş ipuçları), **Pratik** (kabin, Üstten bak serbest, ipucu yok), **Sınav** (kabin, Üstten bak kilitli, yokuşta 30 sn bekleme ama "Beklemeyi atla" ilk denemede de var (kullanıcı isteği, 6 Ara; `modes.json` → `skipWaitFromStart`), sonuç paneli), **Sınav Günü** (kilitli, "Yakında").
  - Sınav sonucu `ExamVerdict`: manevra tamamlandı ve hata sınırı aşılmadı → GEÇTİ. "Tamamlandı" yorumu bize ait (park: Bitirdim, yokuş: kalkış); hoca uyarıları sonucu etkilemez. Hata sınırı aşılınca panel hemen açılır.
  - Kapsam dışı: Manuel/Otomatik seçici (tam kontrolle), Ayarlar ve İlerleme (pasif), Sınav Günü zinciri, Android geri tuşu (menüde Escape bakılıyor; Android'de geri tuşunun Escape'e eşlendiği **doğrulanmadı**, sürüş ekranında geri tuşu bağlanmadı).
  - Park'ta "Üstten bak": Hoca üstten açılır (düğme "Kabine geç"), Pratik kabinle açılır (düğme "Üstten bak"), Sınav'da "Üstten bak kilitli" ve tıklanamaz; editörde son kodla doğrulandı.
  - Sinyal + bakış kaydı planı yapıldı ve 1–4. adımları uygulandı (aşağıdaki madde).
  - Açık kalanlar: hareket sürgüsü basılıyken omuz düğmesi ve görsel düzeltme turu (`b29e264`) telefonda ayrıca denenmedi; 16:9'da üst çubuk sığmaz; yokuş sesleri yapay; Android geri tuşu doğrulanmadı.
  - 398 EditMode testi yeşil. Ayrıntılı kararlar: `docs/gece-notlari.md` (Ana menü + modlar bölümü).
- **Sinyal + bakış kaydı (7 Ara) — AŞAMA: planın 1–5. adımları tamam; telefon denemesi geçti (Buğra "oldu", 7 Ara); push edildi.** Plan: `docs/plan-sinyal-bakis.md`. Park 5a, 5ğ, 5h, 5ı artık ölçülüyor.
  - Core: `TurnSignal` (direksiyon ortaya dönünce kapanır), `ObservationLog`, `ObservationCheck`; `ParallelParkSession` aşamaları `Parking → Exiting → Done`. Eşik ve yorumlar veride (`tahmin`): taşıt `signal`, `parallel-park.json` → `checks`, `exit` (0,10 m pay, 1,0 m ileri).
  - Arayüz: üst köşelerde sinyal düğmeleri (yanıp sönme + tık), kabinde aynaya dokunma (1,5× büyür), çıkışta üstten görünümde ayna ve omuz düğmeleri, çıkış yönergesi; Hoca'da ipucu ve kontrol listesi.
  - Park "Hoca göstersin" baştan sona: sağ sinyal, park, bitirdim, sol sinyal, aynalar, sol omuz, sola çıkış; hata kodu üretmez. Çıkış yolu `tahmin`.
  - **Kullanıcı kararı (7 Ara):** çıkışta sıkışma davranışı böyle kalsın; telefonda sorun çıkarsa ele alınır.
  - 471 EditMode testi yeşil.
  - Sıradaki (onayla): küçük temizlik turu.
- **Yokuşta kabin + kalkış kontrolleri (8 Ara) — AŞAMA: kod, editör doğrulaması ve APK tamam; APK telefona yüklenmedi (kablo yok), telefon denemesi bekliyor (9 Ara: Buğra sıradaki aşamaya yüklemeden geçmeyi seçti; deneme kablo bulununca, onay yok); push edildi (11 Ara).** Ayrıntı ve deneme listesi: `docs/gece-notlari.md` (5. madde ve son bölüm).
  - Core: `HillStartSession` kontrolleri bekleme bittikten sonraki ilk 20 cm'de bir kez değerlendirir (`hill-start.json` → `checks`, `tahmin`); `HillCoach` önce eksik kontrolleri ister, kalkış adımları "n/5" numaralı.
  - Game: `HillStart` sahnesinde kabin, 3 ayna, omuz, sinyal; görünüm düğmesinin adı sahneden (`OutsideViewKey`); kontrol listesi ortak (`ChecklistFormat`); yokuşta iki şeritli yol, kaldırım ve direkler (`scenery`).
  - Kabin arayüzü 11 Ara'dan beri ortak prefab (aşağıda "Temizlik turu").
  - 504 EditMode testi yeşil.
- **Ani fren (9 Ara) — AŞAMA: Core, veri, sahne ve mod entegrasyonu tamam (4 commit, `019bec1`…`cdde5d0`); editörde doğrulandı; telefonda denenmedi (kablo yok, onay yok); push edildi (11 Ara).** Ayrıntı ve açık noktalar: `docs/gece-notlari.md` (Ani fren bölümü).
  - Sahne `EmergencyStop.unity` (build'de, menüde "Ani Fren"), manevra `maneuvers/emergency-stop.json`, demo `emergency-stop-demo.json`. Kontrol: tek parmak gaz sürgüsü + alt solda geniş "FREN" (direksiyon yok), otomatik araç (`EmergencyDriveAssist`, hedef hız PI). Üstten kamera aracı izler (`FollowTopCameraMode`).
  - Core: `EmergencyStopSession` (Approach → Signaled → Stopped → Passed/Failed), "DUR!" tohumlu rastgele mesafede (15–60 m, `tahmin`), kural kaynağı Ek-4 m.19 (30 km/sa çıkış hızı `dogrulandi`; durduramama kırmızı, stop sarı, sinyal + ayna kırmızı, omuz sarı). Durduktan sonra kontroller kalkışta (araç 20 cm ilerleyince) bir kez değerlendirilir: bu zamanlama **yorum**.
  - `maxStopDistance` 20 m: frene basıştan itibaren, değer başka sınıflardan ödünç, `dogrulanamadi`. Tepki süresi ve durma mesafesi yalnız bilgi (puana girmez).
  - Bilinen sınırlar: başarısızlıktan sonra araç "Baştan"a kadar yolun sonuna yuvarlanır; bu sahnede motor sesi yok; otomatik araçta stop oluşmaz; 16:9 yerleşim ve telefon hissi denenmedi.
  - 545 EditMode testi yeşil. Yokuş ve park sahneleri paylaşılan kod değişikliğinden sonra play modda hatasız açılıyor (konsolda yalnız Unity iç `JobTempAlloc` iletileri, `EditorApplication.Step` kaynaklı).
- **Temizlik turu (11 Ara) — AŞAMA: 4 adım tamam, editörde doğrulandı; telefon denemesi bekliyor (onay yok); push yok.** Ayrıntı: `docs/gece-notlari.md` (Temizlik turu bölümü).
  - Ani frende başarısız denemeden sonra araç durur. Android geri tuşu: sahnede menü, menüde çıkış onayı (`BackKey`; telefonda `adb` geri tuşuyla doğrulandı, elle geri hareketi denenmedi). `Keyboard.current` yoklaması kullanma: Android'de birden çok klavye var, ilk basış kaçıyor.
  - Arayüz güvenli alana ölçeklenir (`SafeAreaCanvasScaler`): her ekranda en az 844×390 mantıksal birim; 16:9'da taşma yok, yaklaşık %18 küçük.
  - Kabin arayüzü iki ortak prefab: `Assets/Prefabs/UI/CabinMirrors` ve `CabinControls`. Yerleşim değişikliği prefab'da yapılırsa üç sahneye geçer; Park'ın kendi konumları override.
  - 555 EditMode testi yeşil.
- Hafta 1 planı:
  - Gün 2: Core — bisiklet modeli, motor, debriyaj, vites kutusu, birim testleri (Opus, Plan modu)
  - Gün 3: Sade şekillerle üstten görünüm, araç hareketi, dubalar, OBB çarpışma
  - Gün 4: Kontroller — direksiyon, pedallar, vites, sinyal (çoklu dokunma)
  - Gün 5: Paralel park puanlaması + kabin kamerası ve aynalar + telefonda performans testi
  - Gün 6–7: Ses, "his" ayarı, video çekimi (talep testi)
