# ÇevikPos tanıtım sitesi (cevikpos.com)

> **Panel ve hata rehberi:** [PANEL-REHBERI.md](PANEL-REHBERI.md) (hangi ekranda ne var, veri nerede, hata çıkınca hangi dosyaya bakılır)

ASP.NET Core 10 (Razor Pages). Ek NuGet paketi ve veritabanı yok; ayarlar JSON dosyasında tutulur.

- **Ana sayfa** `/`: ayarlardan sunucuda üretilir.
- **Web çözümleri** `/web-cozumleri` ve **ürün sayfaları** `/urunler/{kısa-kod}`: Google'da ayrı ayrı bulunsunlar diye; yapısal veri (JSON-LD), sitemap.xml'e otomatik eklenir.
- **SEO:** her sayfada canonical, Open Graph görseli (`wwwroot/img/og.png`), Organization şeması. Search Console doğrulama kodu panelde Marka ve SEO sayfasından girilir.
- **Yönetim paneli** `/yonetim`: marka/logo/SEO, giriş bölümü, ürünler (ekle, sırala, gizle, sil, renk, ikon, logo), web çözümleri (hizmetler), bölüm metinleri, iletişim, yedekler, şifre.
- **Bölüm düzeni** `/yonetim/duzen`: ana sayfa bölümlerinin sırası ve gizlenmesi (giriş hep üstte; ürünler ve iletişim taşınır ama gizlenmez). Yeni bölüm eklenebilir: düz metin, kartlar, sıkça sorulanlar, görsel + metin; isteğe bağlı düğme ve üst menü bağlantısı. Üst menü bu sırayı izler. Yeni bölüm gizli eklenir, hazır olunca gösterilir.

```
Program.cs                 uygulama, güvenlik başlıkları, oturum
Models/SiteAyarlari.cs     sayfadaki bütün ayarlar ve varsayılan içerik
Services/                  ayar deposu (JSON + yedek), yönetici hesabı, görsel yükleme, yardımcılar
Pages/Index.cshtml         ana sayfa
Pages/Yonetim/             yönetim paneli sayfaları
wwwroot/                   CSS, JS, favicon, İadeGo logosu
App_Data/                  ÇALIŞMA VERİSİ (yayın paketine girmez, git'e girmez)
  ayarlar.json             site ayarları
  yedekler/                her kayıttan önceki hâl (son 30)
  yonetici.json            yönetici kullanıcı adı + şifre özeti (PBKDF2)
  kurulum-kodu.txt         ilk kurulum kodu (hesap oluşunca silinir)
  yuklenen/                yüklenen logolar
  anahtarlar/              oturum çerezi anahtarları
```

## Yerelde çalıştırma
```
dotnet run --urls http://localhost:5300
```
İlk açılışta `/yonetim` kurulum sayfasına gider; kod `App_Data/kurulum-kodu.txt` dosyasındadır.

## Yayına alma (Plesk, Windows/IIS)
**Otomatik:** `main` dalına her push'ta `.github/workflows/yayin.yml` siteyi derler ve FTPS ile `httpdocs`'a yükler
(önce `app_offline.htm` koyar, sonra dosyaları yükler, en sonda onu siler). Gerekli secret: `FTP_PASSWORD`.

**İlk kurulum:**
1. Sunucuda **ASP.NET Core 10 Hosting Bundle** kurulu olmalı (Plesk → Araçlar ve Ayarlar → Güncellemeler → ASP.NET Core).
2. İlk yükleme otomatik ya da elle: `dotnet publish -c Release -o yayin -p:UseAppHost=false`; `yayin` klasörünün **içeriği** cevikpos.com `httpdocs` klasörüne.
3. Uygulama havuzu kullanıcısına `httpdocs/App_Data` klasörü için **yazma izni** verin (Plesk → Dosya Yöneticisi → İzinler).
4. `https://cevikpos.com/yonetim` adresini açın; kurulum kodunu Plesk Dosya Yöneticisi'nde `App_Data/kurulum-kodu.txt` içinden alıp hesabı oluşturun.

Güncelleme yüklerken `App_Data` klasörünü **silmeyin, üzerine yazmayın**: ayarlar, şifre ve logolar oradadır.
Yayın paketinde `App_Data` bulunmaz; normal yükleme onu bozmaz.

## Güvenlik notları
- Panel girişinde 5 hatalı denemeden sonra o IP 15 dakika kilitlenir.
- Şifre değişince diğer cihazlardaki oturumlar kapanır.
- Görsel olarak yalnızca PNG/JPG/WebP kabul edilir (dosya içeriğinden kontrol edilir, en fazla 2 MB); SVG kabul edilmez.
- Panel sayfaları arama motorlarına kapalıdır (`noindex`) ve önbelleğe alınmaz.

## KVKK ve gizlilik
- `/kvkk` (KVKK Aydınlatma Metni) ve `/gizlilik` (Gizlilik ve Çerez Politikası): alt bilgide ve site haritasında. Metinler `Services/YasalMetin.cs` içinde.
- Veri sorumlusu, KVKK e-postası ve yazılı başvuru adresi panelde **İletişim → Yasal bilgiler**'den girilir (boşsa marka adı ve iletişim bilgileri kullanılır).
