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
