# Devir Notu EK — Arayüz, first-person ve 3D kararı (5 Aralık 2026, 01:10)

`devir-notu-son.md` dosyasının devamıdır. Onunla çelişen yerde bu not geçerlidir.

## 1. Konsept güncellemesi: first-person + aynalar (projeyi ayıran özellik)
- Kullanıcının asıl vizyonu: **first-person (kabin) görünüm**, park yaparken **dikiz aynalarına bakıp** hamle yapmak. Rapora göre gerçek sınavda geri görüş kamerası kapalı, park aynalarla yapılıyor; yani bu özellik gerçek becerinin kendisi.
- Karar: **iki görünüm, aynı mantık.**
  - **Hoca modu:** üstten (ortografik) görünüm, hayalet rota ve doğru açı.
  - **Pratik ve Sınav modu:** first-person kabin görünümü; sol, sağ ve iç ayna (ayrı kameralar, düşük çözünürlüklü render texture); "Omuza bak" düğmesi; "Üstten bak" düğmesi (Sınav modunda kilitli).
- Fizik, kural ve puanlama `Core`'da kalır (2D düzlemde hesap); Game katmanı yalnızca kamera/görünüm değiştirir. Kamera modları baştan soyutlanır.

## 2. Teknik karar: proje şablonu 2D değil, **Universal 3D (URP)**
- Kullanıcı Unity projesini **2D şablonla açmış durumda**. Proje boşsa silip **Universal 3D (URP)** ile yeniden açılacak (2D şablonun varsayılan ışık/çizim ayarı 3D kabin için uygun olmayabilir; kesin doğrulanmadı, sonradan dönüştürmek sürtünme çıkarır).
- Yeni projeye eski klasörden `.git`, `.gitignore`, `CLAUDE.md`, `docs/` kopyalanır. Yol: `C:\Dev\direksiyon-antrenoru`.
- Üstten görünüm de 3D sahnede yukarıdan bakan ortografik kamera + sade şekiller (küp, silindir) ile yapılır; asset maliyeti yok.
- CLAUDE.md güncellenmeli: şablon Universal 3D; `Physics2D` yerine çarpışma kontrolü Core'da kendi geometrimizle (2D düzlemde OBB/çokgen); Game katmanı kamera modlarını (üstten, kabin, ayna kameraları) destekler.
- Riskler: first-person için görsel iş artar (kabin, sokak, park halindeki araçlar); ücretsiz düşük poligonlu paketler (lisansı kontrol edilerek) kullanılacak. Üç ayna = üç ek kamera; düşük çözünürlük + telefonda erken performans testi (Gün 5) şart.

## 3. Arayüz referansı (Design sayfası, 3 ekran, yatay telefon 844×390)
Bağlantı (yalnızca kullanıcıya özel): https://claude.ai/artifact/WHARXDY36zHViLWFHHrpZK
Kullanıcı ekran görüntülerini ayrıca bu Project'e yükleyecek.

- **Ana menü:** Sol: başlık "Sınava hazır ol.", Manuel/Otomatik vites seçici, Ayarlar, İlerleme. Sağ 2×2 kart: Hoca modu (önerilen, vurgulu), Pratik modu, Sınav modu, Sınav Günü (kilitli, premium).
- **Üstten sürüş ekranı (Hoca modu):** Sol altta direksiyon, sağ altta debriyaj/fren/gaz pedalları (basılma oranı görünür), sağ üstte sol sinyal / sağ sinyal / dörtlü / el freni, sağda vites şeridi (1 / N / R), üst orta hız + devir + vites göstergesi, hoca balonu ("Arka tampon dubaya hizalanınca direksiyonu tam sağa kır"), sol üstte duraklat + manevra adı.
- **Kabin görünümü (Pratik/Sınav):** Ön cam, A sütunları, torpido, sol/sağ/iç ayna, direksiyon simidi (sürüklenerek çevrilir), aynı pedal ve düğmeler, "Omuza bak" ve "Üstten bak" düğmeleri, üstte sağda vites (1 / N / R).
- Stil: koyu lacivert zemin, amber vurgu (#FBBF24), sade düz renkler; hata renkleri sınavdaki gibi mavi/sarı/kırmızı. Otomatik modda debriyaj ve devir göstergesi gizlenir, vites D / N / R / P. Solak ayarında yerleşim aynalanır. Dokunma hedefleri en az 44px. Metinler dil dosyasında.
- Uygulama adı hâlâ geçici.

## 4. Gelir modeli güncellemesi
- Kabin (first-person) görünümü **sınırlı ücretsiz**: günde 2–3 deneme. Fazlası için ödüllü reklam; sınırsız kullanım üyelik/premium. Tamamen kilitlemek yerine herkesin görmesi yayılmayı (video, paylaşım) artırır.
- Reklam SDK'sı (AdMob benzeri) ve üyelik **talep testinden sonra** eklenir; prototipe girmez.

## 5. Güncellenmiş Hafta 1 planı (first-person öne alındı)
- Gün 1: şablonu 3D yap, VS Code bağlantısı, Git, telefonda boş sahne.
- Gün 2: Core: bisiklet modeli, motor, debriyaj, birim testleri (Opus ile planla).
- Gün 3: Sade şekillerle üstten görünüm, araç hareketi, dubalar, çarpışma.
- Gün 4: Kontroller: direksiyon, pedallar, vites, sinyal (çoklu dokunma).
- Gün 5: Paralel park puanlaması + kabin kamerası ve aynalar; telefonda performans testi.
- Gün 6–7: Ses, "his" ayarı, video çekimi (talep testi).

## 6. Hatırlatmalar (önceki notlardan açık kalanlar)
- Ehliyet App'e yapıştırılacak: şablon 3D; CLAUDE.md, Gün 1 adımları ve plan buna göre güncellensin; plan belgelerine "kabin görünümü + aynalar" ve "akan trafik sahneleri (yayaya yol verme dahil)" eklensin.
- Ek-4 formu MEB'den indirilip görüntüleri yüklenecek (kırmızı/sarı hata listesi, araç bilgisi soruları).
