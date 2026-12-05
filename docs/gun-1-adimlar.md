# Gün 1 — adım adım kurulum (Unity 6.3 LTS · 6000.3.30f1)

Her adımın sonunda ✅ yaz ya da takıldığın yeri ekran görüntüsüyle gönder.

> **Durum (5 Ara):** Gün 1 2D şablonla bitti. Şablon artık **Universal 3D (URP)** (kabin görünümü + aynalar için). Önce aşağıdaki **Gün 1b**'yi yap. Sıfırdan kurulumda 1–6. bölümler geçerli.

## Gün 1b — 3D şablona geçiş (~30 dk + ilk derleme)
Proje şu an neredeyse boş (yalnız bir kare), o yüzden dönüştürmek yerine yeniden açıyoruz.

1. Unity'yi kapat. Eski klasörü sakla (silme, telefon testi geçene kadar yedek):
   ```powershell
   Rename-Item C:\Dev\direksiyon-antrenoru direksiyon-antrenoru-2d
   ```
   Eski `Assets\` altında kendi yazdığın bir şey (script, sahne) varsa not al; varsayılan dosyalar taşınmaz.
2. Unity Hub › New project › 6000.3.30f1 › şablon: **Universal 3D** (URP) · Ad: `direksiyon-antrenoru` · Konum: `C:\Dev\`. Unity Cloud ve Version Control kapalı.
3. Proje açılınca Unity'yi kapat, eski klasörden Git ve belgeleri kopyala:
   ```powershell
   $eski = "C:\Dev\direksiyon-antrenoru-2d"; $yeni = "C:\Dev\direksiyon-antrenoru"
   Copy-Item -Recurse -Force "$eski\.git" $yeni
   Copy-Item -Force "$eski\.gitignore", "$eski\CLAUDE.md" $yeni
   Copy-Item -Recurse -Force "$eski\docs" $yeni
   ```
   Sonra bu Project'teki güncel `CLAUDE.md`'yi köke, `yol-haritasi-4.md`, `yol-haritasi-4-ozellik-havuzu.md`, `gun-1-adimlar.md`, `gun-2-ilk-prompt.md` ve `devir-notu-ek-arayuz-ve-3d.md`'yi `docs\`'a koy (üzerine yaz).
4. Unity'yi aç. Edit › Preferences › External Tools: External Script Editor **Visual Studio Code** mu bak, **Regenerate project files**'a bas. Package Manager'da **Visual Studio Editor** ≥ 2.0.20 olsun.
5. Android ayarlarını yeniden yap (proje ayarları yeni projeye taşınmadı): 5. bölümdeki adımlar. **Package Name aynı kalsın: `com.bugra.direksiyonantrenoru`**.
6. Sahneye Hierarchy › sağ tık › **3D Object › Cube** ekle (kamera küpü görsün). Build Profiles › Android › **Build And Run**.
7. Telefonda küp görünürse:
   ```powershell
   cd C:\Dev\direksiyon-antrenoru
   git status          # 2D dosyaları silinmiş, 3D dosyaları eklenmiş görünür; Library/ görünmemeli
   git add -A
   git commit -m "Gün 1b: Universal 3D (URP) şablonuna geçiş"
   git push
   ```
8. Her şey çalışıyorsa eski `direksiyon-antrenoru-2d` klasörünü silebilirsin. ✅

## 1. Unity kurulumu ✅
Kurulu: 6000.3.30f1 + Android modülleri. (Unity 6.5 da kuruluysa LTS değil; bu projede kullanma, istersen Hub'dan kaldır.)

- Unity Hub › Installs › 6000.3.30f1 › modüller: **Android Build Support** + altındaki **OpenJDK** ve **Android SDK & NDK Tools** işaretli olsun.
- Visual Studio Community'yi önerirse işareti kaldır (VS Code kullanacağız).

## 2. Proje oluştur
- Unity Hub › New project › şablon: **Universal 3D** (URP)
- Ad: `direksiyon-antrenoru` · Konum: `C:\Dev\` → proje klasörü `C:\Dev\direksiyon-antrenoru`
  - OneDrive dışında olsun (eşitleme `Library/` klasörünü kilitleyip derlemeyi bozabiliyor). Yolda Türkçe karakter ve boşluk da olmasın, Gradle takılabiliyor.
  - `C:\Dev` yoksa önce oluştur: `New-Item -ItemType Directory C:\Dev`
- "Connect to Unity Cloud" ve "Unity Version Control" **kapalı** (Git kullanacağız).

## 3. VS Code bağlantısı
1. VS Code › Extensions › **Unity** (yayıncı: Microsoft) kur. C# Dev Kit ve C# eklentileri otomatik gelir.
2. Unity › Window › Package Manager › **Visual Studio Editor** paketi **2.0.20 veya üstü** olsun (değilse Update).
3. Windows: Edit › Preferences › External Tools / Mac: Unity › Settings › External Tools → External Script Editor: **Visual Studio Code**. Altında **Regenerate project files**'a bas.
4. Kontrol: Assets'te sağ tık › Create › MonoBehaviour Script → çift tıkla → VS Code'da açılmalı, `MonoBehaviour` üzerine gelince açıklama görünmeli.

## 4. Git + GitHub
Dosyaları yerleştir: `unity.gitignore` ve `CLAUDE.md` proje köküne (Assets/ ile aynı klasör), yol haritaları ve `resmi-bilgi-dogrulama.md` `docs\` klasörüne.

PowerShell'de proje kökünde:
```powershell
cd C:\Dev\direksiyon-antrenoru
Move-Item unity.gitignore .gitignore
git init -b main
git add .
git status          # Library/, Temp/, .csproj görünmemeli
git commit -m "Gün 1: Unity 6.3 proje iskeleti (Universal 3D)"
```
GitHub: github.com/new → ad `direksiyon-antrenoru`, **Private**, README/gitignore **ekleme** (boş repo). Sonra:
```powershell
git remote add origin https://github.com/<kullanıcı-adın>/direksiyon-antrenoru.git
git push -u origin main
```
(`gh` CLI varsa tek satır: `gh repo create direksiyon-antrenoru --private --source=. --push`)


## 5. Android ayarları
- File › **Build Profiles** › Android › **Switch Platform**
- Player Settings (Build Profiles içinden):
  - Company Name, Product Name: `Direksiyon Antrenoru`
  - Other Settings › Package Name: `com.bugra.direksiyonantrenoru` (Play Store'da kalıcı, değiştirme)
  - Minimum API Level: varsayılan kalsın (Unity 6.3 en az Android 7.1 / API 25 destekler)
  - Scripting Backend: **IL2CPP**, Target Architectures: **ARM64**
  - Resolution and Presentation › Default Orientation: **Auto Rotation**, altındaki izinli yönlerden yalnız **Landscape Left** ve **Landscape Right** işaretli (Portrait'ler kapalı). Telefon hangi yöne çevrilirse çevrilsin oyun yatay kalır.

## 6. Telefonda ilk çalıştırma
1. Telefon › Ayarlar › Telefon hakkında › **Yapım numarası**na 7 kez dokun → Geliştirici seçenekleri açılır.
2. Geliştirici seçenekleri › **USB hata ayıklama** açık. USB ile bağla, telefondaki "izin ver" sorusunu onayla.
3. Sahneye görünür bir şey ekle: Hierarchy › sağ tık › 3D Object › Cube (ileride aracımız olacak 🙂).
4. File › Build Profiles › Android › Run Device: telefonun görünmeli (Refresh) › **Build And Run**. İlk derleme 5–15 dk sürebilir.
5. Telefonda küp görünürse Gün 1 bitti ✅ → commit + push.

Not: Unity Android emülatörünü desteklemiyor; test gerçek telefonla.

## Takılırsan
- "SDK/NDK bulunamadı": Preferences › External Tools › Android altındaki "installed with Unity" kutuları işaretli olmalı.
- Telefon listede yok: kabloyu veri kablosuyla değiştir, USB modunu "Dosya aktarımı" yap, USB hata ayıklama iznini yeniden ver.
- Gradle hatası: proje yolunda Türkçe karakter/boşluk var mı kontrol et.
- Kurulum `INSTALL_FAILED_USER_RESTRICTED` ile reddedilirse: telefonda Geliştirici seçenekleri › "USB üzerinden yükle" (Install via USB) açık olsun (Gün 1'de bu çözmüştü).
- Yeni proje kurulurken "imza uyuşmuyor" hatası: telefondaki eski uygulamayı kaldırıp yeniden dene.
