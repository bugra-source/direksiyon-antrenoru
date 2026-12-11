# Gece notları (5 Ara) — Buğra yokken yapılanlar

Push yok, dosya silinmedi, `reset --hard` / `clean` kullanılmadı. Telefona dokunulmadı.

## 1) Yokuş gerçekçiliği — bitti, telefonda denenmedi

**Yapılan** (4 commit):
- Tanı satırı (geçici): "Debriyaj pedalı %… basılı · kavrama %… · araç …". Kaldırılacaksa `HillHud.diagnosticText` boş bırakılır.
- Rölanti torku 60 → 32 Nm: %7'de gazsız hiçbir bırakış hızında çıkılamıyor (en fazla ~15 cm kıpırtı). Düzde gazsız sürünme yalnız ≥10 sn'lik çok yavaş bırakışta.
- Çekiş sınırı ve patinaj: gaz kaydırıcısı ~0,5 ve üstünde ani bırakış patinaj + devir düşüşü yapıyor, hızlanma ~3,5–4,6 m/s² ile sınırlı (önce ~8). 0,32 ve altında stop ediyor. Gövde ve kamera sallanıyor, "tekerlek patinaj yaptı" uyarısı çıkıyor (sınav hatası değil).
- Ses: marş (0,8 sn, motor ondan sonra çalışıyor), kavrama vuruşu, yükte ses titremesi, boğulurken perde dalgalanması, stop sesi + gövde sarsıntısı.

**Davranış değişikliği:** gaz 0,5'te ani bırakış eskiden stop ediyordu, artık patinaj yapıp toparlıyor.

**Tahmin olanlar:** rölanti torku 32 Nm; lastik tutunması 1,0 / 0,8, ön dingil payı 0,55, teker eylemsizliği 2 kg·m² (`b-manual.json`); tüm ses ayarları (`engine-sound.json`); marş süresi (`hill-start.json`); sallanma genlikleri (`SimulationRunner` inspector, `CameraSettings.sideShakePerRadian`).

**Doğrulanmayanlar:** sesler hiç kulakla dinlenmedi; `AudioSource.Stop()`'un çalan tek seferlik sesi de kestiği belgeden doğrulanamadı (context7 erişilemedi).

**Telefonda dene:**
1. Açılışta ve stoptan sonra "Baştan"da marş sesi, ardından motor.
2. Fren bırakık, gaz yok, debriyajı yavaşça en üste çek: araç yokuşu çıkmamalı, titreyip stop etmeli.
3. Gaz yüksekken debriyajı bir anda en üste at: patinaj uyarısı, sallanma, devir düşüşü.
4. Az gazla ani bırak: stop sesi ve sarsıntı.
5. Kavrama anında vuruş sesi duyuluyor mu, rahatsız ediyor mu; titreme abartılı mı.
6. Normal kalkış hâlâ rahat mı (32 Nm stop'u kolaylaştırdı mı).

## 2) Sorun 1 (basılı debriyajda tırmanma) — kapandı

**Karar (Buğra, 5 Ara):** büyük ihtimalle momentumdu; kaydırıcı yönü değişmeyecek. Telefonda tekrar görülürse ekran kaydı alınacak. Aşağısı gece yazılan nottur.

Döndüğünde konuşulacak. Bilgi: anlattığın sıra yeniden üretildi; kaydırıcının **üstü BIRAKIK, altı BASILI**. En üste çekince debriyaj bırakılmış oluyor ve araç gazsız kalkıyordu (madde 1'de düzeldi). Yön kafa karıştırıyorsa ters çevirmek ayrı bir karar; **yönü değiştirmedim.**

## 3) Park başarı kriteri — bitti, telefonda denenmedi

**Yapılan:** Core'da `ParallelParkSession` (testli), park ekranında "Giriş denemesi / İçeride hamle / Kaldırıma cm" satırı, hoca uyarıları, alandayken ve dururken çıkan **"Bitirdim"** düğmesi.

**Kriterler** (`rules.json` → `parallelPark`): 1,5× boy ve +50 cm en (manevra verisinde), kaldırıma ≤50 cm, alanda en fazla 2 hamle, giriş + 1 tekrar, kaldırım/dubaya değmeden, geri geri giriş, araç tamamen alanda.

**Hata renkleri:** hepsi `"color": "bilinmiyor"`, `"status": "dogrulanamadi"` → yalnız hoca uyarısı, sınav hatası sayılmıyor. Ek-4 okununca yalnız `color` ve `status` değiştirilecek.

**Kararlarım (itirazın varsa söyle):**
- "Hamle" = tek yönde hareket. Aynı yönde dur-devam yeni hamle değil (parmak kalkınca araç durduğu için sayılsaydı haksız olurdu). 5 cm'den kısa kıpırtı sayılmaz (tahmin).
- "Alana girdi" = gövde merkezi alanın içinde. "Giriş denemesi" = alan dışından başlayıp alana taşan her geri hamle; yan yana geri gitmek sayılmaz. Resmî metin bu ayrıntıyı tanımlamıyor.
- Sonuç otomatik değil, "Bitirdim" ile ölçülüyor: otomatik olsaydı düzeltme yapacakken deneme kapanabilirdi.
- İhlal denemeyi bitirmiyor; uyarı yazılıp devam ediliyor.
- "Araç tamamen alanda" resmî ifade olarak görülmedi (`dogrulanamadi`).
- Dörtlü/sinyal kuralı yok: sinyal arayüzü henüz yok.

**Telefonda dene:** normal bir park yap ve "Bitirdim"e bas; bir dubaya değ; 3 kez ileri-geri yap; sayaç satırı ve uyarılar okunuyor mu, araçla çakışıyor mu.

## 4) Hata sayacı (prototip) — bitti, telefonda denenmedi

**Yapılan:** üstte "Mavi 0/5 · Sarı 0/2 · Kırmızı 0/1" ve altında "Hoca uyarısı: N" (iki sahnede de). Core'da `ErrorLedger` (testli). Sınırlar `rules.json` → `limits` (`dogrulandi`, md. 28/3-ç).

**Bilmen gereken:** renk grupları doğrulanmadığı için **renkli sayaçlar şu an hep 0 kalır**; canlı değişen yalnız hoca uyarısı sayısıdır. Ekranda nasıl göründüğünü denemek istersen `rules.json`'da bir kodun `color` alanını `sari` ve `status` alanını `dogrulandi` yapman yeter (geçici; commit'leme). Tahminle renk atamadım.

Sayaç denemeye (tek girişime) ait; "Baştan" sıfırlar. Sınav Günü'nde sahneler arası birikme henüz yok. Sınır aşılsa da sürüş durdurulmaz, yalnız "Sınav biterdi!" yazar.

**Telefonda dene:** yokuşta stop ettir ve patinaj yaptır, parkta dubaya iki kez değ: sayı artıyor mu; üst çubuk telefonda sıkışıyor/çakışıyor mu (en riskli yer: "Baştan" ile "Park'a geç" arası).

## 5) Hoca gösterimi (kayıt/oynatma) — bitti, telefonda denenmedi

**Yapılan:**
- Core `Assist/InputRecording.cs`: girdileri parça parça kaydeden `InputRecorder`, JSON'a yazan/okuyan `InputRecording`, sabit adımla oynatan `InputPlayback`. Kayıt yalnız komutları tutar (direksiyon, hareket, adım sayısı); sonuç Core deterministik olduğu için aynı çıkar. Testler: kayıt → JSON → oynatma birebir aynı konum; ideal gösterim dubaya/kaldırıma değmeden, tek girişte park ediyor.
- Park ekranında **"Hoca göstersin"** düğmesi: aracı başa alır, kaydı oynatır, sürgüler gösterimi izler, her adımın yönergesi üstte yazar, sonda sonuç ölçülür. "Baştan" gösterimi keser. Gösterim sırasında parmak girdisi yok sayılır.
- Gösterim verisi: `maneuvers/parallel-park-demo.json`.
- Editörde iki kez oynatıldı (biri araç hareketliyken, direksiyon kırıkken başlatıldı): ikisinde de aynı son konum, temas yok, "Doğru park ettin!", kaldırıma 28 cm.

**Davranış değişikliği:** parkta "Baştan" artık aracı sıfırdan kuruyor (motor, vites, direksiyon açısı da sıfırlanıyor). Eskiden yalnız konum sıfırlanıyordu; kayıt ve oynatmanın aynı sonucu vermesi buna bağlı. Yokuş değişmedi.

**Tahmin olanlar / bilmen gerekenler:**
- Gösterimdeki sürüş yolunu **ben bilgisayarda arayarak buldum**: 1 m düz geri → tam sağ kır → geri → düzelt → ~1,9 m düz geri → tam sola kır → geri. Direksiyon hocasının öğrettiği referans noktalı teknik **değil**, doğrulanmadı (`tahmin`). Dubaya en yakın pay ~8 cm.
- Referans noktası ("arka cam şu dubayla hizalanınca…") yönergesi yok; yalnız "ne yap" yazıyor.
- Taşıt verisi, alan ölçüsü ya da sürünme hızı değişirse gösterim bozulabilir; `ParkDemo_ParksCorrectly…` testi bunu yakalar, kayıt yeniden üretilmeli.
- Kendi sürüşünü kaydetmek için: `SimulationRunner` → "Save Recordings" kutusu (kapalı). Açıkken her "Baştan"da `Application.persistentDataPath` altına yeni `kayit-*.json` yazılır. İyi bir park yaparsan bu kayıt (yönerge anahtarları eklenerek) gösterimin yerine konabilir. Telefonda dosya yazımı denenmedi.

**Telefonda dene:**
1. "Hoca göstersin": araç düzgün park ediyor mu, yönergeler okunacak kadar ekranda kalıyor mu (her duruşta 2 sn).
2. Düğme sağdaki hareket sürgüsüne ya da "Bitirdim"e çok yakın mı.
3. Gösterimin yolu sana mantıklı/öğretici geliyor mu; gerçek derste öğrendiğinden farkı ne.
4. Gösterim sırasında "Baştan" kesiyor mu.

---

# Kabin + aynalar oturumu (6 Ara) — alınan kararlar

Kullanıcı onayıyla ilerlendi; push bu oturumun sonunda, eşikler geçince yapıldı. Plan: `C:\Users\bugra\.claude\plans\` altındaki 9 adımlık plan. Ölçüm sonuçları: `docs/performans-notlari.md`.

## Kullanıcının verdiği kararlar
- **Omuza bak:** iki düğme (Sol omuz / Sağ omuz), basılı tut, baş ~110°; bırakınca öne döner.
- **Görünüm:** park sahnesi kabinle açılır; "Üstten bak" aç/kapa; sınav kilidi şimdilik inspector kutusu (`ViewController.topViewLocked`).
- **Ayna yeri:** iç ayna üst ortada, sol ayna sol altta (direksiyon sürgüsünün üstünde), sağ ayna sağ altta (hareket sürgüsünün solunda); kabinde hata satırları iç aynanın altında.
- **Takılma kuralı:** ölçüm 4'teki tek takılma (t=300–310) için "devam et, sonraki ölçümlerde izle, tekrarlanırsa iç aynayı 10 Hz'e indir". Ölçüm 5'te tekrarlanmadı → iç ayna 20 Hz'de kaldı.
- **Silme:** `Assets/_Recovery/` (Unity çökme kurtarma sahnesi), ParallelPark.unity'de git farkı olmadığı doğrulanınca silindi.

## Benim kararlarım (itirazın varsa söyle)
- **Göz ve ayna ölçüleri** hepsi `tahmin` (`b-*.json` → `cabin`): göz arka dingilden 1,10 m ileride, 0,37 m solda, 1,15 m yüksekte; yan aynalar 1,85 m ileride ±0,98 m, 1,00 m yüksekte; iç ayna 1,55 m ileride, 1,30 m yüksekte. Aynaların açıları ve görüş açıları (sol 26°, sağ 30°, iç 40°) telefonda ayarlanacak.
- **Kamera görüş açısı** yatayda sabit (95°), dikeyi ekran oranından hesaplanır; bakış 8° aşağı.
- **Dış gövde / kabin katmanları:** `OwnCarExterior` ve `CabinInterior`. Kabin kamerası ve iç ayna dış gövdeyi görmez; üstten kamera kabin içini görmez. Yan aynalar dış gövdeyi görür (kendi aracının yanı).
- **Kapalı ayna maliyeti:** kapalı aynanın kamerası ve dokusu hiç oluşturulmaz; açık ama görünmeyen aynalar (üstten bakış, omuza bakış) çizilmez.
- **Çizim yöntemi:** `RenderPipeline.SubmitRenderRequest` + `SingleCameraRequest` (URP 6000.3'te `unity_reflect` ile doğrulandı), yedeğe gerek kalmadı. Ayna zamanlayıcısı: her ayna en çok 20 Hz, karede en çok 2.
- **Zamanlayıcı adaletsizliği:** testte yakalandı (kapasite yetmeyince eşitlikte hep ilk ayna seçiliyordu); öncelik "en uzun süredir çizilmeyen" olarak düzeltildi.
- **Kalite seviyesi** Yüksek'te bırakıldı (bkz. performans notları).
- **Omuza bak aç/kapa (kullanıcı isteği, sonradan):** "basılı tut" yerine dokun-aç / dokun-kapa (kullanıcı "kelebek (yan) aynalara bakmak için basılı tut yerine aç/kapa daha iyi" dedi; ben bunu omuz düğmeleri olarak yorumladım, yanlışsa söylenecek). Aktif düğme beyaz; öbür yana dokunmak doğrudan geçirir; görünüm değişince öne bakılır. Basılı tutma `shoulderLookToggle = false` ile duruyor.
- **Baş dönünce aynalar gizlenir** (15° üstünde); `GlanceStarted/GlanceEnded` olayı bırakıldı, bakış kaydı henüz yok.
- **Düğme yerleşimi:** "Sol omuz · Üstten bak · Sağ omuz" alt sırada, "Bitirdim / Hoca göstersin"in üstünde. Telefonda elle denenmedi.

## Dikkat edilecekler / olan kazalar
- **Ayar nesnesi önbelleği:** `PerformanceSettings.perfLoop` ölçüm için geçici açılıyor. Diskteki dosyayı `git restore` ile geri almak Unity'nin bellekteki kopyasını değiştirmiyor; sonraki bir `SaveAssets` onu tekrar `true` yazabilir. Ölçüm sonrası değeri **Unity içinden** `false` yapıp kaydetmek gerekiyor; her commit öncesi `git diff` ile `perfLoop: 0` doğrulandı.
- **Sahne kazası:** bir oynatma sonrası `ParallelPark.unity` içindeki gizli düğme satırının çalışma zamanı konumları dosyaya yazılmıştı; `git restore` ile geri alındı, sahne temiz yüklendi.
- **Ölçüm 2'de logcat arabelleği** ilk 5 dakikayı kaybetti; betik sürekli dosyaya yazacak şekilde düzeltildi (ölçüm 3–5 eksiksiz).
- **Telefon denemesi (sonradan güncellendi):** kullanıcı `perfLoop` kapalı APK'yı denedi ve "oldu" dedi (6 Ara): kabin yerleşimi, aynalar, omuza bak aç/kapa, düğme konumları. Telefona yüklü APK artık ölçüm derlemesi değil.
- **Sebebi bilinmeyenler:** ölçüm 4'teki takılma.
- **Test:** 349 EditMode testi yeşil (Core 331 + Game 18).

---

# Ana menü + modlar oturumu (6 Ara) — alınan kararlar

Plan Opus ile (Plan modu) çıkarıldı ve onaylandı; uygulama Sonnet ile. Push yok.

## Kullanıcının verdiği kararlar
- **Manuel/Otomatik seçici şimdi yok** (tam kontrol menüsüyle gelecek; bugün park hep otomatik, yokuş hep manuel).
- **"Hoca göstersin" ve yokuş ipuçları yalnız Hoca modunda.** Pratik ve Sınav'da yalnız hata uyarıları.
- **Hoca'da park üstten açılır, kabine geçilebilir;** Pratik kabinle açılır (Üstten bak serbest); Sınav kabinle açılır (Üstten bak kilitli).
- **Sınavda sonuç paneli:** GEÇTİ / KALDI, renkli hata listesi, "Tekrar", "Menü".
- Rutin işlerde (gürültü dosyası geri alma, test, derleme) onay sorulmayacak (hafızaya yazıldı).

## Benim kararlarım (itirazın varsa söyle)
- **GEÇTİ tanımı:** manevra tamamlandı ve 1 kırmızı / 2 sarı / 5 mavi sınırı aşılmadı. "Tamamlandı" resmî metinde ayrıca tanımlı değil: park = "Bitirdim" (yalnız alandayken ve dururken basılabiliyor), yokuş = kalkış başarılı. Hoca uyarıları (rengi doğrulanmamış kodlar) sonucu etkilemez.
- **Sınır aşılınca panel hemen açılır** (park'ta dubaya değince "Bitirdim" beklenmez), çünkü sınav o noktada biter. Sürüş yine durdurulmuyor.
- **Neden metinleri:** `LimitExceeded` ("Hata sınırı aşıldı.") hata varsa öncelikli; hata yoksa ve manevra bitmediyse `NotCompleted` ("Manevra tamamlanamadı.").
- **Sınav'da 30 sn bekleme atlanabilir (kullanıcı isteği, sonradan):** "Beklemeyi atla" Sınav modunda ilk denemede de çıkar (menüden her giriş yeni deneme olduğu için aksi halde her seferinde 30 sn beklenirdi). Hoca ve Pratik'te atla yalnız tekrarda (eski kural). Bedeli: gerçek sınavdaki 30 sn kuralının provası kullanıcıya bağlı. Veri: `modes.json` → `skipWaitFromStart` (yalnız `allowSkipWait` açıksa geçerli).
- **Sınav yokuşunda erken kalkış** (30 sn dolmadan) hoca uyarısı olarak satırda gri görünür ama denemeyi bitirir → KALDI, "Manevra tamamlanamadı". (Mevcut davranış; editörde hoca kaydının 11 sn'lik beklemesi bu yüzden Sınav'da KALDI verdi. Sınav'da hoca gösterimi zaten kapalı.)
- **`modes.json` künyesiz:** yalnız ürün ayarı (açık/kapalı) taşıyor, resmî bilgi ya da sayısal sabit yok; `source/status` altın kural 9'a göre gerekmiyor. Yeni mod = yeni satır.
- **Yükleyici doğrulamaları:** tekil id, tam bir varsayılan (kilitli olamaz), en fazla bir "önerilen", kilitli üstten bakış yalnız kabinle birlikte.
- **`ModeSession` statik;** oyun başlarken sıfırlanır (editörde Domain Reload kapalı olsa da eski seçim kalmasın). Menüye dönünce de temizlenir.
- **Menü kartlarının ızgarası** hücre boyunu alana göre hesaplar (dar ekranda sığsın); rozet ("Önerilen" / "Yakında") adın üstünde, çakışmasın.
- **`SceneSwitchButton` silindi** (yerine `MenuButton`); `nav.park` / `nav.hill` metinleri kaldırıldı.
- **`Assets/_Recovery/`** `.gitignore`'a eklendi (Unity çökme kurtarma sahnesi); klasörü silmedim.
- **Android geri tuşu:** menüde Escape (Input System) açık manevra panelini kapatır; Android'de geri tuşunun Escape'e eşlendiği doğrulanmadı. Sürüş ekranında geri tuşu bağlı değil.

## Dikkat edilecekler
- Sonuç paneli bileşeni, kendi gizlediği nesnenin üzerinde olursa bir daha çalışmaz (ilk denemede yaptığım hata, düzeltildi): bileşen ayrı, hep aktif `ExamResult` nesnesinde.
- Unity MCP sunucusu Unity yeniden açılınca kendiliğinden başlamıyor (hafızada).
- Unity'ye bağlanamadığım sırada Core kodunu `dotnet` ile dışarıda derleyip 362 Core testini koşturdum; sonra Unity'de 384 test yeşil çıktı.
- Telefon denemesi (sonradan güncellendi): kullanıcı menü, mod geçişleri ve sonuç panelini denedi, "oldu" dedi (6 Ara).

---

# Sinyal + bakış kaydı (7 Ara) — alınan kararlar ve sabaha kalanlar

Plan: `docs/plan-sinyal-bakis.md`. Kapsam yalnız adım 1–4 (hoca gösterimi ve APK yok, push yok).

## Çıkışta sıkışma — KARAR (Buğra, 7 Ara): böyle kalsın
Telefonda sorun çıkarsa sonra ele alınacak. Aşağısı karar öncesi yazılan nottur.

**Şu anki davranış (hiçbir sınır eklemedim):**
- Araç fiziksel olarak sıkışmaz: temas yalnız algılanır, aracı durdurmaz.
- "Sıkışma" = kullanıcının alandan dokunmadan çıkamaması ya da ne yapacağını bilememesi. Çıkışta geri-ileri hamle sayısı ve süre sınırsız; "içeride 2 hamle" kuralı çıkışta sayılmaz (formda çıkış için hamle sınırı görmedim).
- Dubaya/kaldırıma dokunmak çıkışta da sayılır (kırmızı); Sınav'da panel hemen açılır ve deneme biter.
- Çıkış bitmezse (ör. geri geri alandan çıkılırsa) deneme açık kalır, "Alandan çık" yazısı durur; "Baştan" ile yeniden başlanır.

**Seçenekler:**
1. Böyle kalsın (önerim: telefonda gerçekten sorun çıkıyor mu görelim).
2. Hoca modunda N saniye sonra ipucu ("Biraz geri gel, sonra sola kır"). Kural değişmez.
3. "Vazgeç" düğmesi: deneme "tamamlanamadı" diye biter (Sınav'da KALDI).
4. Çıkışta hamle sınırı. Resmî karşılığı yok; eklenirse yalnız hoca uyarısı olmalı.

**İlgili açık nokta:** direksiyonu hiç kırmadan dümdüz ileri giden araç da alandan (dubaların arasından) çıkıp "bitti" sayılıyor. Gerçekte sola, trafiğe çıkılır; ayrıca kontrol edilmiyor.

## Benim kararlarım (itirazın varsa söyle)
- **"Done" eşikleri:** gövde alan sınırının 0,10 m dışında **ve** "Bitirdim"den beri net 1,0 m ileri (`parallel-park.json` → `exit`, `tahmin`).
- **Bakış "beri" sorgusu** zamanla değil kayıt sırasıyla (yer imi): aynı adımda yapılan bakışın önce/sonra olduğu karışmasın.
- **Geri giderken kaldırım hizası (5d)** çıkıştaki geri hamlede de geçerli (planda yalnız temas yazıyordu).
- **Sinyal kapanma:** kol, teker sinyal yönüne 8° kırılınca kurulur, 2°'ye dönünce (ya da öbür yana geçince) kapanır; park sırasında direksiyon ortadan geçince kapandığı gerçek sürüş testiyle doğrulandı.
- **Eski park testleri** "Bitirdim = bitti" varsayıyordu; çıkış aşamasına göre güncellendi (plan böyle).

## Bilmen gereken
- **Sinyal verip geri gitmeden önce direksiyonu sağa kırıp geri ortalarsan** sinyal kapanır (gerçek araç gibi) ve 5a yazılır.

## Adım 3–4 kararları (arayüz)
- **Sinyal düğmeleri üst köşelerde** (sol: hız yazısının altı, sağ: "Baştan"ın altı). Plandaki aday yer (direksiyon panelinin köşeleri) 44 px dokunma hedefine sığmıyordu; direksiyonun üstü de üstten görünümde park alanını kapatıyordu. Bunun için motor mesajı sağa, park uyarı sütunu aşağı kaydı.
- **Üstten görünümde "Sol / İç / Sağ ayna" düğmeleri yalnız çıkış aşamasında** (bakışın sayıldığı tek an). Omuz düğmeleri de çıkışta üstten görünümde çıkıyor, yoksa Hoca modunda 5ı yapılamazdı. Park sırasında üstten görünümde bu düğmeler yok.
- **"Hoca göstersin" çıkış aşamasında gizli** (o sıra ayna düğmelerinin).
- **Aynaya dokunma** 1,5× büyütür, 1 sn (`CameraSettings`).
- **Gösterim oynarken** sinyal, ayna ve omuz girdileri sayılmaz.

## Editörde doğrulananlar (Sınav modu)
Hepsi doğru → GEÇTİ · sinyalsiz geri → hemen KALDI · omuz unutuldu → 1 sarı, GEÇTİ · çıkış sinyali yok → KALDI · aynalar yok → KALDI. Hoca modunda ipucu, kontrol listesi, çıkış (sola tam kırıp ileri; temassız) ve "Doğru park ettin ve alandan çıktın!". Yokuş sahnesi hatasız açılıyor.

## Doğrulanmayanlar
- **Telefonda hiçbiri denenmedi** (APK yok).
- **Tık sesi kulakla dinlenmedi.**
- Aynaya dokunma, sürgülere yakın olduğu için yanlışlıkla tetiklenebilir; telefonda bakılmalı.

## Adım 5: hoca gösterimi (7 Ara)
**Gösterim sırası:** sağ sinyal → geri park (eski yol) → bitirdim → sol sinyal → sol ayna → iç ayna → sol omuz → tam sola kırıp ileri → tam sağa kırıp ileri → direksiyonu düzelt. Yaklaşık 50 sn.

**Çıkış yolu** simülasyonda arandı (`tahmin`, hoca doğrulamadı):
- Geri hamle gerekmiyor. Yalnız **tam** sol kırılınca temassız çıkılıyor; 0,9 ve altında ön yol dubasına değiyor.
- En küçük duba payı 8,3 cm (park halindeki arka duba payı; çıkışta daha da yaklaşmıyor).
- Araç şeritte, başlangıç hizasında (y ≈ 1,51 m) ve kaldırıma paralel duruyor.

**Kararlarım (itirazın varsa söyle):**
- Gösterim izlenebilsin diye bakışlar görselde de oynuyor: kabinde ayna büyüyor ve baş sola dönüyor; üstten görünümde bakılan düğme beyaza dönüyor.
- Çıkış kontrol listesi gösterim sırasında da görünüp işaretleniyor.
- Kayıt alanları: `signal` (`left`/`right`/`off`), `glance`, `action: "finish"`; parçanın ilk adımında bir kez uygulanıyor. Sürücünün kendi kaydı (`InputRecorder`) bu olayları yazmıyor (planda isteğe bağlıydı).

**Doğrulanan:** 471 EditMode testi yeşil (gösterim baştan sona hata kodsuz ve temassız `Done`). Editörde Hoca modunda oynatıldı: kontrol listesi işaretlendi, sonda "Doğru park ettin ve alandan çıktın!", konsol hatasız.

**Küçük kusur:** kabinde iç ayna büyürken (1 sn) alt kenarı yönerge yazısının arkasına giriyor.

**Telefon denemesi:** geçti (Buğra "oldu", 7 Ara). Deneme maddeleri tek tek raporlanmadı.

---

# Yokuşta kabin + kalkış kontrolleri (8 Ara)

Dört maddelik gözetimsiz tur. Push yok. Plan: `~/.claude/plans/yoku-ta-kabin-i-in-plan-serialized-possum-….md`.

## 1) Yokuş kabin planı — uygulandı, telefonda denenmedi
- Pratik ve Sınav yokuşta kabinle açılıyor; Hoca yandan açılıyor, "Kabine geç" var. Sınav'da "Yandan bak" kilitli.
- 18b (sinyal), 18c (sol + iç ayna), 18ç (sol omuz) ölçülüyor. An: bekleme bittikten sonra 20 cm ilerleyince, bir kez. Bakışlar bekleme bittikten sonra sayılır; sinyal o anda açık olmalı.
- Editörde Sınav: hepsi tamam → GEÇTİ · sinyalsiz → KALDI · omuz yok → 1 sarı, GEÇTİ · beklerken bakıp sonra bakmadan → KALDI. Hoca gösterimi kalkışla bitti, hata kodu yok. Pratik kabinle açıldı, yandan görünümde kabin parçaları gizli.

**Plandan sapmalar (itirazın varsa söyle):**
- Kontrol listesi ayrı yazı değil, Hoca'da yönerge satırının kendisi ("Şimdi kalk!" kontroller bitmeden yanlış olurdu).
- Yandan görünümde ayna ve omuz düğmeleri üst sırada (altta aracı kapatıyordu).
- Kaldırım 15 cm yerine 5 cm (tekeri kapatıyordu). Bitiş direği karşı şeridin ötesine taşındı ve 2 m → 1,15 m (sinyal düğmesinin arkasında kalıyordu).
- Yandan kameraya kabin parçalarını gizleme eklendi (planda yoktu).

**Bilmen gereken:**
- Beklerken omza bakıp düğmeyi açık bırakırsan sayılmaz; süre dolunca kapatıp yeniden dokunmak gerekir.
- 18b'nin "durmadan önce" kısmı, 18a ve 18f hâlâ ölçülmüyor.
- Ekran 844×390'a göre yerleşti. 16:9 ekranda kabinde yan aynalar omuz düğmeleriyle çakışır (hesapla; denenmedi).
- ParallelPark sahnesinde kaydedilmemiş bir fark vardı (gizli düğme satırının çalışma zamanı konumları, bilinen gürültü). Test koşusu diske yazdı; `git restore` ile geri aldım.

## 2) Park hoca gösterimi (sinyal planı adım 5) — zaten yapılmıştı
`900cbbe` (7 Ara) ile tamam; telefonda da onaylanmıştı. Yeni kod ve commit yok. Bugün doğrulanan: `ParkDemo_ParksAndLeavesTheBay_WithoutAnyErrorCode` yeşil, editörde gösterim hatasız bitti.

## 3) Yokuş Hoca ipuçları — tamam
Sıradaki-adım ipuçları (`HillCoach`) zaten vardı. Eklenen: adım numarası ("2/5 · …": fren → kavrama → gaz → freni bırak → debriyajın kalanı), metinlerde küçük düzeltme, testler (adım sırası gerçek araçla 1→5, her ipucunun dil dosyasında metni var). İstediğin başka bir şeyse (ör. dört adımlık sabit liste) söyle.

## 4) APK — derlendi, telefona yüklenemedi
- `Builds/direksiyon-antrenoru.apk` (8 Ara 13:01, release, 0 hata). `perfLoop` kapalı: dosyada `perfLoop: 0`, Unity belleğinde de kapalı, `git diff`'te fark yok.
- `adb devices` boş (sunucu yeniden başlatıldıktan sonra da); telefon bağlı değildi.
- Derlemenin bıraktığı `Mobile_RPAsset.asset` / `ProjectSettings.asset` gürültüsü geri alındı.

**Yüklemek için:** telefonu USB ile bağla, kilidi aç, "USB hata ayıklamaya izin ver"i onayla; sonra proje kökünde
`& "C:\Program Files\Unity\Hub\Editor\6000.3.30f1\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe" install -r Builds\direksiyon-antrenoru.apk`

**Telefonda dene:**
1. Başparmaklar sürgüdeyken sinyal, aynalar ve omuz düğmelerine erişiliyor mu.
2. Aynaya yanlışlıkla dokunuluyor mu (sürgülere yakın).
3. Kabinde geri kayma fark ediliyor mu (sayaç + sağ aynadaki kırmızı direk).
4. Yokuşta 30 fps ve ısınma (üç ayna artık bu sahnede de çiziliyor; ölçülmedi).
5. Numaralı ipuçları okunuyor mu.

## 5) Telefon yükleme ve deneme — ERTELENDİ (9 Ara, Buğra: kablo yok)
- APK (`Builds/direksiyon-antrenoru.apk`, 8 Ara 13:01) telefona yüklenmedi; yukarıdaki 5 maddelik telefon denemesi yapılmadı. Sonuç: **bekliyor**, onay yok.
- Kullanıcı kararı: sıradaki aşamaya yüklemeden ve telefon testlerinden önce geçilir; deneme kablo bulununca yapılır. Kodda bu yüzden telefona özgü riskler (16:9 yerleşim, sürgü basılıyken omuz/ayna erişimi, yokuşta 3 ayna ile fps/ısınma) açık kalıyor.
- Bu sürede yapılan işler de telefonda denenmemiş sayılır; her birinin notuna "telefonda denenmedi" yazılır.

# Ani fren (9 Ara)

Plan Buğra'nın onayıyla: Core → veri/dil → sahne → mod entegrasyonu → derleme ve testler. Her adım ayrı commit (`019bec1`, `5d0a026`, `51ccb1e`, `cdde5d0`). **Telefonda denenmedi (kablo yok); push yok.**

## Kararlar (kullanıcı)
- Kontrol: tek parmak gaz sürgüsü + altta geniş "FREN" düğmesi, direksiyon yok.
- "DUR!" ekranda yazı olarak, tohumlu rastgele mesafede çıkar.
- Çıkış hızı (30 km/sa, Ek-4 m.19) dışında uydurma sabit yok; doğrulanamayanlar `dogrulanamadi`/`tahmin`.

## Benim yorumlarım (itirazın varsa söyle)
- Ek-4 m.19'daki ayna, sinyal ve omuz maddelerinin zamanını **durduktan sonra kalkış kontrolü** olarak yorumladım (sol sinyal, sol + iç ayna, sol omuz; araç 20 cm ilerleyince bir kez değerlendirilir; 5 m sonra Passed). `emergency-stop.json` → `checks`, `tahmin`.
- `maxStopDistance` = 20 m, **frene basıştan** ölçülür; değer BE/C1E/CE gibi sınıflardan ödünç, `dogrulanamadi`. Fren hiç basılmadan yolun sonuna (250 m) varılırsa da durduramama sayılır.
- Tepki süresi ve durma mesafesi yalnız bilgi: ekranda ve sonuç panelinde (`ResultNote`) görünür, puana girmez.
- Araç otomatik (stop ölçülmüyor); stop olayı gelirse yine de sarı hata (`emergency.stalled`) tanımlı.
- Hoca göstersin: sabit sinyal mesafesi 25 m (veride), rastgelelik kapalı → oynatma belirlenimci.
- "DUR!" mesafesi yalnız hız ≥ 30 km/sa iken ilerler (yavaşlarsa sayaç durur, sıfırlanmaz).

## Editörde doğrulananlar
Marş + D, ivmelenme, işaretin tohumlu mesafede çıkması, fren (tepki ~0,82 sn, durma ~5 m), kalkış kontrolleri → Passed (hata yok), fren yok → NotStopped kırmızı + "Sınav biterdi!", kabin görünümü, Hoca göstersin baştan sona, Sınav modu (KALDI + renkli liste, üstten bak kilitli), menüde üç manevra. Yokuş ve park sahneleri ortak kod değişikliğinden sonra play modda hatasız.

## Doğrulanmayanlar / açık
- Telefonda his: sürgü + FREN erişimi, FREN düğmesi kabinde sol aynayla çakışmıyor mu (yüksekliği 118'e indirildi), 30 fps.
- 16:9 yerleşim.
- Başarısızlıktan sonra araç yolun sonuna yuvarlanıyor (otomatik durdurma yok).
- Bu sahnede motor sesi yok.
- Kabin görünümünde ayna kamera maliyeti bu sahnede ölçülmedi.

# Temizlik turu (11 Ara)

Dört adım, dört commit (A–D). 555 EditMode testi yeşil; editörde play modda doğrulandı. Telefonda elle deneme bekliyor.

## Yapılanlar
- A: ani frende başarısız denemeden sonra yardımcı aracı frenleyip tutar (`EmergencyDriveAssist.Halted`).
- B: geri tuşu. Sürüş sahnesinde menüye döner (yalnız "SceneSwitch" düğmesinde `handleBackKey`), menüde açık manevra panelini kapatır, yoksa çıkış onayı açar/kapatır.
- C: dört tuvalde `SafeAreaCanvasScaler`: güvenli alan her ekranda en az 844×390 mantıksal birim. Ani frende FREN daraltıldı (280 → 254) ve "Hoca göstersin" sağa alındı (omuz düğmeleriyle çakışıyordu).
- D: `Assets/Prefabs/UI/CabinMirrors.prefab` ve `CabinControls.prefab`. Üç sahnede kabin öğelerinin serileştirilmiş değerleri, referansları ve çizim sırası dönüşüm öncesiyle birebir aynı.

## Benim kararlarım (itirazın varsa söyle)
- Plan tek prefab diyordu; aynalar en alt katmanda, düğmeler HUD'un üstünde olduğu için iki prefab yapıldı.
- Park'ın farkları prefab override'ı: kendi konumları ve `ViewToggle`, `ShoulderLeft`, `ShoulderRight` üstünde çıkarılmış `ViewDependentRect`.
- Prefab varlığında sahne referansları (`runner`, `view`, `rig`) boştur; yeni sahneye konursa elle bağlanmalı.

## Dikkat
- 16:9 ekranda arayüz eskisine göre yaklaşık %18 küçük görünür.
- Geri tuşu: telefonda açılıştan sonraki ilk basış yutuluyordu (dokuz klavye aygıtı; `Keyboard.current` yoklaması kaçırıyor). `BackKey` artık `<Keyboard>/escape` eylemi kullanıyor; `adb` geri tuşuyla menüde, üç sahnede ve "Çık" ile doğrulandı. Elle geri hareketi denenmedi.
- Açık: panel karartması güvenli alanın içinde kalıyor, çentik şeridi kararmıyor (görsel).
- Tam kontrol şemasında (yardımcı yok) başarısız ani fren denemesinde araç yine yuvarlanır.
