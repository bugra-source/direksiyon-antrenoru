# Gün 2 — Claude Code'a verilecek ilk istem (Core: araç fiziği)

Hazırlık: Gün 1b (3D şablona geçiş) bitmiş olsun. VS Code'da proje klasörünü aç, Claude Code'da **yeni oturum**, **Plan modu** (Shift+Tab ile geç), model **Opus 5.5**. Önce `git status` temiz olsun.

---

Gün 2: Core araç fiziği. Önce CLAUDE.md'yi, docs/yol-haritasi-4.md'yi (özellikle "Fizik", "Teknoloji ve mimari", "İki görünüm" ve "Puanlama") ve docs/devir-notu-ek-arayuz-ve-3d.md'yi oku. Henüz kod yazma, sadece plan çıkar.

Hedef: Unity sahnesi olmadan, birim testleriyle doğrulanmış `Ehliyet.Core`: bisiklet modeli, motor, debriyaj, vites kutusu (manuel + otomatik). Sahne, kamera, kontroller ve çarpışma bu planda yok (Gün 3–5). Core görünümden bağımsız olmalı: aynı Core hem üstten (Hoca) hem kabin (Pratik/Sınav) görünümünü besleyecek.

Planın şunları kapsamasını istiyorum:
1. **Klasör ve assembly yapısı:** CLAUDE.md'deki yapıya göre `Ehliyet.Core` (noEngineReferences), `Ehliyet.Game`, `Ehliyet.Core.Tests` asmdef'leri ve Newtonsoft paketi. Unity editöründe benim yapmam gereken adımları numaralı yaz.
2. **Core tasarımı:** taşıt arayüzü ve taşıt tanımı (boyut, dingil mesafesi, azami direksiyon açısı, şanzıman tipi), bisiklet (Ackermann) modeli, motor (rölanti, stop), debriyaj (kavrama noktası), vites kutusu (manuel 1/N/R, otomatik D/N/R/P, sürünme), `Step(dt, inputs)` imzası, araç durumu (konum, yön, hız, devir). Gün 3'teki OBB çarpışması için araç dikdörtgenini verecek yapı.
3. **Veri dosyaları:** `b-manual.json` ve `b-automatic.json` taşıt tanımları. Her sabitin `source` ve `status` alanı olsun (dogrulandi / eski_metin / dogrulanamadi). Koda sabit sayı gömme.
4. **Test planı:** hangi birim testleri yazılacak (ör. düz gitme, tam direksiyonda dönüş yarıçapı, geri gitme, rölantide devir, debriyaj hızlı bırakılınca stop, otomatikte sürünme, N'de tork iletilmemesi).
5. **Adımlara bölünmüş uygulama sırası:** her adım sonunda Unity'de derlensin, testler geçsin, commit atılsın. Küçük adımlar olsun.
6. **Riskler ve bana sorman gereken kararlar.**

Planı onaylayana kadar dosya oluşturma.
