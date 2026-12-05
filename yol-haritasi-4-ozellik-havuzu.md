# YOL HARİTASI 4 — Özellik Havuzu (Direksiyon Sınavı Antrenörü)

Tarih: 4 Aralık 2026 · Güncelleme: 5 Aralık 2026 (kabin görünümü + yeni fikirler) · Ana plan: `yol-haritasi-4.md`
Bu belge, ana plana eklenecek fikirleri ve öncelik sırasını tutar. MVP kapsamı değişmez: önce paralel park (üstten + kabin/aynalar) + yokuş kalkış prototipi ve talep testi.

## 0) Yeni fikirler (5 Aralık, kullanıcı onayladı)

### Prototip adayı (Hafta 1'e sığarsa, sığmazsa ilk güncelleme)
1. **Ayna / omuza bakma kontrolü ve hatası:** Kabin görünümünde aynaya ve omuza bakışlar kaydedilir. Geri giderken, kalkışta ve şerit değiştirmede bakmadan hamle yapılırsa hata. Projeyi ayıran özelliğin puanlamaya bağlanması. Renk grubu Ek-4'ten; o zamana kadar `status: dogrulanamadi`.
2. **Hata tekrar videosu (yavaş çekim):** Hata anının son birkaç saniyesi yavaş çekimde, üstten kamerayla tekrar oynar ("Burada direksiyonu erken kırdın"). Core zaten durumu adım adım ürettiği için son N saniyenin kaydını tutmak ucuz.
3. **Canlı hata sayacı:** Ekranda mavi / sarı / kırmızı sayaç; sınavdaki 5 / 2 / 1 eşiğine ne kadar yaklaşıldığı görünür. Eşikler `rules.json`'dan.
4. **Sesli hoca yönergesi:** Hoca balonundaki cümleler sesli de okunur ("Şimdi sağa sinyal ver"). Önceden kaydedilmiş ses dosyaları, metin anahtarıyla aynı kimlik; çalışma anında yapay zekâ maliyeti yok. (Aşağıdaki 4. maddeyi öne çeker.)

### Hemen sonrası (talep testi olumluysa, v1.1)
5. **Zorluk ayarı:** Kolay (geniş alan, yavaş direksiyon) → Gerçek (sınav ölçüleri). Ölçüler manevra verisinde, kod değişmez.
6. **Günün meydan okuması + skor tablosu:** Her gün aynı manevra herkese; en az hamle / en düzgün park. Skor tablosu sunucu gerektirir (ilk aşamada Google Play Games ya da basit bir arka uç; seçim sonra).
7. **Araç bilgisi mini testi:** Tam araç bilgisi sorgusundan önce 5 soruluk kısa test; Ek-4 görüntüleri gelince doldurulur.
8. **İlerleme önerileri:** Hata geçmişine göre "Bugün 2 paralel park, aynaya bakmayı unutma" gibi kişisel öneri (hata günlüğü ve hazırlık yüzdesiyle aynı veriden).

### Daha sonra
9. **Kurs / hoca paneli:** aşağıdaki 9. maddeyle birleşik (B2B, sunucu gerekir).
10. **Hava ve gece:** yağmur, sis, gece farları; görüş ve ayna netliği değişir. Görsel iş fazla, kabin görünümü oturduktan sonra.
11. **Kendi rota kaydı:** Kullanıcı kendi sınav güzergâhındaki manevra sırasını kaydedip tekrar çalışır (gerçek harita yok, sahne zinciri olarak). "Gerçek güzergâh haritası yok" kararıyla çelişmez.

### Claude'un ek önerileri (onay bekliyor)
- **Referans noktası öğretimi:** Hocaların kullandığı işaretler ("dubayı sağ aynanın ortasında görünce kır") kabin görünümünde ayna üstünde gösterilir. Hoca modundan kabine geçişi kolaylaştırır.
- **Hayalet deneme:** Kendi en iyi denemenin yarı saydam aracı yanında oynar; tekrar oynatma kaydıyla aynı veri.
- **Ayna ayarı adımı:** Sürüş öncesi kontrollerde aynaları doğru açıya getirme; yanlış ayarda ayna görüntüsü gerçekten kayar.
- **Paylaşılabilir klip:** Hata tekrar videosundan 10 sn'lik dikey klip dışa aktarımı → TikTok/Reels yayılması.

## 1) Teorik sınav modülü (e-sınav hazırlık)

### Neden mantıklı
- **En büyük talep burada:** Soru uygulamaları 100 bin – 1M indirme alıyor (kullanıcı taraması).
- **Tek uygulamada tüm ehliyet yolculuğu:** Aday önce teorik sınava, sonra direksiyon sınavına hazırlanıyor. Teori ile gelen kullanıcı 1–3 ay sonra direksiyon modülüne geçer → aynı kullanıcıyı uzun süre tutarız, ikinci kez kullanıcı kazanmak gerekmez.
- **Mağaza görünürlüğü (ASO):** "ehliyet sınav soruları" en çok aranan ifadelerden. Uygulama adı/açıklamasında bu ifade olursa simülasyon da keşfedilir. Teori = **müşteri kazanma kapısı**, simülasyon = **ayrıştıran ve para kazandıran kısım**.

### Riskler
- **Kalabalık pazar:** Onlarca soru uygulaması var. Sadece soru koymak bizi ayırmaz.
- **İçerik ve telif:** Başka uygulamalardan veya basılı kaynaklardan soru kopyalanmaz. Sorular MEB müfredatındaki konulara göre **özgün** yazılır; doğruluğu kontrol edilir (mümkünse direksiyon/teorik eğitmen onayı). "Çıkmış soru" iddiası kaynağı belgelenmeden yapılmaz.
- **Kapsam:** Binlerce soru + açıklama büyük iş. Bir kerelik AI destekli üretim + insan kontrolü gerekir.
- **Odak dağılması:** MVP'ye girmez; simülasyon doğrulandıktan sonra.

### Fark yaratacak özellikler
- **Simülasyonlu sorular:** Kendi sürüş motorumuzla (hesap 2D düzlemde, sahne 3D) kavşak geçiş önceliği, sollama, şerit, park yasakları canlı sahne olarak gösterilir ("Bu kavşakta önce kim geçer?" → sahne oynar). Kuralı canlı sahnede gösterir; diğer uygulamalarda yok. **E-sınav kılavuzunda animasyonlu soruya dayanak yok**, bu yüzden "e-sınava hazırlık" diye satılmaz; öğrenme aracı olarak kalır ve önceliği düşük.
- **Akıllı tekrar:** Yanlış yapılan sorular aralıklı tekrar (spaced repetition) ile geri gelir.
- **Gerçek sınav formatında deneme:** 50 soru, 45 dakika, 4 seçenek, 70 puan (35 doğru) geçer, yanlış puan götürmez. Konu dağılımı: Trafik ve Çevre 23, İlk Yardım 12, Araç Tekniği 9, Trafik Adabı 6 (doğrulandı: MEB e-Sınav Kılavuzu 2026).
- **Konu bazlı zayıflık analizi:** Trafik ve Çevre, İlk Yardım, Araç Tekniği, Trafik Adabı → "İlk yardımda zayıfsın" uyarısı.
- **Teori ↔ pratik köprüsü:** "Araç tekniği" soruları ile araç bilgisi sorgusu (kaput altı) aynı içerik havuzunu kullanır.

### Sürüm önerisi
- v1.1: Trafik işaretleri + 1 konu (ör. trafik) ile küçük başlangıç
- v1.2: Tüm konular + deneme sınavı + akıllı tekrar
- Sonra (düşük öncelik): Simülasyonlu sorular

## 2) Ek özellik havuzu (öncelik sırasıyla)

### Yüksek öncelik (tutundurma + satış)
1. **"Sınava hazır mısın?" yüzdesi:** Teori + manevra + araç bilgisi performansından tek bir hazırlık skoru ("Direksiyon sınavına %72 hazırsın"). Kullanıcıyı geri getirir, paylaşılır.
2. **Sınav tarihi + çalışma planı:** Kullanıcı sınav tarihini girer → geri sayım + günlük kısa görev ("Bugün: 2 paralel park + 10 soru") + bildirim. Ehliyet süreci 1–3 ay → bu süre boyunca düzenli kullanım.
3. **Hata günlüğü:** En sık yapılan hatalar ("Park alanına girerken dörtlüleri 4 kez unuttun") → ilgili Hoca moduna tek dokunuş.
4. **Sesli hoca / sesli sınav görevlisi** (hoca yönergesi kısmı prototip adayı, bkz. 0/4): Talimatlar sesli ("Şimdi sağa sinyal ver"); kullanıcı ekrandaki yazıya değil yola odaklanır, gerçekçilik artar. Önceden kaydedilmiş ses dosyaları (çalışma anında yapay zekâ maliyeti yok).

### Orta öncelik
5. **Trafik işaretleri öğrenme:** Kart tekrar + simülasyonda gerçek yol üstünde görme.
6. **Alternatif direksiyon kontrolü:** Ekrandaki direksiyon yerine telefonu çevirerek (jiroskop) yönlendirme — isteğe bağlı.
7. **Sınav günü kontrol listesi:** Kimlik, kurs belgeleri, sınava gelmeden önce yapılacaklar (resmî bilgiye göre).
8. **"Sınavdan geçtim" kutlama kartı:** Gerçek sınavı geçen kullanıcı paylaşılabilir kart oluşturur → ağızdan ağıza yayılma; uygulamaya puan isteme için doğru an.

### Düşük öncelik / sonra
9. **Kurs paneli (B2B):** Direksiyon hocası öğrencilerinin ilerlemesini ve zayıf noktalarını görür. Sunucu gerektirir.
10. **Ehliyet sonrası "yeni sürücü" modülü:** Şehir içi park, otopark çıkışı, otoyol girişi gibi gerçek hayat ipuçları → sınavdan sonra da kullanım (normalde sınavdan sonra kullanıcı ayrılır; bu doğal kabul edilir).
11. **Kaza anında ne yapılır / ilk yardım rehberi:** Teori modülüyle aynı içerikten.

### Akan trafik sahneleri (v1.1 sonrası)
Gerçek sınav akan trafikte yapıldığı için rota üstündeki durumları ayrı kısa sahneler olarak çalıştırır. Kabin görünümü + aynalarla; ayna/omuz kontrolü burada en çok işe yarar:
- **Yayaya yol verme:** yaya geçidinde yavaşlama, durma, yayanın geçmesini bekleme
- **Şerit değiştirme:** ayna + sinyal + kör nokta kontrolü, güvenli boşluk
- **Sinyalli kavşak:** ışığa uyma, dönüşte sinyal ve şerit seçimi
- **Geçiş önceliği:** kavşakta kimin önce geçeceği, işaret ve levhalara uyma
- Hata renkleri (mavi/sarı/kırmızı) Ek-4'ten doğrulanacak; o zamana kadar `durum: dogrulanamadi`.
- Simülasyonlu teori sorularıyla aynı trafik motorunu (Core, 2D düzlem) ve sahne verisini kullanır.

### Bilinçli olarak eklenmeyecekler
- **Topluluk / forum:** Denetim yükü, tek kişiyle yönetilemez.
- **Sınav merkezi bazlı gerçek güzergâh haritaları:** Doğruluk ve güncellik riski yüksek, resmî olmayan bilgi.
- **Gerçek araç markaları ve logoları:** Telif/marka riski.

## 3) Güncellenmiş genel sıra
1. **MVP:** Paralel park (üstten + kabin/aynalar) + yokuş kalkış (manuel/otomatik) → talep testi. Sığarsa: ayna/omuz kontrolü, hata tekrar videosu, canlı hata sayacı, sesli hoca yönergesi
2. **v1.1:** L park, U dönüşü, ani fren, geri geri gitme, araç bilgisi sorgusu + mini test, trafik işaretleri + ilk teori konusu, hata günlüğü, zorluk ayarı, günün meydan okuması + skor tablosu, ilerleme önerileri; kabin günlük sınırı + ödüllü reklam + premium
3. **v1.2:** Sınav Günü modu, akan trafik sahneleri (yaya geçidi, şerit değiştirme, sinyalli kavşak, geçiş önceliği), tüm teori konuları + deneme sınavı + akıllı tekrar, sınav tarihi + çalışma planı, hazırlık yüzdesi, sesli hoca
4. **v1.3+ (düşük öncelik):** Simülasyonlu teori soruları (öğrenme aracı; e-sınav hazırlığı iddiası yok)
5. **v2+:** Motosiklet ve diğer taşıt sınıfları, kurs/hoca paneli, hava/gece, kendi rota kaydı
6. **Çok sonra:** Ülke varyantları

## Doğrulanacaklar
- [x] E-sınav soru sayısı, süre, geçme notu ve konu dağılımı (doğrulandı)
- [~] MEB müfredatındaki teorik konu başlıkları: Trafik ve Çevre (15 konu) ve Trafik Adabı doğrulandı; İlk Yardım ve Araç Tekniği açık
- [ ] Soru içeriği için eğitmen kontrolü imkânı
