# YOL HARİTASI 4 — Özellik Havuzu (Direksiyon Sınavı Antrenörü)

Tarih: 4 Aralık 2026 · Ana plan: `yol-haritasi-4.md`
Bu belge, ana plana eklenecek fikirleri ve öncelik sırasını tutar. MVP kapsamı değişmez: önce paralel park + yokuş kalkış prototipi ve talep testi.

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
- **Simülasyonlu sorular:** Kendi 2D sürüş motorumuzla kavşak geçiş önceliği, sollama, şerit, park yasakları canlı sahne olarak gösterilir ("Bu kavşakta önce kim geçer?" → sahne oynar). E-sınavdaki animasyonlu sorulara en iyi hazırlık; diğer uygulamalarda yok.
- **Akıllı tekrar:** Yanlış yapılan sorular aralıklı tekrar (spaced repetition) ile geri gelir.
- **Gerçek sınav formatında deneme:** soru sayısı, süre ve geçme notu resmî kurala göre (ör. 50 soru, 35 doğru — resmî kaynaktan doğrulanacak), konu dağılımı resmî dağılıma göre (doğrulanacak).
- **Konu bazlı zayıflık analizi:** Trafik, ilk yardım, motor/araç tekniği, trafik adabı → "İlk yardımda zayıfsın" uyarısı.
- **Teori ↔ pratik köprüsü:** "Araç tekniği" soruları ile araç bilgisi sorgusu (kaput altı) aynı içerik havuzunu kullanır.

### Sürüm önerisi
- v1.1: Trafik işaretleri + 1 konu (ör. trafik) ile küçük başlangıç
- v1.2: Tüm konular + deneme sınavı + akıllı tekrar
- v1.3: Simülasyonlu sorular

## 2) Ek özellik havuzu (öncelik sırasıyla)

### Yüksek öncelik (tutundurma + satış)
1. **"Sınava hazır mısın?" yüzdesi:** Teori + manevra + araç bilgisi performansından tek bir hazırlık skoru ("Direksiyon sınavına %72 hazırsın"). Kullanıcıyı geri getirir, paylaşılır.
2. **Sınav tarihi + çalışma planı:** Kullanıcı sınav tarihini girer → geri sayım + günlük kısa görev ("Bugün: 2 paralel park + 10 soru") + bildirim. Ehliyet süreci 1–3 ay → bu süre boyunca düzenli kullanım.
3. **Hata günlüğü:** En sık yapılan hatalar ("Park alanına girerken dörtlüleri 4 kez unuttun") → ilgili Hoca moduna tek dokunuş.
4. **Sesli hoca / sesli sınav görevlisi:** Talimatlar sesli ("Şimdi sağa sinyal ver"); kullanıcı ekrandaki yazıya değil yola odaklanır, gerçekçilik artar. Önceden kaydedilmiş ses dosyaları (çalışma anında yapay zekâ maliyeti yok).

### Orta öncelik
5. **Trafik işaretleri öğrenme:** Kart tekrar + simülasyonda gerçek yol üstünde görme.
6. **Alternatif direksiyon kontrolü:** Ekrandaki direksiyon yerine telefonu çevirerek (jiroskop) yönlendirme — isteğe bağlı.
7. **Sınav günü kontrol listesi:** Kimlik, kurs belgeleri, sınava gelmeden önce yapılacaklar (resmî bilgiye göre).
8. **"Sınavdan geçtim" kutlama kartı:** Gerçek sınavı geçen kullanıcı paylaşılabilir kart oluşturur → ağızdan ağıza yayılma; uygulamaya puan isteme için doğru an.

### Düşük öncelik / sonra
9. **Kurs paneli (B2B):** Direksiyon hocası öğrencilerinin ilerlemesini ve zayıf noktalarını görür. Sunucu gerektirir.
10. **Ehliyet sonrası "yeni sürücü" modülü:** Şehir içi park, otopark çıkışı, otoyol girişi gibi gerçek hayat ipuçları → sınavdan sonra da kullanım (normalde sınavdan sonra kullanıcı ayrılır; bu doğal kabul edilir).
11. **Kaza anında ne yapılır / ilk yardım rehberi:** Teori modülüyle aynı içerikten.

### Bilinçli olarak eklenmeyecekler
- **Topluluk / forum:** Denetim yükü, tek kişiyle yönetilemez.
- **Sınav merkezi bazlı gerçek güzergâh haritaları:** Doğruluk ve güncellik riski yüksek, resmî olmayan bilgi.
- **Gerçek araç markaları ve logoları:** Telif/marka riski.

## 3) Güncellenmiş genel sıra
1. **MVP:** Paralel park + yokuş kalkış (manuel/otomatik) → talep testi
2. **v1.1:** L park, U dönüşü, ani fren, geri geri gitme, araç bilgisi sorgusu, trafik işaretleri + ilk teori konusu, hata günlüğü
3. **v1.2:** Sınav Günü modu, tüm teori konuları + deneme sınavı + akıllı tekrar, sınav tarihi + çalışma planı, hazırlık yüzdesi, sesli hoca
4. **v1.3:** Simülasyonlu teori soruları
5. **v2+:** Motosiklet ve diğer taşıt sınıfları, kurs paneli
6. **Çok sonra:** Ülke varyantları

## Doğrulanacaklar
- [ ] E-sınav soru sayısı, süre, geçme notu ve konu dağılımı (resmî kaynak)
- [ ] MEB müfredatındaki teorik konu başlıkları
- [ ] Soru içeriği için eğitmen kontrolü imkânı
