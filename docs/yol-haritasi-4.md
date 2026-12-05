# YOL HARİTASI 4 — Direksiyon Sınavı Antrenörü (Simülasyon)

Tarih: 3 Aralık 2026 · Güncelleme: 5 Aralık 2026 (3D şablon + kabin görünümü ve aynalar; ayrıntı `devir-notu-ek-arayuz-ve-3d.md`) · Durum: Plan
Önceki proje (Ev Sahibi Asistanı) donduruldu: Play Store'da benzer uygulamalar en fazla ~100 indirme almış → uygulama formatında talep zayıf. Kod GitHub'da duruyor.

## Ana fikir
Telefonda direksiyon sınavının manevra alanlarını ve araç bilgisi sorgusunu prova ettiren simülasyon. **Açık dünya yok; "sahneden sahneye atlama":** her manevra ayrı kısa sahne, "Sınav Günü" modu bu sahneleri sırayla zincirler (geçişler sinematik kesme gibi). Tanıtımda "sınavın tamamı" denmez. Kapsam: araç bilgisi sorgusu (kaput altı, bagaj), sürüş öncesi kontroller ve gerçek sınavda rota üstündeki uygulama alanlarına karşılık gelen manevra sahneleri (kalkış, yokuş kalkış, parklar, dar alanda geri dönüş / U dönüşü, ani fren). Gerçekçi pedal/direksiyon kontrolleri; hem **manuel** hem **otomatik** vites. Oyun değil, **sınav antrenörü**: "Hoca modu" adım adım öğretir, "Sınav modu" gerçek kriterlerle puanlar, **"Sınav Günü" modu** bu sahneleri gerçek sınav sırasıyla zincirleyen provadır. Sonraki güncellemelerle motosiklet ve diğer taşıt sınıfları; çok uzun vadede başka ülkelerin sınavlarına göre varyantlar.

**Ayrıştıran özellik: first-person kabin + aynalar.** Gerçek sınavda geri görüş kamerası kapalı, park aynalarla yapılıyor. Uygulama bunu birebir çalıştırır: Pratik ve Sınav modunda kabinden, sol/sağ/iç aynaya bakarak park. Hoca modu üstten görünümle öğretir.

## Neden bu fikir (talep kanıtları)
- **Kitle uygulama indiriyor (kullanıcı taraması, 3 Aralık):** Ehliyet sınav soruları uygulamalarından en büyüğü ~1M indirme; diğerleri 100 bin – 500 bin arası. → Ehliyet adayları hazırlık için uygulama arıyor ve indiriyor; kitle mağazada hazır.
- **Format çok seviliyor:** "Driving School Simulator", "Car Parking - Driving School", "Car Driving 2026: School Game", "Dr. Driving" birçok ülkede üst sıralarda → sürüş okulu/park simülasyonu popüler bir oyun türü.
- **Kesişim boş:** Türkiye direksiyon sınavına özel manevra antrenörü bulunamadı (kullanıcı taraması: tek benzeri ~1 bin indirme, konuyla ilgisiz). Soru uygulamaları teorik sınavı kapsıyor; **direksiyon (uygulama) sınavına hazırlık boşta.**
- **Güçlü motivasyon:** Ehliyet maliyeti ~35 bin TL; sınavda kalmak ek ücret ve ek ders demek; her sınav için 4 hak var. İlk seferde geçmek için küçük bir ödeme mantıklı.
- **Gerçek korku noktaları (haberlere göre):**
  - Yokuş kalkışta aracı 50 cm'den fazla geri kaçırmak veya stop ettirmek en çok yakan hatalardan.
  - Paralel park ve L park en çok korkulan bölümler.
  - L parkta alana tek seferde girmek gerekiyor; içeride bir ileri, bir geri manevra hakkı var.
  - Tek bir sinyal eksikliği (kalkış, şerit değiştirme, dönüş, park alanına giriş) sınavı anında bitirebiliyor. (Haber; hangi rengin geçerli olduğu Ek-4'ten doğrulanacak.)
  - **Resmî (doğrulandı):** Sınav aday başına en az 40 dakika ve **gerçek trafikte** yapılıyor; kapalı parkur yok. MEB'in onayladığı iki rotadan biri sınav sabahı kurayla seçiliyor. **5 mavi, 2 sarı (ya da aynı sarı 2 kez) veya 1 kırmızı hata sınavı bitiriyor; puan ağırlığı yok.** Mavi hatalar = araç bilgisi soruları.
  - Resmî yönetmelikte sınav, araç bilgisi sorgusu yapılan bir başlangıç alanıyla başlıyor.
- **Kullanıcı görüşü:** Talep gizliden var; insanlar böyle bir uygulama ister. (Video ve kişi testiyle doğrulanacak.)

## Riskler (dürüst liste)
1. **Otomatik vites yükselişi:** 2016'dan beri otomatik araçla sınava girilebiliyor; yeni otomobil satışlarının ~%97'si otomatik. → **Çözüm: MVP'den itibaren vites seçimi (manuel / otomatik).** Otomatikte debriyaj yok, park manevraları aynı; yokuş kalkış otomatikte de var (geri kaçırmama, fren-gaz geçişi).
2. **Sınav sistemi değişebilir:** Basında "2027'de yeni model" haberleri var; Aralık 2026 itibarıyla MEB'de bununla ilgili resmî belge yok, mevcut sistem (gerçek trafik + rota üstündeki uygulama alanları) geçerli. Son resmî değişiklik 9 Temmuz 2024. → İçerik modüler olmalı; kurallar tek dosyada tutulmalı, kolay güncellenmeli.
3. **"His" zorluğu:** Dokunmatik ekranda pedal hissi gerçek araba gibi olmaz. Ses (devirle değişen motor sesi) ve titreşim kritik. Ayar işi uzun sürebilir.
4. **Telif/marka:** Gerçek araç markaları, MEB logosu kullanılmaz. Resmî sınav formu birebir kopyalanmaz, kriterler kendi cümlelerimizle anlatılır.
5. **Oyun rekabeti:** Büyük park oyunları var; ayrışma noktası "Türkiye sınavına özel + öğretici" olmalı, eğlence değil.
6. **Kapsam büyüklüğü:** "Sınav Günü" modu en değerli ama en büyük parça. → MVP'de değil; önce tek tek manevralar, sonra hepsini zincirleyen Sınav Günü modu.
7. **Kabin görünümünün görsel ve performans yükü:** Kabin, sokak ve park halindeki araçlar görsel iş getirir; üç ayna = üç ek kamera. → Ücretsiz düşük poligonlu paketler (lisansı kontrol edilerek), düşük çözünürlüklü ayna dokuları, Gün 5'te telefonda performans testi.

## Ürün kapsamı

### ⭐ "Sınav Günü" modu — sahne zinciriyle sınav provası (amiral özellik)
Ayrı manevra sahnelerini gerçek sınav sırasıyla zincirler: araç bilgisi → kalkış → yokuş → park → U dönüşü → ani fren → sonuç. Geçişler sinematik kesme; aradaki trafik sürüşü simüle edilmez. Tanıtım dili: "manevra alanları ve araç bilgisi provası", "sınavın tamamı" değil. sanal bir sınav görevlisi soru sorar ve talimat verir.

**Aşama 1 — Araç bilgisi sorgusu** (resmî: sınavın ilk 5 dakikası, araç dışında; sorular mavi grup, 5 yanlış/cevapsız = kaldı)
- ⚠ Soru ve parça listesi henüz doğrulanmadı. Kullanıcı Ek-4 formunu MEB'den indirip sayfa görüntülerini yükleyecek; liste o zaman doldurulacak. Aşağıdaki örnekler o zamana kadar varsayım.
- **Kaput altı:** Görevli bir parçayı sorar, aday görseldeki parçaya dokunur. Örnekler: motor yağı çubuğu ve yağ ekleme kapağı, fren hidroliği haznesi, motor soğutma suyu (antifriz) haznesi, cam suyu haznesi, akü, hava filtresi.
- **Bagaj:** kriko, reflektör (üçgen), stepne (yedek lastik), bijon anahtarı, ilk yardım çantası, yangın söndürücü (araçta bulunması gerekenler resmî listeden doğrulanacak).
- **Gösterge paneli / kabin:** uyarı ışıkları, farlar, sinyal, dörtlü flaşör, silecek.
- Yanlış parçaya dokunma → açıklama gösterilir ("Bu soğutma suyu haznesi; fren hidroliği haznesi şurada…").

**Aşama 2 — Sürüş öncesi kontroller**
- Koltuk ayarı, iç ve yan aynalar, emniyet kemeri, vites boşta / P, el freni kontrolü, motoru çalıştırma.
- Atlanan kontrol → hata (renk grubu Ek-4 sayfa görüntüleri gelince doldurulacak).

**Aşama 3 — Gerçek trafikte sürüş + rota üstündeki uygulama alanları** (kapalı parkur yok)
- Güvenli kalkış (ayna + sinyal + kör nokta)
- Yokuş kalkış (en az %7 eğim, 30 sn bekle, el freni kullanmadan, 50 cm'den fazla geri kaçırmadan)
- Paralel park (resmî adı "geri geri park": alan araç boyunun 1,5 katı ve 50 cm geniş; tek hamlede giriş + 1 tekrar hakkı; içeride en fazla 2 hamle; kaldırıma en fazla 50 cm; geri kamera kapalı)
- L park / L dönüşü (geri)
- **U dönüşü** (resmî: dar alanda en fazla 3 hamlede geri dönüş)
- Geri düz gitme (25 m)
- **Ani fren** (30 km/sa'ten; görevli "Dur!" der. Tepki süresi ve durma mesafesi yalnızca öğretici metrik, resmî eşik yok)
- Park alanına girişte dörtlüler, dönüşlerde sinyal
- Güvenli durma, el freni, aracı teslim

**Sonuç ekranı**
- Geçti / Kaldı + mavi/sarı/kırmızı hata listesi + her hata için "Doğrusu şöyle" açıklaması
- Zayıf noktalar → ilgili manevranın Hoca moduna tek dokunuşla geçiş
- Paylaşılabilir sonuç kartı ("Sınav Günü provasını geçtim ✅") → viral içerik

### Modüller (otomobil — B sınıfı)
| Modül | Görünüm | Sürüm |
|---|---|---|
| Paralel park | Hoca: üstten · Pratik/Sınav: kabin + aynalar | MVP |
| Yokuş kalkış | Hoca: yandan (ortografik) · Pratik/Sınav: kabin | MVP |
| Kabin görünümü: sol/sağ/iç ayna, Omuza bak, Üstten bak | Kabin | MVP (Gün 5) |
| Vites seçimi: manuel / otomatik | — | MVP |
| L park / garaja geri park | Üstten + kabin | v1.1 |
| Geri geri düz gitme | Kabin + aynalar | v1.1 |
| U dönüşü | Üstten + kabin | v1.1 |
| Ani fren | Kabin | v1.1 |
| Araç bilgisi sorgusu (kaput altı, bagaj, gösterge) | Etkileşimli görsel | v1.1 |
| Sürüş öncesi kontroller | Kabin görünümü | v1.2 |
| Akan trafik sahneleri (yayaya yol verme, şerit değiştirme, sinyalli kavşak, geçiş önceliği) | Kabin + aynalar | v1.2 |
| **Sınav Günü modu (sahne zinciri)** | Kabin (Üstten bak kilitli) | v1.2 |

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
1. **Hoca modu (üstten ortografik):** Hayalet rota çizgisi + doğru açı + doğru anda uyarı ("Arka tampon dubaya hizalanınca direksiyonu tam sağa kır").
2. **Pratik modu (kabin + aynalar):** İpucu yok, sadece hata uyarısı. "Üstten bak" serbest.
3. **Sınav modu (tek manevra, kabin + aynalar):** Gerçek kriterlere göre Geçti / Kaldı + hata listesi. "Üstten bak" kilitli.
4. **Sınav Günü modu (sahne zinciri):** Araç bilgisi → kontroller → manevra sahneleri (kalkış, yokuş, park, U dönüşü, ani fren) → sonuç; sahneler arası sinematik kesme.

### İki görünüm, aynı mantık
- Fizik, kural ve puanlama Core'da (2D düzlemde hesap). Game katmanı yalnız kamerayı değiştirir; kamera modları baştan soyut.
- **Üstten:** 3D sahnede yukarıdan bakan ortografik kamera + sade şekiller (küp, silindir).
- **Kabin:** ön cam, A sütunları, torpido, direksiyon simidi; sol/sağ/iç ayna ayrı kameralar (düşük çözünürlüklü RenderTexture).
- **Omuza bak:** kısa süre kafayı çevirir (kör nokta). **Üstten bak:** Pratik'te serbest, Sınav'da kilitli.
- Ayna ve omuz bakışları kaydedilir → ileride "bakmadan manevra" hatası (özellik havuzu).

### Kontroller (otomobil)
- Ekranda döndürülen direksiyon (kabinde simit sürüklenerek çevrilir)
- Pedallar — manuel: debriyaj, fren, gaz; otomatik: fren, gaz (dikey kaydırma çubukları, çoklu dokunma)
- Vites — manuel: 1 / N / R; otomatik: D / N / R / P
- El freni, sinyal (sol/sağ), dörtlü flaşör
- Devir saati (manuel) / hız göstergesi
- Omuza bak, Üstten bak düğmeleri
- Solak ayarında yerleşim aynalanır; dokunma hedefi en az 44 px

### Arayüz (Design sayfası, 3 ekran, yatay 844×390)
- Ana menü, üstten sürüş ekranı (Hoca), kabin sürüş ekranı (Pratik/Sınav). Ekran görüntüleri Project'e yüklendi.
- Koyu lacivert zemin, amber vurgu `#FBBF24`, düz renkler; hata renkleri mavi/sarı/kırmızı. Otomatikte debriyaj ve devir gizli, vites D/N/R/P.

### Fizik (basitleştirilmiş)
- **Motor:** rölanti ~800 devir; gaz devri artırır; manuelde yük altında devir ~500'ün altına düşerse stop.
- **Debriyaj (manuel):** 0 (basılı) → 1 (bırakılmış); ortada "kavrama noktası" bölgesi; iletilen tork = kavrama oranı × motor torku.
- **Otomatik:** D'de rölantide hafif ileri sürünme (creep); stop yok; yokuşta frenden gaza geçişte geri kayma riski.
- **Yokuş:** eğim kuvveti aracı geri çeker (sınav eğimi en az %7); fren tutar; **30 sn bekleme** zorunlu; kalkışta **el freni kullanmak yasak** (manuelde debriyaj-gaz dengesi, otomatikte frenden gaza geçiş); geri kayma mesafesi ölçülür (>50 cm = hata).
- **Park / U dönüşü:** bisiklet (Ackermann) modeli — direksiyon açısına göre aracın çizdiği yay; dubalar ve kaldırım çarpışma nesnesi (Core'da kendi OBB/çokgen kesişimimiz, Unity fiziği yok); son konumda açı ve mesafe ölçülür.
- **Ani fren:** 30 km/sa'ten; komut anından frene basışa kadar tepki süresi + durma mesafesi (öğretici metrik; resmî eşik yok).
- **Geri bildirim:** devre bağlı motor sesi, stop sesi, çarpma sesi, titreşim.

### Puanlama (sınav modu)
- **Puan ağırlığı yok.** Sınavı bitiren: **5 mavi** (araç bilgisi sorusu yanlış/cevapsız), **2 sarı** (iki farklı sarı veya aynı sarı iki kez) veya **1 kırmızı** (sınav orada biter). Tek sarı sınavı bitirmez. (Doğrulandı: MTSK Yönetmeliği md. 28/3-ç)
- Hangi davranışın kırmızı, hangisinin sarı olduğu: Ek-4 sayfa görüntüleri gelince doldurulacak. Şimdilik varsayım: stop ettirme, 50 cm'den fazla geri kaçırma, dubaya/kaldırıma çarpma, sinyal unutma.
- Kurallar tek bir veri dosyasında (sınav sistemi değişirse kolay güncelleme); her kuralda `durum`: dogrulandi / eski_metin / dogrulanamadi.

## Teknoloji ve mimari
- **Unity 6.3 LTS, Universal 3D (URP)** + C#, Android önce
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
- **Kamera soyutlaması:** üstten, kabin, ayna kameraları ve omuz bakışı ayrı modlar; sürüş kodu kameradan habersiz.
- Görsel: basit geometrik şekiller + sade renkler; kabin/sokak için ücretsiz düşük poligonlu paketler (lisans kontrolüyle); kaput altı/bagaj için sade çizimler

## Gelir modeli
- Ücretsiz: 1 paralel park + 1 yokuş kalkış (hoca modu dahil), manuel ve otomatik; araç bilgisi sorgusunun bir kısmı
- Premium (tek seferlik veya kısa süreli erişim — ehliyet süreci 1–3 ay): tüm manevralar, tam araç bilgisi, sınav modu, **Sınav Günü modu**, ilerleme
- **Kabin (first-person) görünümü sınırlı ücretsiz:** günde 2–3 deneme. Fazlası ödüllü reklamla, sınırsızı premium. Herkesin görmesi paylaşımı ve videoyu besler.
- Ödüllü reklam: ek kabin denemesi / ipucu
- Reklam SDK'sı (AdMob benzeri) ve üyelik **talep testinden sonra**; prototipe girmez.
- Gelecek taşıt sınıfları: ayrı paketler (ör. "Motosiklet paketi")
- İleride B2B: sürücü kurslarına öğrenci paketi
- Çok uzun vade: ülke varyantları (ayrı uygulama veya aynı uygulamada ülke seçimi)

## Doğrulama planı (kod yazarken paralel)
1. **Prototip (Hafta 1):** paralel park (üstten + kabin/aynalar), manuel/otomatik, sade görsel. Yokuş kalkış Hafta 2'ye kayabilir.
2. **Video testi (Hafta 2 başı):** 15 sn ekran kaydı (kabinden aynaya bakarak park en güçlü sahne) → TikTok/Reels + ehliyet Facebook grupları: "Direksiyon sınavı öncesi telefonda park çalış". Ölç: izlenme, "nereden indiriyoruz" yorumları.
3. **Kişi testi:** Son 1 yılda ehliyet alan / şu an kursa giden 5–10 kişiye prototipi oynat (kullanıcı test kişilerini ayarlayacak). Sor: "Bu sana sınavda yardım eder miydi? Kaç lira öderdin?"
4. **Direksiyon hocası:** 1–2 hocaya göster → teknik doğruluk (park teknikleri, araç bilgisi soruları) + kurs iş birliği ihtimali.
5. **Karar kriteri:** Video ve kişi testinde net ilgi yoksa → dondur, öğrenilenle sonraki fikre geç.

## 2 haftalık plan
**Hafta 1 — Prototip**
- Gün 1: Kurulum, VS Code, Git, telefonda boş sahne ✅ (2D ile) → Gün 1b: şablonu Universal 3D yap
- Gün 2: Core — bisiklet modeli, motor, debriyaj, vites kutusu, birim testleri (Opus ile planla)
- Gün 3: Sade şekillerle üstten görünüm, araç hareketi, dubalar, OBB çarpışma
- Gün 4: Kontroller — direksiyon, pedallar, vites, sinyal (çoklu dokunma)
- Gün 5: Paralel park puanlaması + kabin kamerası ve aynalar; telefonda performans testi
- Gün 6–7: Ses, "his" ayarı, video çekimi (talep testi)

**Hafta 2 — Test + genişletme**
- Video testi + kişi testi + hoca görüşmesi
- Sonuç iyiyse: yokuş kalkış (Hafta 1'de bitmediyse), L park, U dönüşü, ani fren, araç bilgisi sorgusu
- Play Console hesabı + kapalı test hazırlığı

**Sonra (v1.2):** Sürüş öncesi kontroller + akan trafik sahneleri (yayaya yol verme dahil) + Sınav Günü modu (manevra sahnelerini zincirleyen prova)
**Sonra (v2+):** Motosiklet ve diğer taşıt sınıfları
**Çok sonra:** Ülke varyantları

## Sıradaki iş
1. Gün 1b: projeyi **Universal 3D (URP)** ile yeniden aç, `.git`, `.gitignore`, `CLAUDE.md`, `docs/` taşı, telefonda küp (`gun-1-adimlar.md`)
2. Gün 2: Core fiziği (`gun-2-ilk-prompt.md`, Opus + Plan modu)

## Doğrulanacak resmî bilgiler (içerik yazmadan önce)
- [x] Geçme kuralı: 5 mavi / 2 sarı / 1 kırmızı, puan ağırlığı yok (doğrulandı)
- [x] Sınav gerçek trafikte, en az 40 dk (doğrulandı)
- [x] Yokuş: %7, 30 sn, el freni yok, 50 cm (2017 resmî metni; güncel metinde teyit bekliyor)
- [ ] Araç bilgisi sorgusunda sorulan parçalar (Ek-4 1. bölüm; kullanıcı sayfa görüntülerini yükleyecek)
- [ ] Hangi hataların kırmızı / sarı olduğu (Ek-4 2–3. bölüm; aynı yükleme)
- [ ] Araçta bulunması zorunlu ekipman listesi (bagaj soruları için)
- [~] U dönüşü ve ani fren: en fazla 3 hamle ve 30 km/sa doğrulandı; alan ölçüsü ve renk grubu Ek-4'ten
- [ ] Motosiklet ve diğer sınıfların sınav manevraları (v2+)
- [ ] Hedef ülkelerin pratik sınav içerikleri (ülke varyantları zamanı geldiğinde)

## Kararlar ve kullanıcı girdileri
- [x] Ehliyet soru uygulamaları indirme: en büyüğü ~1M, diğerleri 100–500 bin
- [x] Manuel + otomatik ikisi de MVP'de
- [x] Uygulama adı en sona bırakıldı (geçici ad: direksiyon-antrenoru)
- [x] Gelecekte motosiklet ve diğer taşıt sınıfları → mimaride baştan taşıt soyutlaması
- [x] Test kullanıcılarını kullanıcı ayarlayacak
- [x] Sınav provası ("Sınav Günü" modu, sahne zinciri, açık dünya yok): araç bilgisi (kaput altı, bagaj) → kontroller → manevra sahneleri (kalkış, yokuş, parklar, U dönüşü, ani fren)
- [x] Çok uzun vadede başka ülkeler için varyantlar → bugünden dil dosyası + ülke paketi yapısı
- [x] Şablon Universal 3D (URP); çarpışma Core'da kendi OBB/çokgen geometrimiz (5 Ara)
- [x] İki görünüm: Hoca = üstten, Pratik/Sınav = kabin + aynalar; Üstten bak Sınav'da kilitli (5 Ara)
- [x] Kabin görünümü günde 2–3 ücretsiz, sonrası ödüllü reklam / premium; reklam ve üyelik talep testinden sonra (5 Ara)
- [x] Yeni özellik fikirleri onaylandı → özellik havuzu bölüm 0 (5 Ara)
- [ ] Tanıdık direksiyon hocası / sürücü kursu var mı?
- [ ] Eklemek istediğin başka manevra / özellik
