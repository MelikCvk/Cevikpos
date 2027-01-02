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

## Nereyi değiştireceğim?

Dosya ve satırı gösterir; bağlantıya basınca GitHub o satırı açar. Burada yoksa ekranda gördüğünüz yazıyı sayfada aratın (Ctrl+F): [Satır satır harita](#satır-satır-harita) bütün ekranları, tabloları ve işlemleri listeler.

| Değiştirmek istediğim | Yeri |
|---|---|
| Renkler | [style.css:5](wwwroot/assets/style.css#L5 ":root {") |
| Panelin renkleri | [yonetim.css:2](wwwroot/assets/yonetim.css#L2 ":root {") |
| Üst menü | [_Site.cshtml:107](Pages/Shared/_Site.cshtml#L107 "id=&quot;menu&quot;") |
| Alt bilgi (footer) | [_Site.cshtml:152](Pages/Shared/_Site.cshtml#L152 "<footer class=&quot;alt&quot;>") |
| Ana sayfa: giriş bölümü | [Index.cshtml:66](Pages/Index.cshtml#L66 "<section class=&quot;giris&quot;"), yazısı Panel > Giriş bölümü |
| Ana sayfa: ürünler | [Index.cshtml:201](Pages/Index.cshtml#L201 "id=&quot;urunler&quot;"), içeriği Panel > Ürünler |
| Ana sayfa: web çözümleri | [Index.cshtml:255](Pages/Index.cshtml#L255 "id=&quot;hizmetler&quot;") |
| Ana sayfa: projeler | [Index.cshtml:304](Pages/Index.cshtml#L304 "id=&quot;projeler&quot;") |
| Ana sayfa: süreç | [Index.cshtml:344](Pages/Index.cshtml#L344 "id=&quot;surec&quot;") |
| Ana sayfa: neden biz | [Index.cshtml:381](Pages/Index.cshtml#L381 "id=&quot;neden&quot;") |
| Ana sayfa: iletişim | [Index.cshtml:412](Pages/Index.cshtml#L412 "id=&quot;iletisim&quot;") |
| Bölümlerin varsayılan sırası | [Duzen.cs:44](Models/Duzen.cs#L44 "Hazirlar =") |
| Ürünlerin ilk içeriği | [SiteAyarlari.cs:128](Models/SiteAyarlari.cs#L128 "List<Urun> Varsayilanlar()") |
| Çözüm sayfalarının metinleri (/cozumler) | [Cozum.cs:25](Models/Cozum.cs#L25 "IReadOnlyList<Cozum> Hepsi") |
| Ürün sayfalarının Google başlıkları | [Cozum.cs:218](Models/Cozum.cs#L218 "[&quot;iadego&quot;] = new") |
| İlk blog yazıları | `Models/BlogVarsayilanlari.cs` |
| KVKK metni | [YasalMetin.cs:15](Services/YasalMetin.cs#L15 "string Kvkk(") |
| Gizlilik metni | [YasalMetin.cs:74](Services/YasalMetin.cs#L74 "string Gizlilik(") |
| İkonlar | [Ikonlar.cs:8](Services/Ikonlar.cs#L8 "Liste =") |
| Panelin sol menüsü | [_YonetimDuzeni.cshtml:3](Pages/Shared/_YonetimDuzeni.cshtml#L3 "var menu =") |
| Paneldeki “Nasıl yapılır?” notları | [PanelNotlari.cs:15](Services/PanelNotlari.cs#L15 "Isler =") |
| Yüklenen görselin boyut sınırı | [GorselYukleyici.cs:11](Services/GorselYukleyici.cs#L11 "AzamiBoyut") |
| Girişte kilit süresi | [YoneticiDeposu.cs:18](Services/YoneticiDeposu.cs#L18 "KilitSuresi") |

### Hata nerede?

Belirtiye göre arıza tablosu: [PANEL-REHBERI.md, 2. bölüm](PANEL-REHBERI.md#2-sorun-var-nereye-bakayım).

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

## Satır satır harita

Bu bölümü `python3 araclar/rehber.py` koddan yazar; elle düzenlenmez. Başlığa basınca açılır.

<details>
<summary><b>Sayfalar: ekranda ne yazıyor, hangi satırda</b></summary>

<!-- otomatik:sayfalar Pages -->

| Adres | Sayfa adı | Görünüm | İşlemler | Ekrandaki başlıklar | Alanlar, düğmeler, sütunlar |
|---|---|---|---|---|---|
| `/blog` |  | [Blog.cshtml](Pages/Blog.cshtml#L1) · [kod](Pages/Blog.cshtml.cs#L1) | [OnGet](Pages/Blog.cshtml.cs#L11) |  |  |
| `/blog/{kod}` |  | [BlogYazisi.cshtml](Pages/BlogYazisi.cshtml#L1) · [kod](Pages/BlogYazisi.cshtml.cs#L1) | [OnGet](Pages/BlogYazisi.cshtml.cs#L13) | [Diğer yazılar](Pages/BlogYazisi.cshtml#L91) |  |
| `/cozumler/{kod}` |  | [Cozum.cshtml](Pages/Cozum.cshtml#L1) · [kod](Pages/Cozum.cshtml.cs#L1) | [OnGet](Pages/Cozum.cshtml.cs#L14) | [Neler yapıyoruz?](Pages/Cozum.cshtml#L65) · [Canlı örnek](Pages/Cozum.cshtml#L79) |  |
| `/gizlilik` | Gizlilik ve Çerez Politikası | [Gizlilik.cshtml](Pages/Gizlilik.cshtml#L1) · [kod](Pages/Gizlilik.cshtml.cs#L1) | [OnGet](Pages/Gizlilik.cshtml.cs#L9) | [Gizlilik ve Çerez Politikası](Pages/Gizlilik.cshtml#L35) |  |
| `/hata` | ÇevikPos | [Hata.cshtml](Pages/Hata.cshtml#L1) · [kod](Pages/Hata.cshtml.cs#L1) | [OnGet](Pages/Hata.cshtml.cs#L11), [OnPost](Pages/Hata.cshtml.cs#L12) |  |  |
| `/` |  | [Index.cshtml](Pages/Index.cshtml#L1) · [kod](Pages/Index.cshtml.cs#L1) | [OnGet](Pages/Index.cshtml.cs#L13) |  |  |
| `/kvkk` | KVKK Aydınlatma Metni | [Kvkk.cshtml](Pages/Kvkk.cshtml#L1) · [kod](Pages/Kvkk.cshtml.cs#L1) | [OnGet](Pages/Kvkk.cshtml.cs#L9) | [KVKK Aydınlatma Metni](Pages/Kvkk.cshtml#L35) |  |
| parça |  | [_Metin.cshtml](Pages/Shared/_Metin.cshtml#L1) |  | [Sık sorulanlar](Pages/Shared/_Metin.cshtml#L18) |  |
| parça |  | [_OzelBolum.cshtml](Pages/Shared/_OzelBolum.cshtml#L1) |  |  |  |
| parça |  | [_PanelNotlari.cshtml](Pages/Shared/_PanelNotlari.cshtml#L1) |  |  |  |
| parça |  | [_Proje.cshtml](Pages/Shared/_Proje.cshtml#L1) |  |  |  |
| parça |  | [_Site.cshtml](Pages/Shared/_Site.cshtml#L1) |  |  |  |
| parça |  | [_UygulamaBas.cshtml](Pages/Shared/_UygulamaBas.cshtml#L1) |  |  |  |
| parça |  | [_UygulamaPerde.cshtml](Pages/Shared/_UygulamaPerde.cshtml#L1) |  |  |  |
| parça | ÇevikPos Yönetim | [_YonetimDuzeni.cshtml](Pages/Shared/_YonetimDuzeni.cshtml#L1) |  |  | [Uygulamayı yükle](Pages/Shared/_YonetimDuzeni.cshtml#L62) · [Çıkış (…)](Pages/Shared/_YonetimDuzeni.cshtml#L65) |
| parça | ÇevikPos Yönetim | [_YonetimSade.cshtml](Pages/Shared/_YonetimSade.cshtml#L1) |  |  |  |
| `/urunler/{id}` |  | [UrunSayfasi.cshtml](Pages/UrunSayfasi.cshtml#L1) · [kod](Pages/UrunSayfasi.cshtml.cs#L1) | [OnGet](Pages/UrunSayfasi.cshtml.cs#L14) | [(!string.IsNullOrWhiteSpace(u.Kisa))](Pages/UrunSayfasi.cshtml#L80) · [ile neler yapabilirsiniz?](Pages/UrunSayfasi.cshtml#L112) · [İşinize yarayabilecek diğer uygulamalar](Pages/UrunSayfasi.cshtml#L135) |  |
| `/urunler` |  | [Urunler.cshtml](Pages/Urunler.cshtml#L1) · [kod](Pages/Urunler.cshtml.cs#L1) | [OnGet](Pages/Urunler.cshtml.cs#L12) |  |  |
| `/web-cozumleri` | Web Sitesi Kurulumu ve Özel Web Yazılımı | [WebCozumleri.cshtml](Pages/WebCozumleri.cshtml#L1) · [kod](Pages/WebCozumleri.cshtml.cs#L1) | [OnGet](Pages/WebCozumleri.cshtml.cs#L11) | [İhtiyacınıza göre uçtan uca çözüm](Pages/WebCozumleri.cshtml#L89) · [Aklınızdaki sorular](Pages/WebCozumleri.cshtml#L154) |  |
| `/yonetim/blog` | Blog | [Blog.cshtml](Pages/Yonetim/Blog.cshtml#L1) · [kod](Pages/Yonetim/Blog.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Blog.cshtml.cs#L20), [OnPost](Pages/Yonetim/Blog.cshtml.cs#L22), [OnPostGorunurluk](Pages/Yonetim/Blog.cshtml.cs#L35), [OnPostSil](Pages/Yonetim/Blog.cshtml.cs#L49) | [Yazılar](Pages/Yonetim/Blog.cshtml#L20) · [Blog sayfası](Pages/Yonetim/Blog.cshtml#L55) | [Sil](Pages/Yonetim/Blog.cshtml#L45) · [&lt;input type="checkbox" Blogu sitede göster (menü, alt…](Pages/Yonetim/Blog.cshtml#L56) · [Menü adı](Pages/Yonetim/Blog.cshtml#L59) · [Sayfa başlığı](Pages/Yonetim/Blog.cshtml#L64) · [Açıklama](Pages/Yonetim/Blog.cshtml#L70) · [Kaydet](Pages/Yonetim/Blog.cshtml#L75) |
| `/yonetim/blogyazi/{kod?}` |  | [BlogYazi.cshtml](Pages/Yonetim/BlogYazi.cshtml#L1) · [kod](Pages/Yonetim/BlogYazi.cshtml.cs#L1) | [OnGet](Pages/Yonetim/BlogYazi.cshtml.cs#L16), [OnPost](Pages/Yonetim/BlogYazi.cshtml.cs#L26) | [Yazı](Pages/Yonetim/BlogYazi.cshtml#L11) · [Yayın](Pages/Yonetim/BlogYazi.cshtml#L36) | [&lt;input type="checkbox" Sitede göster](Pages/Yonetim/BlogYazi.cshtml#L50) · [Kaydet](Pages/Yonetim/BlogYazi.cshtml#L57) |
| `/yonetim/bolumler` | Bölüm metinleri | [Bolumler.cshtml](Pages/Yonetim/Bolumler.cshtml#L1) · [kod](Pages/Yonetim/Bolumler.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Bolumler.cshtml.cs#L16), [OnPost](Pages/Yonetim/Bolumler.cshtml.cs#L22) | [Ürünler bölümü](Pages/Yonetim/Bolumler.cshtml#L13) · [Teknoloji şeridi](Pages/Yonetim/Bolumler.cshtml#L52) · [Nasıl çalışıyoruz bölümü](Pages/Yonetim/Bolumler.cshtml#L66) · [Adımlar](Pages/Yonetim/Bolumler.cshtml#L84) · [Neden bölümü](Pages/Yonetim/Bolumler.cshtml#L101) · [Maddeler](Pages/Yonetim/Bolumler.cshtml#L119) · [İletişim bölümü](Pages/Yonetim/Bolumler.cshtml#L153) | [Kaydet](Pages/Yonetim/Bolumler.cshtml#L172) |
| `/yonetim/cikis` |  | [Cikis.cshtml](Pages/Yonetim/Cikis.cshtml#L1) · [kod](Pages/Yonetim/Cikis.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Cikis.cshtml.cs#L10), [OnPost](Pages/Yonetim/Cikis.cshtml.cs#L12) |  |  |
| `/yonetim/duzen` | Bölüm düzeni | [Duzen.cshtml](Pages/Yonetim/Duzen.cshtml#L1) · [kod](Pages/Yonetim/Duzen.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Duzen.cshtml.cs#L17), [OnPostTasi](Pages/Yonetim/Duzen.cshtml.cs#L27), [OnPostGorunurluk](Pages/Yonetim/Duzen.cshtml.cs#L39), [OnPostEkle](Pages/Yonetim/Duzen.cshtml.cs#L52), [OnPostSil](Pages/Yonetim/Duzen.cshtml.cs#L79) | [Yeni bölüm ekle](Pages/Yonetim/Duzen.cshtml#L73) | [Sil](Pages/Yonetim/Duzen.cshtml#L58) · [Bölüm türü](Pages/Yonetim/Duzen.cshtml#L75) · [+ Bölümü ekle](Pages/Yonetim/Duzen.cshtml#L83) |
| `/yonetim/genel` | Marka ve SEO | [Genel.cshtml](Pages/Yonetim/Genel.cshtml#L1) · [kod](Pages/Yonetim/Genel.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Genel.cshtml.cs#L17), [OnPost](Pages/Yonetim/Genel.cshtml.cs#L19) | [Logo](Pages/Yonetim/Genel.cshtml#L13) · [Marka adı](Pages/Yonetim/Genel.cshtml#L40) · [Arama motorları (SEO)](Pages/Yonetim/Genel.cshtml#L57) | [Yeni logo yükle](Pages/Yonetim/Genel.cshtml#L26) · [&lt;input type="checkbox" Logoyu kaldır, geçici logoya dön](Pages/Yonetim/Genel.cshtml#L32) · [&lt;input type="checkbox" Logonun yanında marka adını göster](Pages/Yonetim/Genel.cshtml#L36) · [Kaydet](Pages/Yonetim/Genel.cshtml#L79) |
| `/yonetim/hizmetler` | Web çözümleri | [Hizmetler.cshtml](Pages/Yonetim/Hizmetler.cshtml#L1) · [kod](Pages/Yonetim/Hizmetler.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Hizmetler.cshtml.cs#L16), [OnPost](Pages/Yonetim/Hizmetler.cshtml.cs#L22) | [Bölüm](Pages/Yonetim/Hizmetler.cshtml#L13) · [Teklif düğmesi](Pages/Yonetim/Hizmetler.cshtml#L34) · [Hizmetler](Pages/Yonetim/Hizmetler.cshtml#L56) · [Sık sorulan sorular](Pages/Yonetim/Hizmetler.cshtml#L91) | [&lt;input type="checkbox" Bölümü sitede göster](Pages/Yonetim/Hizmetler.cshtml#L14) · [Kaydet](Pages/Yonetim/Hizmetler.cshtml#L107) |
| `/yonetim/iletisim` | İletişim | [Iletisim.cshtml](Pages/Yonetim/Iletisim.cshtml#L1) · [kod](Pages/Yonetim/Iletisim.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Iletisim.cshtml.cs#L13), [OnPost](Pages/Yonetim/Iletisim.cshtml.cs#L15) | [WhatsApp](Pages/Yonetim/Iletisim.cshtml#L12) · [Telefon, e-posta ve adres](Pages/Yonetim/Iletisim.cshtml#L34) · [Sosyal medya](Pages/Yonetim/Iletisim.cshtml#L57) · [Yasal bilgiler (KVKK)](Pages/Yonetim/Iletisim.cshtml#L75) | [Kaydet](Pages/Yonetim/Iletisim.cshtml#L101) |
| `/yonetim` | Genel bakış | [Index.cshtml](Pages/Yonetim/Index.cshtml#L1) · [kod](Pages/Yonetim/Index.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Index.cshtml.cs#L12) | [Yayından önce tamamlanması önerilenler](Pages/Yonetim/Index.cshtml#L30) · [Ne yapmak istiyorsunuz?](Pages/Yonetim/Index.cshtml#L41) |  |
| `/yonetim/kurulum` | İlk kurulum | [Kurulum.cshtml](Pages/Yonetim/Kurulum.cshtml#L1) · [kod](Pages/Yonetim/Kurulum.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Kurulum.cshtml.cs#L16), [OnPost](Pages/Yonetim/Kurulum.cshtml.cs#L18) | [İlk kurulum](Pages/Yonetim/Kurulum.cshtml#L7) | [Kurulum kodu](Pages/Yonetim/Kurulum.cshtml#L20) · [Kullanıcı adı](Pages/Yonetim/Kurulum.cshtml#L24) · [Şifre](Pages/Yonetim/Kurulum.cshtml#L28) · [Şifre (tekrar)](Pages/Yonetim/Kurulum.cshtml#L33) · [Hesabı oluştur](Pages/Yonetim/Kurulum.cshtml#L36) |
| `/yonetim/oturum` | Giriş | [Oturum.cshtml](Pages/Yonetim/Oturum.cshtml#L1) · [kod](Pages/Yonetim/Oturum.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Oturum.cshtml.cs#L14), [OnPost](Pages/Yonetim/Oturum.cshtml.cs#L17) | [Yönetim paneline giriş](Pages/Yonetim/Oturum.cshtml#L7) | [Kullanıcı adı](Pages/Yonetim/Oturum.cshtml#L18) · [Şifre](Pages/Yonetim/Oturum.cshtml#L22) · [Giriş yap](Pages/Yonetim/Oturum.cshtml#L25) |
| `/yonetim/ozelbolum/{id}` | Özel bölüm | [OzelBolum.cshtml](Pages/Yonetim/OzelBolum.cshtml#L1) · [kod](Pages/Yonetim/OzelBolum.cshtml.cs#L1) | [OnGet](Pages/Yonetim/OzelBolum.cshtml.cs#L20), [OnPost](Pages/Yonetim/OzelBolum.cshtml.cs#L29) | [Bölüm](Pages/Yonetim/OzelBolum.cshtml#L15) · [Görsel](Pages/Yonetim/OzelBolum.cshtml#L38) · [Düğme (isteğe bağlı)](Pages/Yonetim/OzelBolum.cshtml#L83) | [Kısa ad (bölüm başında ve üst menüde)](Pages/Yonetim/OzelBolum.cshtml#L18) · [Başlık](Pages/Yonetim/OzelBolum.cshtml#L22) · [Metin (her satır ayrı paragraf)](Pages/Yonetim/OzelBolum.cshtml#L27) · [Üst menüde bağlantısını göster](Pages/Yonetim/OzelBolum.cshtml#L30) · [Görseli kaldır](Pages/Yonetim/OzelBolum.cshtml#L49) · [Görsel solda olsun](Pages/Yonetim/OzelBolum.cshtml#L51) · [Düğme yazısı](Pages/Yonetim/OzelBolum.cshtml#L86) · [Adres](Pages/Yonetim/OzelBolum.cshtml#L90) · [Kaydet](Pages/Yonetim/OzelBolum.cshtml#L99) |
| `/yonetim/proje/{id?}` |  | [Proje.cshtml](Pages/Yonetim/Proje.cshtml#L1) · [kod](Pages/Yonetim/Proje.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Proje.cshtml.cs#L23), [OnPost](Pages/Yonetim/Proje.cshtml.cs#L33) | [Bilgiler](Pages/Yonetim/Proje.cshtml#L18) · [Görseller](Pages/Yonetim/Proje.cshtml#L57) · [Görünüm](Pages/Yonetim/Proje.cshtml#L81) · [Kutu tarzı](Pages/Yonetim/Proje.cshtml#L83) | [&lt;input type="checkbox" Sitede göster](Pages/Yonetim/Proje.cshtml#L53) · [Bu görseli kaldır](Pages/Yonetim/Proje.cshtml#L74) · [Sitenin ana rengi &lt;input type="color"](Pages/Yonetim/Proje.cshtml#L95) · [İkinci renk &lt;input type="color"](Pages/Yonetim/Proje.cshtml#L96) · [&lt;input type="checkbox" Büyük kutu (tam genişlik)](Pages/Yonetim/Proje.cshtml#L101) |
| `/yonetim/projeler` | Projeler | [Projeler.cshtml](Pages/Yonetim/Projeler.cshtml#L1) · [kod](Pages/Yonetim/Projeler.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Projeler.cshtml.cs#L15), [OnPost](Pages/Yonetim/Projeler.cshtml.cs#L22), [OnPostTasi](Pages/Yonetim/Projeler.cshtml.cs#L41), [OnPostGorunurluk](Pages/Yonetim/Projeler.cshtml.cs#L54), [OnPostSil](Pages/Yonetim/Projeler.cshtml.cs#L67) | [Bölümün yazıları](Pages/Yonetim/Projeler.cshtml#L62) | [Sil](Pages/Yonetim/Projeler.cshtml#L54) · [Yazıları kaydet](Pages/Yonetim/Projeler.cshtml#L92) |
| `/yonetim/sifre` | Hesap ve şifre | [Sifre.cshtml](Pages/Yonetim/Sifre.cshtml#L1) · [kod](Pages/Yonetim/Sifre.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Sifre.cshtml.cs#L16), [OnPost](Pages/Yonetim/Sifre.cshtml.cs#L18) |  | [Kullanıcı adı](Pages/Yonetim/Sifre.cshtml#L16) · [Mevcut şifre](Pages/Yonetim/Sifre.cshtml#L21) · [Yeni şifre](Pages/Yonetim/Sifre.cshtml#L25) · [Yeni şifre (tekrar)](Pages/Yonetim/Sifre.cshtml#L30) · [Güncelle](Pages/Yonetim/Sifre.cshtml#L34) |
| `/yonetim/urun/{id?}` |  | [Urun.cshtml](Pages/Yonetim/Urun.cshtml#L1) · [kod](Pages/Yonetim/Urun.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Urun.cshtml.cs#L21), [OnPost](Pages/Yonetim/Urun.cshtml.cs#L39) | [Temel bilgiler](Pages/Yonetim/Urun.cshtml#L21) · [Özellikler](Pages/Yonetim/Urun.cshtml#L52) · [Durum ve link](Pages/Yonetim/Urun.cshtml#L67) · [Durum](Pages/Yonetim/Urun.cshtml#L69) · [Görünüm](Pages/Yonetim/Urun.cshtml#L93) · [Renk](Pages/Yonetim/Urun.cshtml#L116) · [İkon](Pages/Yonetim/Urun.cshtml#L132) | [Canlı Kart ve “Uygulamaya git” düğmesi aşağıdaki adrese…](Pages/Yonetim/Urun.cshtml#L71) · [Yakında Kartta “geliştiriliyor” yazar; düğme…](Pages/Yonetim/Urun.cshtml#L75) · [&lt;input type="checkbox" Sitede göster](Pages/Yonetim/Urun.cshtml#L87) · [Açık ton](Pages/Yonetim/Urun.cshtml#L124) · [Koyu ton](Pages/Yonetim/Urun.cshtml#L125) · [Logo (isteğe bağlı)](Pages/Yonetim/Urun.cshtml#L146) · [&lt;input type="checkbox" Logoyu kaldır, ikonu kullan](Pages/Yonetim/Urun.cshtml#L152) |
| `/yonetim/urunler` | Ürünler | [Urunler.cshtml](Pages/Yonetim/Urunler.cshtml#L1) · [kod](Pages/Yonetim/Urunler.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Urunler.cshtml.cs#L13), [OnPostTasi](Pages/Yonetim/Urunler.cshtml.cs#L15), [OnPostGorunurluk](Pages/Yonetim/Urunler.cshtml.cs#L33), [OnPostSil](Pages/Yonetim/Urunler.cshtml.cs#L47) |  | [Sil](Pages/Yonetim/Urunler.cshtml#L63) |
| `/yonetim/vitrin` | Giriş bölümü | [Vitrin.cshtml](Pages/Yonetim/Vitrin.cshtml#L1) · [kod](Pages/Yonetim/Vitrin.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Vitrin.cshtml.cs#L15), [OnPost](Pages/Yonetim/Vitrin.cshtml.cs#L21) | [Başlık ve açıklama](Pages/Yonetim/Vitrin.cshtml#L12) · [Düğmeler](Pages/Yonetim/Vitrin.cshtml#L32) · [Terminal penceresi](Pages/Yonetim/Vitrin.cshtml#L49) · [Sayılar](Pages/Yonetim/Vitrin.cshtml#L59) | [. değer](Pages/Yonetim/Vitrin.cshtml#L65) · [. açıklama](Pages/Yonetim/Vitrin.cshtml#L69) · [Kaydet](Pages/Yonetim/Vitrin.cshtml#L76) |
| `/yonetim/yedekler` | Yedekler | [Yedekler.cshtml](Pages/Yonetim/Yedekler.cshtml#L1) · [kod](Pages/Yonetim/Yedekler.cshtml.cs#L1) | [OnGet](Pages/Yonetim/Yedekler.cshtml.cs#L13), [OnPostGeriYukle](Pages/Yonetim/Yedekler.cshtml.cs#L16) |  | [Geri yükle](Pages/Yonetim/Yedekler.cshtml#L25) |

<!-- /otomatik -->

</details>

<details>
<summary><b>Özel adresler</b></summary>

<!-- otomatik:adresler -->

| Adres | Yeri |
|---|---|
| `GET /marka-logosu` | [Program.cs:151](Program.cs#L151) |
| `GET /robots.txt` | [Program.cs:147](Program.cs#L147) |
| `GET /sitemap.xml` | [Program.cs:156](Program.cs#L156) |
| `GET /yonetim/uygulama.webmanifest` | [Program.cs:144](Program.cs#L144) |

<!-- /otomatik -->

</details>

<details>
<summary><b>Ayarlar ve kayıtların alanları</b></summary>

<!-- otomatik:veri Models -->

| Kayıt | Ne tutar | Yeri | Alanlar |
|---|---|---|---|
| **Cozum** | Google'da aranan hizmetlerin kendi sayfaları (/cozumler/…) ve ürün sayfalarının ek metinleri. Metinler buradadır; yalnızca gerçekten verilen hizmet ve ürünlerde olan özellik yazılır. Yeni sayfa eklemek için listeye… | [Cozum.cs:8](Models/Cozum.cs#L8) | Kod, Ad, SeoBaslik, Aciklama, Baslik, Giris, Baslik, Metin, [Kapsam](Models/Cozum.cs#L10), [UygunBaslik](Models/Cozum.cs#L11), [Uygun](Models/Cozum.cs#L12), [Anlatim](Models/Cozum.cs#L13), [Sorular](Models/Cozum.cs#L14), [Proje](Models/Cozum.cs#L16), [Urunler](Models/Cozum.cs#L18), [Hizmet](Models/Cozum.cs#L20) |
| **MetinBlogu** | Sayfa altındaki anlatım ve sık sorulanlar (Pages/Shared/_Metin.cshtml). | [Cozum.cs:209](Models/Cozum.cs#L209) | Baslik, Metin, Anlatim, Soru, Cevap, Sorular |
| **UrunMetni** | Ürün sayfalarının Google başlığı ve ek metinleri. Ürünün kısa kodu (Id) ile eşleşir; yoksa sayfa eskisi gibi görünür. | [Cozum.cs:212](Models/Cozum.cs#L212) | SeoBaslik, Aciklama, Baslik, Metin, Anlatim, Soru, Cevap, Sorular, id |
| **DuzenSatiri** | Ana sayfadaki bir bölümün yeri ve görünürlüğü. Kod: hazır bölüm ("urunler") ya da özel bölüm kimliği ("o1a2b3c4d"). | [Duzen.cs:7](Models/Duzen.cs#L7) | [Kod](Models/Duzen.cs#L9), [Gorunur](Models/Duzen.cs#L10) |
| **OzelMadde** |  | [Duzen.cs:13](Models/Duzen.cs#L13) | [Baslik](Models/Duzen.cs#L15), [Metin](Models/Duzen.cs#L16) |
| **OzelBolum** | Yönetimden eklenen bölüm: düz metin, kartlar, sıkça sorulanlar ya da görsel + metin. | [Duzen.cs:20](Models/Duzen.cs#L20) | [Id](Models/Duzen.cs#L22), [Tur](Models/Duzen.cs#L23), [Etiket](Models/Duzen.cs#L25), [Baslik](Models/Duzen.cs#L26), [Alt](Models/Duzen.cs#L27), [Maddeler](Models/Duzen.cs#L28), [GorselYolu](Models/Duzen.cs#L29), [GorselSolda](Models/Duzen.cs#L30), [DugmeMetni](Models/Duzen.cs#L31), [DugmeAdresi](Models/Duzen.cs#L32), [MenudeGoster](Models/Duzen.cs#L33) |
| **DuzenAyarlari** |  | [Duzen.cs:36](Models/Duzen.cs#L36) | [Sira](Models/Duzen.cs#L38), [Ozel](Models/Duzen.cs#L39) |
| **ProjeAyarlari** | "Yapılan projeler" bölümü. Eski ayar dosyalarında bu alan yoktur; ilk açılışta buradaki değerler kullanılır. | [Proje.cs:6](Models/Proje.cs#L6) | [Etiket](Models/Proje.cs#L9) (Menü ve etiket adı), [Baslik](Models/Proje.cs#L12) (Başlık), [Alt](Models/Proje.cs#L15) (Açıklama), [SonBaslik](Models/Proje.cs#L18) (Son kutunun başlığı), [SonMetin](Models/Proje.cs#L21) (Son kutunun yazısı), [Maddeler](Models/Proje.cs#L23) |
| **Proje** |  | [Proje.cs:26](Models/Proje.cs#L26) | [Id](Models/Proje.cs#L28), [Ad](Models/Proje.cs#L31) (Proje adı), [Tur](Models/Proje.cs#L35) (Türü), [Baslik](Models/Proje.cs#L38) (Kutu başlığı), [Metin](Models/Proje.cs#L41) (Kısa açıklama), [Adres](Models/Proje.cs#L44) (Site adresi), [Dugme](Models/Proje.cs#L47) (Düğme yazısı), [Tema](Models/Proje.cs#L50), [Renk1](Models/Proje.cs#L52) (Sitenin ana rengi), [Renk2](Models/Proje.cs#L53) (İkinci renk), [Genis](Models/Proje.cs#L56) (Büyük kutu (tam genişlik)), [Gorunur](Models/Proje.cs#L59) (Sitede göster), [LogoYolu](Models/Proje.cs#L61), [PcGorseli](Models/Proje.cs#L63), [TelGorseli](Models/Proje.cs#L64) |
| **SiteAyarlari** | Ana sayfadaki her şey. App_Data/ayarlar.json dosyasında saklanır. | [SiteAyarlari.cs:6](Models/SiteAyarlari.cs#L6) | [Genel](Models/SiteAyarlari.cs#L8), [Vitrin](Models/SiteAyarlari.cs#L9), [Urunler](Models/SiteAyarlari.cs#L10), [Bolumler](Models/SiteAyarlari.cs#L11), [Hizmetler](Models/SiteAyarlari.cs#L12), [Projeler](Models/SiteAyarlari.cs#L13), [Blog](Models/SiteAyarlari.cs#L14), [Iletisim](Models/SiteAyarlari.cs#L15), [Duzen](Models/SiteAyarlari.cs#L17) |
| **GenelAyarlar** |  | [SiteAyarlari.cs:20](Models/SiteAyarlari.cs#L20) | [MarkaAdi](Models/SiteAyarlari.cs#L23) (Marka adı), [LogoYolu](Models/SiteAyarlari.cs#L26), [MarkaAdiGoster](Models/SiteAyarlari.cs#L29) (Logonun yanında marka adını göster), [SeoBaslik](Models/SiteAyarlari.cs#L32) (Sekme başlığı (SEO)), [SeoAciklama](Models/SiteAyarlari.cs#L40) (Google açıklaması (SEO)), [GoogleDogrulama](Models/SiteAyarlari.cs#L44), [AltBilgiMetni](Models/SiteAyarlari.cs#L47) (Alt bilgi metni) |
| **VitrinAyarlari** |  | [SiteAyarlari.cs:50](Models/SiteAyarlari.cs#L50) | [Rozet](Models/SiteAyarlari.cs#L53) (Üstteki küçük rozet), [Baslik](Models/SiteAyarlari.cs#L56) (Ana başlık), [AltMetin](Models/SiteAyarlari.cs#L59) (Açıklama), [AnaDugme](Models/SiteAyarlari.cs#L62) (Birinci düğme), [IkinciDugme](Models/SiteAyarlari.cs#L65) (İkinci düğme (WhatsApp)), [TerminalMesaji](Models/SiteAyarlari.cs#L68) (Terminaldeki son satır), [Sayilar](Models/SiteAyarlari.cs#L70) |
| **Sayi** |  | [SiteAyarlari.cs:78](Models/SiteAyarlari.cs#L78) | [Deger](Models/SiteAyarlari.cs#L80), [Aciklama](Models/SiteAyarlari.cs#L81) |
| **Urun** |  | [SiteAyarlari.cs:90](Models/SiteAyarlari.cs#L90) | [Id](Models/SiteAyarlari.cs#L94), [Ad](Models/SiteAyarlari.cs#L97) (Ürün adı), [Kisa](Models/SiteAyarlari.cs#L100) (Kısa tanım), [Kimin](Models/SiteAyarlari.cs#L103) (Kimler için), [Aciklama](Models/SiteAyarlari.cs#L106) (Açıklama), [Ozellikler](Models/SiteAyarlari.cs#L108), [Adres](Models/SiteAyarlari.cs#L111) (Adres (link)), [Durum](Models/SiteAyarlari.cs#L114) (Durum), [Renk1](Models/SiteAyarlari.cs#L116) (Açık renk), [Renk2](Models/SiteAyarlari.cs#L117) (Koyu renk), [Ikon](Models/SiteAyarlari.cs#L118) (İkon), [LogoYolu](Models/SiteAyarlari.cs#L121), [Gorunur](Models/SiteAyarlari.cs#L124) (Sitede göster), [CanliMi](Models/SiteAyarlari.cs#L126) |
| **BolumAyarlari** |  | [SiteAyarlari.cs:190](Models/SiteAyarlari.cs#L190) | [UrunlerEtiket](Models/SiteAyarlari.cs#L193) (Menü ve etiket adı), [UrunlerBaslik](Models/SiteAyarlari.cs#L195) (Başlık), [UrunlerAlt](Models/SiteAyarlari.cs#L197) (Açıklama), [CanliDugme](Models/SiteAyarlari.cs#L200) (Canlı ürün düğmesi), [YakindaDugme](Models/SiteAyarlari.cs#L202) (Yakında ürün düğmesi), [YakindaDugmeAlt](Models/SiteAyarlari.cs#L204) (Yakında düğmesinin alt yazısı), [NedenEtiket](Models/SiteAyarlari.cs#L207) (Menü ve etiket adı), [NedenBaslik](Models/SiteAyarlari.cs#L209) (Başlık), [NedenAlt](Models/SiteAyarlari.cs#L211) (Açıklama), [NedenMaddeleri](Models/SiteAyarlari.cs#L213), [SurecEtiket](Models/SiteAyarlari.cs#L222) (Menü ve etiket adı), [SurecBaslik](Models/SiteAyarlari.cs#L224) (Başlık), [SurecAlt](Models/SiteAyarlari.cs#L226) (Açıklama), [SurecAdimlari](Models/SiteAyarlari.cs#L228), [TeknolojiBaslik](Models/SiteAyarlari.cs#L238) (Teknoloji şeridi başlığı), [Teknolojiler](Models/SiteAyarlari.cs#L240) (Teknolojiler (virgülle ayırın)), [IletisimEtiket](Models/SiteAyarlari.cs#L243) (Menü ve etiket adı), [IletisimBaslik](Models/SiteAyarlari.cs#L245) (Başlık), [IletisimMetin](Models/SiteAyarlari.cs#L247) (Açıklama) |
| **HizmetAyarlari** | "Web yazılım çözümleri" bölümü: ÇevikPos'un sunduğu web sitesi ve yazılım hizmetleri. | [SiteAyarlari.cs:251](Models/SiteAyarlari.cs#L251) | [Gorunur](Models/SiteAyarlari.cs#L254) (Bölümü sitede göster), [Etiket](Models/SiteAyarlari.cs#L257) (Menü ve etiket adı), [Baslik](Models/SiteAyarlari.cs#L260) (Başlık), [Alt](Models/SiteAyarlari.cs#L263) (Açıklama), [Dugme](Models/SiteAyarlari.cs#L266) (Teklif düğmesi), [DugmeAlt](Models/SiteAyarlari.cs#L269) (Düğmenin yanındaki yazı), [WhatsappMesaji](Models/SiteAyarlari.cs#L272) (WhatsApp hazır mesajı), [Maddeler](Models/SiteAyarlari.cs#L274), [Sorular](Models/SiteAyarlari.cs#L285) |
| **Soru** |  | [SiteAyarlari.cs:296](Models/SiteAyarlari.cs#L296) | [Baslik](Models/SiteAyarlari.cs#L298), [Cevap](Models/SiteAyarlari.cs#L299) |
| **Hizmet** |  | [SiteAyarlari.cs:302](Models/SiteAyarlari.cs#L302) | [Ikon](Models/SiteAyarlari.cs#L304), [Renk1](Models/SiteAyarlari.cs#L305), [Renk2](Models/SiteAyarlari.cs#L306), [Baslik](Models/SiteAyarlari.cs#L307), [Metin](Models/SiteAyarlari.cs#L308), [Etiketler](Models/SiteAyarlari.cs#L311) |
| **SurecAdimi** |  | [SiteAyarlari.cs:317](Models/SiteAyarlari.cs#L317) | [Baslik](Models/SiteAyarlari.cs#L319), [Metin](Models/SiteAyarlari.cs#L320) |
| **NedenMaddesi** |  | [SiteAyarlari.cs:323](Models/SiteAyarlari.cs#L323) | [Ikon](Models/SiteAyarlari.cs#L325), [Renk1](Models/SiteAyarlari.cs#L326), [Renk2](Models/SiteAyarlari.cs#L327), [Baslik](Models/SiteAyarlari.cs#L328), [Metin](Models/SiteAyarlari.cs#L329) |
| **IletisimAyarlari** |  | [SiteAyarlari.cs:332](Models/SiteAyarlari.cs#L332) | [Whatsapp](Models/SiteAyarlari.cs#L336), [WhatsappAltYazi](Models/SiteAyarlari.cs#L339) (WhatsApp alt yazısı), [WhatsappMesaji](Models/SiteAyarlari.cs#L342) (WhatsApp hazır mesajı), [Telefon](Models/SiteAyarlari.cs#L346), [Eposta](Models/SiteAyarlari.cs#L350), [Adres](Models/SiteAyarlari.cs#L353) (Adres), [Instagram](Models/SiteAyarlari.cs#L357) (Instagram), [Linkedin](Models/SiteAyarlari.cs#L360) (LinkedIn), [VeriSorumlusu](Models/SiteAyarlari.cs#L364) (Veri sorumlusu), [KvkkEposta](Models/SiteAyarlari.cs#L371), [KvkkAdres](Models/SiteAyarlari.cs#L374) (Yazılı başvuru adresi) |
| **BlogAyarlari** |  | [SiteAyarlari.cs:377](Models/SiteAyarlari.cs#L377) | [Gorunur](Models/SiteAyarlari.cs#L380) (Blogu sitede göster), [Etiket](Models/SiteAyarlari.cs#L383) (Menü adı), [Baslik](Models/SiteAyarlari.cs#L386) (Sayfa başlığı), [Alt](Models/SiteAyarlari.cs#L389) (Açıklama), [Yazilar](Models/SiteAyarlari.cs#L391) |
| **BlogYazisi** |  | [SiteAyarlari.cs:394](Models/SiteAyarlari.cs#L394) | [Kod](Models/SiteAyarlari.cs#L397) (Adres (kısa kod)), [Baslik](Models/SiteAyarlari.cs#L400) (Başlık), [Ozet](Models/SiteAyarlari.cs#L403) (Özet (Google açıklaması)), [Icerik](Models/SiteAyarlari.cs#L406) (Yazı), [Tarih](Models/SiteAyarlari.cs#L409) (Yayın tarihi), [Gorunur](Models/SiteAyarlari.cs#L412) (Sitede göster) |

<!-- /otomatik -->

</details>

<details>
<summary><b>Servisler (iş kuralları)</b></summary>

<!-- otomatik:siniflar Services -->

| Sınıf | Ne yapar | Yeri | İşlemleri |
|---|---|---|---|
| **VeriYollari** | App_Data altındaki dosya yolları. Bu klasör yayın paketine girmez. | [AyarDeposu.cs:8](Services/AyarDeposu.cs#L8) | [YazmaDene](Services/AyarDeposu.cs#L27) |
| **AyarDeposu** | Site ayarlarını JSON dosyasında tutar. Okumalar bellekteki kopyadan yapılır; her kayıttan önce önceki sürüm App_Data/yedekler klasörüne alınır. | [AyarDeposu.cs:39](Services/AyarDeposu.cs#L39) | [Oku](Services/AyarDeposu.cs#L131), [Kopya](Services/AyarDeposu.cs#L134), [Guncelle](Services/AyarDeposu.cs#L137), [YedektenDon](Services/AyarDeposu.cs#L155) |
| **BakimSayfasi** | Güncelleme sırasında gösterilen bekleme sayfasını (App_Data/bakim.htm) üretir. Yayın iş akışı bu dosyayı FTP'den indirip app_offline.htm olarak koyar. O sırada uygulama kapalı olduğu için sayfa başka dosya… | [BakimSayfasi.cs:12](Services/BakimSayfasi.cs#L12) | [Yaz](Services/BakimSayfasi.cs#L16), [Uret](Services/BakimSayfasi.cs#L51) |
| **BlogMetni** | Blog yazısının sade biçimini güvenli HTML'e çevirir. Önce her şey kodlanır, sonra yalnızca şu işaretler etkinleşir: "## " ara başlık, "- " madde, ∗∗kalın∗∗, (metin)(/adres veya https://...). | [BlogMetni.cs:12](Services/BlogMetni.cs#L12) | [Html](Services/BlogMetni.cs#L14), [Basliklar](Services/BlogMetni.cs#L42) |
| **GorselYukleyici** | Logo/ürün görseli yükleme. Yalnızca PNG, JPEG ve WebP kabul edilir (içerik imzasından kontrol edilir); SVG kabul edilmez çünkü içine betik gömülebilir. Dosyalar App_Data/yuklenen klasörüne rastgele adla yazılır. | [GorselYukleyici.cs:9](Services/GorselYukleyici.cs#L9) | [KaydetAsync](Services/GorselYukleyici.cs#L14), [Sil](Services/GorselYukleyici.cs#L39) |
| **Gorunum** | Sayfa şablonlarında kullanılan küçük yardımcılar. | [Gorunum.cs:10](Services/Gorunum.cs#L10) | [Vurgula](Services/Gorunum.cs#L13), [Duz](Services/Gorunum.cs#L29), [TurkiyeSaati](Services/Gorunum.cs#L32), [UluslararasiNumara](Services/Gorunum.cs#L35), [WhatsappAdresi](Services/Gorunum.cs#L44), [TelefonAdresi](Services/Gorunum.cs#L51), [BilgiAdresi](Services/Gorunum.cs#L58), [InstagramAdresi](Services/Gorunum.cs#L66), [LinkedinAdresi](Services/Gorunum.cs#L73), [AlanAdi](Services/Gorunum.cs#L80), [GecerliAdres](Services/Gorunum.cs#L83), [GecerliRenk](Services/Gorunum.cs#L86), [Renk](Services/Gorunum.cs#L88), [RenkStili](Services/Gorunum.cs#L90), [UstuneYazi](Services/Gorunum.cs#L93), [GuvenliGorsel](Services/Gorunum.cs#L101), [KisaKod](Services/Gorunum.cs#L105) |
| **Ikonlar** | Sitede ve yönetim panelinde seçilebilen çizgi ikonlar (24×24). | [Ikonlar.cs:6](Services/Ikonlar.cs#L6) | [Var](Services/Ikonlar.cs#L34), [Svg](Services/Ikonlar.cs#L37), [Sabit](Services/Ikonlar.cs#L51) |
| **PanelNotlari** | Paneldeki "Nasıl yapılır?" notları. Her sayfanın başında açılır satırlar olarak görünür (Pages/Shared/_PanelNotlari.cshtml). Metinler yalnızca buradadır; kısa HTML (b, code, a) yazılabilir. | [PanelNotlari.cs:5](Services/PanelNotlari.cs#L5) |  |
| **SicakTutma** | IIS, bir süre istek gelmeyen uygulamayı uykuya alır; ardından gelen ilk ziyaretçi uygulamanın yeniden başlamasını bekler (ölçülen: 2-4 sn). Bu servis ÇevikPos sitelerine birkaç dakikada bir hafif bir istek atarak… | [SicakTutma.cs:10](Services/SicakTutma.cs#L10) | [ExecuteAsync](Services/SicakTutma.cs#L25) |
| **SiteGorunumu** | Herkese açık sayfaların (ana sayfa, web çözümleri, ürün sayfaları) ortak kullandığı, ayarlardan türetilen bilgiler. | [SiteGorunumu.cs:9](Services/SiteGorunumu.cs#L9) | [Olustur](Services/SiteGorunumu.cs#L30), [KokAdres](Services/SiteGorunumu.cs#L70), [Sema](Services/SiteGorunumu.cs#L87), [SoruSemasi](Services/SiteGorunumu.cs#L91) |
| **TurkceDogrulama** | Kendi mesajı yazılmamış doğrulama kurallarına (uzunluk, aralık, zorunlu alan, e-posta) ve form bağlama hatalarına Türkçe mesaj verir. Özel mesajı olan alanlara dokunmaz. | [TurkceDogrulama.cs:11](Services/TurkceDogrulama.cs#L11) | [Ekle](Services/TurkceDogrulama.cs#L13), [CreateValidationMetadata](Services/TurkceDogrulama.cs#L28) |
| **Uygulama** | Yönetim paneli ana ekrana eklenebilen bir uygulama (PWA): bildirim (manifest), simgeler ve iPhone/iPad açılış görselleri. Görseller wwwroot/uygulama altında, ön adı Gorsel. | [Uygulama.cs:9](Services/Uygulama.cs#L9) | [Kapsar](Services/Uygulama.cs#L28), [Manifest](Services/Uygulama.cs#L30), [AcilisGorselleri](Services/Uygulama.cs#L56) |
| **YasalMetin** | KVKK aydınlatma metni ve gizlilik/çerez politikası (cevikpos.com). Veri sorumlusu bilgisi panelde İletişim sayfasından gelir. | [YasalMetin.cs:6](Services/YasalMetin.cs#L6) | [Kvkk](Services/YasalMetin.cs#L15), [Gizlilik](Services/YasalMetin.cs#L74) |
| **YoneticiDeposu** | Tek yönetici hesabı (App_Data/yonetici.json). Şifre PBKDF2-SHA256 ile saklanır. Hesap yoksa ilk kurulum için App_Data/kurulum-kodu.txt dosyasına tek kullanımlık kod yazılır. | [YoneticiDeposu.cs:14](Services/YoneticiDeposu.cs#L14) | [KurulumYap](Services/YoneticiDeposu.cs#L40), [Dogrula](Services/YoneticiDeposu.cs#L55), [SifreDegistir](Services/YoneticiDeposu.cs#L83), [SifreKontrol](Services/YoneticiDeposu.cs#L96) |
| **YonetimOturumu** |  | [YonetimOturumu.cs:7](Services/YonetimOturumu.cs#L7) | [GirisYapAsync](Services/YonetimOturumu.cs#L9), [Ip](Services/YonetimOturumu.cs#L21) |

<!-- /otomatik -->

</details>

<details>
<summary><b>Görünüm ve betik dosyaları</b></summary>

<!-- otomatik:stil wwwroot -->

| Dosya | Satır | Bölümler |
|---|---|---|
| [style.css](wwwroot/assets/style.css#L1) | 858 | [ÇevikPos — ana sayfa. Koyu "yazılım stüdyosu" teması. Mobil öncelikli.](wwwroot/assets/style.css#L1) · [Büyük ekranlarda içerik ekranla birlikte genişler, yanlarda büyük…](wwwroot/assets/style.css#L31) · [Çizgi ikonları (marka işareti hariç)](wwwroot/assets/style.css#L53) · [Kaydırma ilerlemesi](wwwroot/assets/style.css#L77) · [Düğmeler](wwwroot/assets/style.css#L84) · [Üst çubuk](wwwroot/assets/style.css#L104) · [Giriş](wwwroot/assets/style.css#L165) · [Pencere (terminal, ürün, kod)](wwwroot/assets/style.css#L226) · [Terminal](wwwroot/assets/style.css#L243) · [Yüzen kartlar](wwwroot/assets/style.css#L278) · [Kısa ekranlı dizüstüler: giriş bir ekrana sığsın](wwwroot/assets/style.css#L299) · [Teknoloji şeridi](wwwroot/assets/style.css#L309) · [Bölümler](wwwroot/assets/style.css#L330) · [Kısa ekranlı dizüstüler: bölümler daha az kaydırmayla görünsün](wwwroot/assets/style.css#L346) · [Fareyi izleyen ışık (kartlar)](wwwroot/assets/style.css#L353) · [Ürünler](wwwroot/assets/style.css#L365) · [Bilgisayarda "Tüm ürünleri incele" başlığın sağında durur; bölüm…](wwwroot/assets/style.css#L370) · [Kartın tamamı uygulamaya gider; "Detaylar" bunun üstünde kalır](wwwroot/assets/style.css#L396) · [Ürünlerimiz sayfası: her ürünün detayı](wwwroot/assets/style.css#L430) · [Süreç (git geçmişi)](wwwroot/assets/style.css#L456) · [Neden](wwwroot/assets/style.css#L489) · [Web çözümleri](wwwroot/assets/style.css#L508) · [Alt sayfalar (web çözümleri, ürün sayfaları)](wwwroot/assets/style.css#L546) · [İletişim](wwwroot/assets/style.css#L606) · [Alt bilgi](wwwroot/assets/style.css#L652) · [Yapılan projeler](wwwroot/assets/style.css#L671) · [Görselsiz kutu (kurucu, referans): ince yatay şerit](wwwroot/assets/style.css#L733) · [Hizmet sayfaları (/cozumler/…) ve ürün anlatımları](wwwroot/assets/style.css#L773) · [Kaydırınca belirme](wwwroot/assets/style.css#L790) · [Hata sayfası](wwwroot/assets/style.css#L796) · [Yönetimden eklenen özel bölümler](wwwroot/assets/style.css#L806) · [Blog](wwwroot/assets/style.css#L816) · [Ekran okuyucu ve arama motoru için görünmez metin (link adını…](wwwroot/assets/style.css#L857) |
| [yonetim.css](wwwroot/assets/yonetim.css#L1) | 340 | [ÇevikPos — yönetim paneli](wwwroot/assets/yonetim.css#L1) · [Düzen](wwwroot/assets/yonetim.css#L31) · [Düğmeler](wwwroot/assets/yonetim.css#L84) · [Uyarılar](wwwroot/assets/yonetim.css#L105) · [Paneller ve form](wwwroot/assets/yonetim.css#L112) · [Genel bakış](wwwroot/assets/yonetim.css#L162) · [Ürün listesi](wwwroot/assets/yonetim.css#L181) · [Ürün düzenleme](wwwroot/assets/yonetim.css#L211) · [Ürün kartı önizlemesi: ana sayfadaki sade kart](wwwroot/assets/yonetim.css#L223) · [Neden maddeleri](wwwroot/assets/yonetim.css#L270) · [Yedekler](wwwroot/assets/yonetim.css#L282) · [Giriş / kurulum](wwwroot/assets/yonetim.css#L290) · [Bölüm düzeni](wwwroot/assets/yonetim.css#L307) · [Proje formu: yüklü görselin küçük önizlemesi](wwwroot/assets/yonetim.css#L312) · [Notlar: "Nasıl yapılır?" satırları ve iş listesi](wwwroot/assets/yonetim.css#L315) |
| [uygulama.css](wwwroot/uygulama/uygulama.css#L1) | 48 | [Ana ekrana eklenen uygulama: açılış perdesi, yükleme tarifi,…](wwwroot/uygulama/uygulama.css#L1) · [iPhone/iPad için "Ana ekrana ekle" tarifi](wwwroot/uygulama/uygulama.css#L29) · [Çevrimdışı sayfası](wwwroot/uygulama/uygulama.css#L41) |

<!-- /otomatik -->

<!-- otomatik:betik wwwroot -->

| Dosya | Ne yapar | Satır | İşlemleri |
|---|---|---|---|
| [assets/site.js](wwwroot/assets/site.js#L1) | ÇevikPos — ana sayfa davranışı. İçerik sunucuda üretilir; bu dosya yalnızca süsler. | 138 |  |
| [assets/yonetim.js](wwwroot/assets/yonetim.js#L1) | ÇevikPos yönetim paneli — küçük yardımcılar | 184 | [kucult](wwwroot/assets/yonetim.js#L48) |
| [wwwroot/sw.js](wwwroot/sw.js#L1) | Servis çalışanı: ana ekrana eklenen uygulamaların hızlı açılması ve bağlantı yokken düzgün bir sayfa. | 70 | [altinda](wwwroot/sw.js#L26) |
| [uygulama/uygulama.js](wwwroot/uygulama/uygulama.js#L1) | Ana ekrana eklenen uygulama (PWA): açılış perdesi, servis çalışanı, "Uygulamayı yükle" düğmesi. | 62 | [dugmeler](wwwroot/uygulama/uygulama.js#L36), [goster](wwwroot/uygulama/uygulama.js#L37) |

<!-- /otomatik -->

</details>

## Son değişiklikler

En yenisi üstte. Her yenilikte bir satır eklenir.

| Tarih | Ne değişti | Nerede |
|---|---|---|
| 2 Ocak 2027 | README’ye satır numaralı harita ve “Nereyi değiştireceğim?” tablosu eklendi | `araclar/rehber.py` |
| 27 Aralık 2026 | Aranan hizmetlere ayrı sayfalar, ürün sayfalarına anlatım ve sorular | `Models/Cozum.cs`, `Pages/Cozum.cshtml` |
