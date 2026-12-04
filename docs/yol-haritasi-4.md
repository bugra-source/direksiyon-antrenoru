# YOL HARİTASI 4 — Direksiyon Sınavı Antrenörü (Simülasyon)

Tarih: 3 Aralık 2026 · Durum: Plan — yarın başlanacak
Önceki proje (Ev Sahibi Asistanı) donduruldu: Play Store'da benzer uygulamalar en fazla ~100 indirme almış → uygulama formatında talep zayıf. Kod GitHub'da duruyor.

## Ana fikir
Telefonda direksiyon sınavını **baştan sona** yaşatan simülasyon: araç bilgisi sorgusu (kaput altı, bagaj), sürüş öncesi kontroller, ardından sürüş parkuru (kalkış, yokuş kalkış, parklar, U dönüşü, ani fren). Gerçekçi pedal/direksiyon kontrolleri; hem **manuel** hem **otomatik** vites. Oyun değil, **sınav antrenörü**: "Hoca modu" adım adım öğretir, "Sınav modu" gerçek kriterlerle puanlar, **"Sınav Günü" modu** gerçek sınavın birebir provasıdır. Sonraki güncellemelerle motosiklet ve diğer taşıt sınıfları; çok uzun vadede başka ülkelerin sınavlarına göre varyantlar.

## Neden bu fikir (talep kanıtları)
- **Kitle uygulama indiriyor (kullanıcı taraması, 3 Aralık):** Ehliyet sınav soruları uygulamalarından en büyüğü ~1M indirme; diğerleri 100 bin – 500 bin arası. → Ehliyet adayları hazırlık için uygulama arıyor ve indiriyor; kitle mağazada hazır.
- **Format çok seviliyor:** "Driving School Simulator", "Car Parking - Driving School", "Car Driving 2026: School Game", "Dr. Driving" birçok ülkede üst sıralarda → sürüş okulu/park simülasyonu popüler bir oyun türü.
- **Kesişim boş:** Türkiye direksiyon sınavına özel manevra antrenörü bulunamadı (kullanıcı taraması: tek benzeri ~1 bin indirme, konuyla ilgisiz). Soru uygulamaları teorik sınavı kapsıyor; **direksiyon (uygulama) sınavına hazırlık boşta.**
- **Güçlü motivasyon:** Ehliyet maliyeti ~35 bin TL; sınavda kalmak ek ücret ve ek ders demek; her sınav için 4 hak var. İlk seferde geçmek için küçük bir ödeme mantıklı.
- **Gerçek korku noktaları (haberlere göre):**
  - Yokuş kalkışta aracı 50 cm'den fazla geri kaçırmak veya stop ettirmek en çok yakan hatalardan.
  - Paralel park ve L park en çok korkulan bölümler.
  - L parkta alana tek seferde girmek gerekiyor; içeride bir ileri, bir geri manevra hakkı var.
  - Tek bir sinyal eksikliği (kalkış, şerit değiştirme, dönüş, park alanına giriş) sınavı anında bitirebiliyor.
  - Sınav ~40 dakika; hatalar mavi/sarı/kırmızı gruplara ayrılıyor, kırmızı hata sınavı anında bitiriyor; eğimli yolda kalkamamak puan kaybettiriyor.
  - Resmî yönetmelikte sınav, araç bilgisi sorgusu yapılan bir başlangıç alanıyla başlıyor.
- **Kullanıcı görüşü:** Talep gizliden var; insanlar böyle bir uygulama ister. (Video ve kişi testiyle doğrulanacak.)

## Riskler (dürüst liste)
1. **Otomatik vites yükselişi:** 2016'dan beri otomatik araçla sınava girilebiliyor; yeni otomobil satışlarının ~%97'si otomatik. → **Çözüm: MVP'den itibaren vites seçimi (manuel / otomatik).** Otomatikte debriyaj yok, park manevraları aynı; yokuş kalkış otomatikte de var (geri kaçırmama, fren-gaz geçişi).
2. **Sınav sistemi değişebilir:** MEB yeni model üzerinde çalışıyor (gerçek trafikte park, karar verme becerisi). 30 Eylül 2026 itibarıyla mevcut park uygulaması sürüyor. → İçerik modüler olmalı; kurallar tek dosyada tutulmalı, kolay güncellenmeli.
3. **"His" zorluğu:** Dokunmatik ekranda pedal hissi gerçek araba gibi olmaz. Ses (devirle değişen motor sesi) ve titreşim kritik. Ayar işi uzun sürebilir.
4. **Telif/marka:** Gerçek araç markaları, MEB logosu kullanılmaz. Resmî sınav formu birebir kopyalanmaz, kriterler kendi cümlelerimizle anlatılır.
5. **Oyun rekabeti:** Büyük park oyunları var; ayrışma noktası "Türkiye sınavına özel + öğretici" olmalı, eğlence değil.
6. **Kapsam büyüklüğü:** "Sınav Günü" modu en değerli ama en büyük parça. → MVP'de değil; önce tek tek manevralar, sonra hepsini birleştiren tam sınav.

## Ürün kapsamı

### ⭐ "Sınav Günü" modu — birebir sınav deneyimi (amiral özellik)
Gerçek direksiyon sınavının akışını sırasıyla yaşatır; sanal bir sınav görevlisi soru sorar ve talimat verir.

**Aşama 1 — Araç bilgisi sorgusu**
- **Kaput altı:** Görevli bir parçayı sorar, aday görseldeki parçaya dokunur. Örnekler: motor yağı çubuğu ve yağ ekleme kapağı, fren hidroliği haznesi, motor soğutma suyu (antifriz) haznesi, cam suyu haznesi, akü, hava filtresi.
- **Bagaj:** kriko, reflektör (üçgen), stepne (yedek lastik), bijon anahtarı, ilk yardım çantası, yangın söndürücü (araçta bulunması gerekenler resmî listeden doğrulanacak).
- **Gösterge paneli / kabin:** uyarı ışıkları, farlar, sinyal, dörtlü flaşör, silecek.
- Yanlış parçaya dokunma → açıklama gösterilir ("Bu soğutma suyu haznesi; fren hidroliği haznesi şurada…").

**Aşama 2 — Sürüş öncesi kontroller**
- Koltuk ayarı, iç ve yan aynalar, emniyet kemeri, vites boşta / P, el freni kontrolü, motoru çalıştırma.
- Atlanan kontrol → hata (hangisinin doğrudan başarısızlık olduğu resmî kriterlerden doğrulanacak).

**Aşama 3 — Sürüş parkuru**
- Güvenli kalkış (ayna + sinyal + kör nokta)
- Yokuş kalkış
- Paralel park
- L park / garaja geri park
- **U dönüşü**
- **Ani fren** (görevli "Dur!" der → tepki süresi ve durma mesafesi ölçülür)
- Park alanına girişte dörtlüler, dönüşlerde sinyal
- Güvenli durma, el freni, aracı teslim

**Sonuç ekranı**
- Geçti / Kaldı + mavi/sarı/kırmızı hata listesi + her hata için "Doğrusu şöyle" açıklaması
- Zayıf noktalar → ilgili manevranın Hoca moduna tek dokunuşla geçiş
- Paylaşılabilir sonuç kartı ("Sınav Günü provasını geçtim ✅") → viral içerik

### Modüller (otomobil — B sınıfı)
| Modül | Görünüm | Sürüm |
|---|---|---|
| Paralel park | Üstten 2D | MVP |
| Yokuş kalkış | Yandan 2D | MVP |
| Vites seçimi: manuel / otomatik | — | MVP |
| L park / garaja geri park | Üstten 2D | v1.1 |
| Geri geri düz gitme | Üstten + ayna | v1.1 |
| U dönüşü | Üstten 2D | v1.1 |
| Ani fren | Yandan veya üstten | v1.1 |
| Ayna görüntüleri | Küçük pencere | v1.1 |
| Araç bilgisi sorgusu (kaput altı, bagaj, gösterge) | Etkileşimli görsel | v1.1 |
| Sürüş öncesi kontroller | Kabin görünümü | v1.2 |
| **Sınav Günü modu (tam sınav)** | Karışık | v1.2 |

Not: Araç bilgisi sorgusu fizik gerektirmediği için hızlı yapılır; erken bir sürümde tek başına da yayınlanabilir (ücretsiz çekici içerik).

### Gelecek güncellemeler: diğer taşıt sınıfları
| Sınıf | Olası manevralar (resmî kriterlerden doğrulanacak) | Sürüm |
|---|---|---|
| Motosiklet (A sınıfları) | Dar alanda manevra, slalom, sekiz çizme, denge, ani fren | v2 |
| Kamyonet / kamyon (C) | Geri manevra, rampaya yanaşma, geniş dönüş | v3 |
| Otobüs / minibüs (D) | Durağa yanaşma, dar dönüş | v3 |
| Tır / römork (CE) | Römorkla geri manevra (en zor, en niş) | v3+ |
Not: Her sınıfın kendi sınav manevraları, araç bilgisi soruları ve kriterleri var; eklemeden önce resmî kaynaktan doğrulanacak.

### Çok uzun vade: başka ülkeler için varyantlar
Türkiye sürümü oturduktan ve kendini kanıtladıktan **sonra** düşünülecek (önce Türkiye'de başarı şart).
- **Fikir:** Aynı motor (fizik, kontroller, puanlama), ülkeye özel içerik: o ülkenin sınav manevraları, kuralları, araç bilgisi soruları, dili.
- **Ülkeler arası farklar (örnek — her biri resmî kaynaktan doğrulanacak):**
  - **Trafik yönü:** Bazı ülkelerde soldan akan trafik (ör. Birleşik Krallık) → sahneler ve manevralar aynalanır, direksiyon sağda.
  - **Manevralar:** Ülkeden ülkeye değişir (paralel park, cebe park, sağa yanaşıp geri gitme, dönel kavşaklar vb.).
  - **Manuel vites oranı:** Manuel aracın hâlâ yaygın olduğu ülkelerde debriyaj modülü daha değerli.
  - **Puanlama sistemi:** Her ülkenin hata türleri ve geçme kriterleri farklı.
- **Seçim kriterleri (o zaman):** büyük ehliyet aday sayısı + zor/korkulan pratik sınav + o ülke için özel antrenör eksikliği + satın alma gücü.
- **Yakın kültürel pazarlar:** Azerbaycan ve Türkçe konuşan diğer pazarlar ilk adım olarak daha kolay olabilir; ardından büyük Avrupa pazarları.
- **Bugünden alınacak önlemler (maliyetsiz):**
  - Tüm metinler dil dosyasında (koda gömülü metin yok) → çeviri kolay.
  - Sınav kuralları, manevra listesi, araç bilgisi soruları **ülke paketi** olarak veri dosyalarında.
  - Trafik yönü (sağdan/soldan) ve direksiyon tarafı bir ayar olarak tasarlanır.
  - Birimler (km/sa – mph, metre – feet) ayardan.

### Modlar
1. **Hoca modu:** Hayalet rota çizgisi + doğru anda uyarı ("Arka tampon dubaya hizalanınca direksiyonu tam sağa kır").
2. **Pratik modu:** İpucu yok, sadece hata uyarısı.
3. **Sınav modu (tek manevra):** Gerçek kriterlere göre Geçti / Kaldı + hata listesi.
4. **Sınav Günü modu (tam sınav):** Araç bilgisi → kontroller → parkur, baştan sona.

### Kontroller (otomobil)
- Ekranda döndürülen direksiyon
- Pedallar — manuel: debriyaj, fren, gaz; otomatik: fren, gaz (dikey kaydırma çubukları, çoklu dokunma)
- Vites — manuel: 1 / N / R; otomatik: D / N / R / P
- El freni, sinyal (sol/sağ), dörtlü flaşör
- Devir saati (manuel) / hız göstergesi

### Fizik (basitleştirilmiş)
- **Motor:** rölanti ~800 devir; gaz devri artırır; manuelde yük altında devir ~500'ün altına düşerse stop.
- **Debriyaj (manuel):** 0 (basılı) → 1 (bırakılmış); ortada "kavrama noktası" bölgesi; iletilen tork = kavrama oranı × motor torku.
- **Otomatik:** D'de rölantide hafif ileri sürünme (creep); stop yok; yokuşta frenden gaza geçişte geri kayma riski.
- **Yokuş:** eğim kuvveti aracı geri çeker; fren/el freni tutar; geri kayma mesafesi ölçülür (>50 cm = hata).
- **Park / U dönüşü:** bisiklet (Ackermann) modeli — direksiyon açısına göre aracın çizdiği yay; dubalar ve kaldırım çarpışma nesnesi; son konumda açı ve mesafe ölçülür.
- **Ani fren:** komut anından frene basışa kadar tepki süresi + durma mesafesi.
- **Geri bildirim:** devre bağlı motor sesi, stop sesi, çarpma sesi, titreşim.

### Puanlama (sınav modu)
- Kırmızı (sınavı bitirir): stop ettirme, 50 cm'den fazla geri kaçırma, dubaya/kaldırıma çarpma, sinyal unutma (doğrulanacak)
- Sarı/mavi: fazla manevra, süre aşımı, açı/mesafe hatası, araç bilgisi sorusunda hata (ağırlığı doğrulanacak)
- Kurallar tek bir veri dosyasında (sınav sistemi değişirse kolay güncelleme)

## Teknoloji ve mimari
- **Unity (2D)** + C#, Android önce
- Claude Code ile geliştirme (VS Code + Unity eklentisi)
- Git + GitHub (private repo, Unity için uygun .gitignore)
- Fizik: Unity'nin hazır araç fiziği yerine kendi basit araç modelimiz (daha kontrol edilebilir, test edilebilir)
- Fizik/kural mantığı saf C# sınıflarında (Unity'den bağımsız, birim testli), görsel taraf ayrı
- **Taşıt soyutlaması baştan:** ortak bir araç arayüzü + taşıt tanımları (boyut, dingil mesafesi, dönüş açısı, şanzıman tipi) veri dosyalarında. Motosiklet/kamyon sonradan bu yapıya eklenir, mevcut kod bozulmaz.
- **Manevra soyutlaması baştan:** her manevra = sahne düzeni + başarı kriterleri + hoca adımları (veri olarak). Yeni manevra eklemek = yeni veri dosyası.
- **Sınav akışı soyutlaması:** "Sınav Günü" = aşamalardan oluşan bir liste (araç bilgisi → kontroller → manevralar). Her taşıt sınıfının kendi sınav akışı veri dosyası olur.
- **Ülke paketi soyutlaması (gelecek için hazırlık):** sınav akışı + manevralar + kurallar + araç bilgisi + dil + trafik yönü + birimler = bir ülke paketi. İlk ve şimdilik tek paket: Türkiye.
- **Araç bilgisi içeriği:** parçalar, sorular, açıklamalar ve görsel üzerindeki dokunma alanları veri dosyasında (kod değişmeden yeni soru eklenebilir).
- **Metinler:** tümü dil dosyasında (Türkçe), koda gömülmez.
- Görsel: basit geometrik şekiller + sade renkler (asset maliyeti yok); kaput altı/bagaj için sade çizimler

## Gelir modeli
- Ücretsiz: 1 paralel park + 1 yokuş kalkış (hoca modu dahil), manuel ve otomatik; araç bilgisi sorgusunun bir kısmı
- Premium (tek seferlik veya kısa süreli erişim — ehliyet süreci 1–3 ay): tüm manevralar, tam araç bilgisi, sınav modu, **Sınav Günü modu**, ilerleme
- Ödüllü reklam: ek deneme hakkı / ipucu
- Gelecek taşıt sınıfları: ayrı paketler (ör. "Motosiklet paketi")
- İleride B2B: sürücü kurslarına öğrenci paketi
- Çok uzun vade: ülke varyantları (ayrı uygulama veya aynı uygulamada ülke seçimi)

## Doğrulama planı (kod yazarken paralel)
1. **Prototip (Hafta 1):** paralel park + yokuş kalkış, manuel/otomatik, sade görsel.
2. **Video testi (Hafta 2 başı):** 15 sn ekran kaydı → TikTok/Reels + ehliyet Facebook grupları: "Direksiyon sınavı öncesi telefonda park çalış". Ölç: izlenme, "nereden indiriyoruz" yorumları.
3. **Kişi testi:** Son 1 yılda ehliyet alan / şu an kursa giden 5–10 kişiye prototipi oynat (kullanıcı test kişilerini ayarlayacak). Sor: "Bu sana sınavda yardım eder miydi? Kaç lira öderdin?"
4. **Direksiyon hocası:** 1–2 hocaya göster → teknik doğruluk (park teknikleri, araç bilgisi soruları) + kurs iş birliği ihtimali.
5. **Karar kriteri:** Video ve kişi testinde net ilgi yoksa → dondur, öğrenilenle sonraki fikre geç.

## 2 haftalık plan
**Hafta 1 — Prototip**
- Gün 1: Unity kurulumu, proje iskeleti, CLAUDE.md, Git/GitHub, telefonda ilk derleme
- Gün 2: Paralel park — taşıt/manevra soyutlaması, araç modeli (bisiklet modeli), direksiyon, dubalar, çarpışma
- Gün 3: Paralel park — puanlama, hoca modu (hayalet rota + uyarılar)
- Gün 4: Yokuş kalkış — motor/debriyaj/yokuş fiziği, manuel + otomatik, pedallar, devir saati
- Gün 5: Ses + titreşim, ayar turu ("his")
- Gün 6–7: Telefonda test, düzeltme, video çekimi

**Hafta 2 — Test + genişletme**
- Video testi + kişi testi + hoca görüşmesi
- Sonuç iyiyse: L park, U dönüşü, ani fren, araç bilgisi sorgusu
- Play Console hesabı + kapalı test hazırlığı

**Sonra (v1.2):** Sürüş öncesi kontroller + Sınav Günü modu (tam sınav provası)
**Sonra (v2+):** Motosiklet ve diğer taşıt sınıfları
**Çok sonra:** Ülke varyantları

## Yarın ilk iş (Gün 1 kurulum)
1. Unity Hub'ı indir, güncel **LTS** Unity sürümünü kur; modüllerden **Android Build Support** (OpenJDK + Android SDK/NDK dahil) seç
2. Unity'de yeni **2D** proje: `direksiyon-antrenoru` (geçici ad)
3. VS Code'da Unity eklentisi; Unity'de harici editör olarak VS Code'u seç
4. Proje klasöründe Git + Unity .gitignore + GitHub private repo
5. CLAUDE.md (Unity sürümüne göre birlikte yazılacak; taşıt/manevra/sınav akışı/ülke paketi soyutlaması ve "koda gömülü metin yok" kuralı dahil)
6. Telefonda boş sahneyi çalıştır (USB hata ayıklama açık)

## Doğrulanacak resmî bilgiler (içerik yazmadan önce)
- [ ] Direksiyon sınavı değerlendirme formu: araç bilgisi sorgusunda sorulan parçalar ve puan ağırlıkları
- [ ] Hangi hataların doğrudan başarısızlık (kırmızı) olduğu
- [ ] Araçta bulunması zorunlu ekipman listesi (bagaj soruları için)
- [ ] U dönüşü ve ani fren değerlendirme kriterleri
- [ ] Motosiklet ve diğer sınıfların sınav manevraları (v2+)
- [ ] Hedef ülkelerin pratik sınav içerikleri (ülke varyantları zamanı geldiğinde)

## Kararlar ve kullanıcı girdileri
- [x] Ehliyet soru uygulamaları indirme: en büyüğü ~1M, diğerleri 100–500 bin
- [x] Manuel + otomatik ikisi de MVP'de
- [x] Uygulama adı en sona bırakıldı (geçici ad: direksiyon-antrenoru)
- [x] Gelecekte motosiklet ve diğer taşıt sınıfları → mimaride baştan taşıt soyutlaması
- [x] Test kullanıcılarını kullanıcı ayarlayacak
- [x] Birebir sınav deneyimi ("Sınav Günü" modu): araç bilgisi (kaput altı, bagaj) → kontroller → parkur (kalkış, yokuş, parklar, U dönüşü, ani fren)
- [x] Çok uzun vadede başka ülkeler için varyantlar → bugünden dil dosyası + ülke paketi yapısı
- [ ] Tanıdık direksiyon hocası / sürücü kursu var mı?
- [ ] Eklemek istediğin başka manevra / özellik
