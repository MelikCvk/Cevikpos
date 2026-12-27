# cevikpos.com: A'dan Z'ye panel ve hata rehberi

Canlı adres: <https://cevikpos.com> · ASP.NET Core 10 (Razor Pages) · **Veritabanı yok**, bütün içerik tek JSON dosyasında

Bu dosya "hangi ekranda ne var, veri nerede, hata çıkınca hangi dosyaya bakılır" sorularının sabit cevabıdır.
Yeni sayfa ya da ayar eklendiğinde burası da güncellenir.

**İçindekiler:**
[1. Nasıl okunur](#1-nasıl-okunur) ·
[2. Sorun var, nereye bakayım](#2-sorun-var-nereye-bakayım) ·
[3. Yönetim paneli](#3-yönetim-paneli-yonetim) ·
[4. Herkese açık sayfalar](#4-herkese-açık-sayfalar) ·
[5. Veri: ayarlar.json](#5-veri-ayarlarjson) ·
[6. App_Data](#6-app_data-sunucudaki-canlı-veri) ·
[7. Servisler](#7-servisler-ve-dosyalar) ·
[8. Yayın](#8-yayın) ·
[9. Yedek](#9-yedek-ve-geri-yükleme) ·
[10. Hata ayıklama](#10-adım-adım-hata-bulma)

---

## 1. Nasıl okunur

Her ekran iki dosyadır:

| Dosya | İçinde ne var |
|---|---|
| `Pages/.../X.cshtml` | Ekranda görünen: yazı, düğme, form |
| `Pages/.../X.cshtml.cs` | Düğmeye basınca çalışan kod |

Formdaki `?handler=Sil` → `.cshtml.cs` dosyasındaki `OnPostSil`. Handler yoksa `OnPost`.
Panele yalnızca sen girersin: çerez `cevikpos_yonetim`, oturum 8 saat.

## 2. Sorun var, nereye bakayım

| Belirti | Önce kontrol et | Kod | Veri |
|---|---|---|---|
| Ana sayfada yazı yanlış | Hangi bölüm: Giriş, Ürünler, Web çözümleri ya da Bölüm metinleri | `Pages/Index.cshtml` | `Vitrin`, `Bolumler`, `Hizmetler` |
| Bölüm görünmüyor ya da yeri yanlış | Panel → Bölüm düzeni | `Pages/Yonetim/Duzen.cshtml.cs` | `Duzen.Sira`, `Duzen.Ozel` |
| Ürün sitede yok | Panel → Ürünler → göz simgesi | `Pages/Yonetim/Urunler.cshtml.cs` | `Urunler[].Gorunur` |
| Ürün "yakında" yazıyor | Ürünü düzenle → Durum | `Pages/Yonetim/Urun.cshtml.cs` | `Urunler[].Durum` |
| Ürün düğmesi yanlış yere gidiyor | Ürünü düzenle → Adres | `Pages/UrunSayfasi.cshtml` | `Urunler[].Adres` |
| Logo eski ya da çıkmıyor | Panel → Marka ve SEO | `Services/GorselYukleyici.cs` | `Genel.LogoYolu`, `App_Data/yuklenen/` |
| WhatsApp yanlış numaraya gidiyor | Panel → İletişim | `Pages/Yonetim/Iletisim.cshtml.cs` | `Iletisim.Whatsapp` |
| Blog yazısı görünmüyor | Panel → Blog; hem blog hem yazı görünür olmalı | `Pages/Yonetim/Blog.cshtml.cs`, `Services/BlogMetni.cs` | `Blog.Gorunur`, `Blog.Yazilar[].Gorunur` |
| Google'da başlık/açıklama yanlış | Panel → Marka ve SEO (Google günler sonra yeniler) | `Pages/Shared/_Site.cshtml` | `Genel.SeoBaslik`, `Genel.SeoAciklama` |
| KVKK metninde bilgi yanlış | Panel → İletişim | `Services/YasalMetin.cs` | `Iletisim.VeriSorumlusu`, `KvkkEposta`, `KvkkAdres` |
| Yanlış bir şey kaydettim | Panel → Yedekler → geri yükle | `Services/AyarDeposu.cs` | `App_Data/yedekler/` |
| Panele giremiyorum | 5 hatalı deneme → 15 dk kilit | `Services/YoneticiDeposu.cs` | `App_Data/yonetici.json` |
| Site açılmıyor (503) | `App_Data` yazma izni ya da süren yayın | `Program.cs` | Plesk → Dosyalar → izinler |
| Site bakım sayfasında kaldı | Actions'ta son yayın kırmızı mı → Re-run jobs | `.github/workflows/yayin.yml` | Sunucuda `app_offline.htm` |

## 3. Yönetim paneli (`/yonetim`)

Menü: `Pages/Shared/_YonetimDuzeni.cshtml`. Sayfaların başındaki "Nasıl yapılır?" notları ve Genel bakış'taki iş listesi: `Services/PanelNotlari.cs`.

| Menü | Adres | Ne yapılır | Düğmeler (handler) | Dosya |
|---|---|---|---|---|
| Genel bakış | `/yonetim` | Özet ve yayından önce önerilen eksikler | yok | `Pages/Yonetim/Index.cshtml.cs` |
| Marka ve SEO | `/yonetim/genel` | Marka adı, logo, Google başlığı ve açıklaması, doğrulama kodu, alt bilgi | (kaydet) | `Pages/Yonetim/Genel.cshtml.cs` |
| Giriş bölümü | `/yonetim/vitrin` | Ana sayfanın en üstü: rozet, başlık, düğmeler, sayılar | (kaydet) | `Pages/Yonetim/Vitrin.cshtml.cs` |
| Ürünler | `/yonetim/urunler` | Ürün listesi, sırala, göster/gizle, sil | `Tasi`, `Gorunurluk`, `Sil` | `Pages/Yonetim/Urunler.cshtml.cs` |
| ↳ ürün | `/yonetim/urun/{id?}` | Ürün ekle/düzenle | (kaydet) | `Pages/Yonetim/Urun.cshtml.cs` |
| Web çözümleri | `/yonetim/hizmetler` | Hizmet kartları ve sık sorulanlar | (kaydet) | `Pages/Yonetim/Hizmetler.cshtml.cs` |
| Projeler | `/yonetim/projeler` | Ana sayfadaki "Yapılan projeler" kutuları ve bölümün yazıları: sırala, göster/gizle, sil | (yazıları kaydet), `Tasi`, `Gorunurluk`, `Sil` | `Pages/Yonetim/Projeler.cshtml.cs` |
| ↳ proje | `/yonetim/proje/{id?}` | Proje ekle/düzenle: link, ekran görüntüleri, kutu tarzı, renk | (kaydet) | `Pages/Yonetim/Proje.cshtml.cs` |
| Bölüm düzeni | `/yonetim/duzen` | Ana sayfa bölümlerinin sırası, gizleme, yeni bölüm | `Tasi`, `Gorunurluk`, `Ekle`, `Sil` | `Pages/Yonetim/Duzen.cshtml.cs` |
| ↳ özel bölüm | `/yonetim/ozelbolum/{id}` | Eklediğin bölümün içeriği (metin, kartlar, sss, gorsel) | (kaydet) | `Pages/Yonetim/OzelBolum.cshtml.cs` |
| Blog | `/yonetim/blog` | Yazı listesi, blog başlığı | (kaydet), `Gorunurluk`, `Sil` | `Pages/Yonetim/Blog.cshtml.cs` |
| ↳ yazı | `/yonetim/blogyazi/{kod?}` | Yazı ekle/düzenle | (kaydet) | `Pages/Yonetim/BlogYazi.cshtml.cs` |
| Bölüm metinleri | `/yonetim/bolumler` | Ürünler, Neden, Süreç, Teknoloji, İletişim bölümlerinin yazıları | (kaydet) | `Pages/Yonetim/Bolumler.cshtml.cs` |
| İletişim | `/yonetim/iletisim` | WhatsApp, telefon, e-posta, adres, Instagram, LinkedIn (boşsa görünmez), KVKK bilgileri | (kaydet) | `Pages/Yonetim/Iletisim.cshtml.cs` |
| Yedekler | `/yonetim/yedekler` | Son 30 kayıttan birine dön | `GeriYukle` | `Pages/Yonetim/Yedekler.cshtml.cs` |
| Hesap ve şifre | `/yonetim/sifre` | Kullanıcı adı ve şifre | (kaydet) | `Pages/Yonetim/Sifre.cshtml.cs` |
| (giriş) | `/yonetim/oturum` | Giriş ekranı | (gönder) | `Pages/Yonetim/Oturum.cshtml.cs` |
| (çıkış) | `/yonetim/cikis` | Çıkış | (gönder) | `Pages/Yonetim/Cikis.cshtml.cs` |
| (ilk kurulum) | `/yonetim/kurulum` | Yalnızca hesap yokken açılır | (gönder) | `Pages/Yonetim/Kurulum.cshtml.cs` |

## 4. Herkese açık sayfalar

| Adres | Ne | Dosya | İçerik panelde |
|---|---|---|---|
| `/` | Ana sayfa | `Pages/Index.cshtml` | Giriş, Ürünler, Bölümler, Düzen |
| `/web-cozumleri` | Hizmetler | `Pages/WebCozumleri.cshtml` | Web çözümleri |
| `/cozumler/{kod}` | Aranan hizmetlerin sayfaları (kurumsal site, e-ticaret, stok takip…) | `Pages/Cozum.cshtml` | Panelde yok; metinler `Models/Cozum.cs` |
| `/urunler` | Ürünlerimiz: bütün ürünlerin detayı | `Pages/Urunler.cshtml` | Ürünler |
| `/urunler/{id}` | Ürün tanıtımı | `Pages/UrunSayfasi.cshtml` | Ürünler |
| `/blog`, `/blog/{kod}` | Blog | `Pages/Blog.cshtml`, `Pages/BlogYazisi.cshtml` | Blog |
| `/kvkk`, `/gizlilik` | Yasal metinler | `Pages/Kvkk.cshtml`, `Pages/Gizlilik.cshtml` | İletişim (sorumlu bilgisi) |
| `/hata` | Hata sayfası | `Pages/Hata.cshtml` | yok |
| `/robots.txt`, `/sitemap.xml`, `/marka-logosu`, `/yuklenen/...` | Google dosyaları, logo, yüklenen görseller | `Program.cs` | yok |

Ortak üst menü ve alt bilgi: `Pages/Shared/_Site.cshtml`. Eklenen özel bölümler: `Pages/Shared/_OzelBolum.cshtml`. Proje kutusu: `Pages/Shared/_Proje.cshtml` (varsayılanlar `Models/Proje.cs`, hazır görseller `wwwroot/img/proje`).

## 5. Veri: ayarlar.json

Tablo yerine tek dosya: `App_Data/ayarlar.json`. Alanların tanımı ve varsayılan metinler: `Models/SiteAyarlari.cs`.

| Bölüm | Alanlar | Panelde |
|---|---|---|
| `Genel` | `MarkaAdi`, `LogoYolu`, `MarkaAdiGoster`, `SeoBaslik`, `SeoAciklama`, `GoogleDogrulama`, `AltBilgiMetni` | Marka ve SEO |
| `Vitrin` | `Rozet`, `Baslik`, `AltMetin`, `AnaDugme`, `IkinciDugme`, `TerminalMesaji`, `Sayilar` | Giriş bölümü |
| `Urunler` (liste) | `Id`, `Ad`, `Kisa`, `Kimin`, `Aciklama`, `Ozellikler`, `Adres`, `Durum` (canli, yakinda), `Renk1`, `Renk2`, `Ikon`, `LogoYolu`, `Gorunur` | Ürünler |
| `Hizmetler` | `Gorunur`, `Etiket`, `Baslik`, `Alt`, `Dugme`, `WhatsappMesaji`, `Maddeler` ve sık sorulanlar (`Baslik`, `Cevap`) | Web çözümleri |
| `Bolumler` | Ürünler, Neden, Süreç, Teknoloji ve İletişim bölümlerinin yazıları | Bölüm metinleri |
| `Duzen` | `Sira` (bölüm sırası ve gizlilik), `Ozel` (eklenen bölümler, en çok 10) | Bölüm düzeni |
| `Projeler` | `Etiket`, `Baslik`, `Alt`, `SonBaslik`, `SonMetin`, `Maddeler` (`Ad`, `Tur`, `Baslik`, `Metin`, `Adres`, `Dugme`, `Tema`, renkler, görseller, `Genis`, `Gorunur`) | Projeler |
| `Blog` | `Gorunur`, `Etiket`, `Baslik`, `Alt`, `Yazilar` (`Kod`, `Baslik`, `Ozet`, `Icerik`, `Tarih`, `Gorunur`) | Blog |
| `Iletisim` | `Whatsapp`, `WhatsappAltYazi`, `WhatsappMesaji`, `Telefon`, `Eposta`, `Adres`, `VeriSorumlusu`, `KvkkEposta`, `KvkkAdres` | İletişim |

Dosyada alan adları küçük harfle başlar (`markaAdi`). Site bu dosyayı **bellekte** tutar: sunucuda elle değiştirirsen uygulama yeniden başlayana kadar görünmez. Panelden değiştir.

## 6. App_Data (sunucudaki canlı veri)

Git'te yoktur, yayın bu klasöre dokunmaz. **Silinirse sitenin içeriği varsayılana döner.**

| Dosya / klasör | Ne |
|---|---|
| `ayarlar.json` | Sitenin bütün içeriği |
| `yedekler/` | Her kayıttan önceki hal (`ayarlar-*.json`, son 30) |
| `yuklenen/` | Logo ve görseller |
| `yonetici.json` | Yönetici hesabı (şifre özet olarak durur, okunamaz) |
| `kurulum-kodu.txt` | Yalnızca hesap yokken oluşur |
| `urun-surumu.txt` | Ürünlere yapılan tek seferlik güncellemelerin sürüm numarası |
| `anahtarlar/` | Oturum anahtarları. Silinirse yeniden giriş gerekir |
| `bakim.htm` | Yayın sırasında görünen güncelleme ekranı |

> **Şifre unutuldu:** Plesk → Dosyalar'da `App_Data/yonetici.json` dosyasının adını `yonetici-eski.json` yap, uygulamayı yeniden başlat, `kurulum-kodu.txt` içindeki kodla `/yonetim/kurulum` sayfasından yeni hesap aç. İçerik silinmez.

## 7. Servisler ve dosyalar

| Konu | Dosya |
|---|---|
| Kaydetme, okuma, otomatik yedek | `Services/AyarDeposu.cs` |
| Giriş, şifre, kilit | `Services/YoneticiDeposu.cs`, `Services/YonetimOturumu.cs` |
| Görsel yükleme | `Services/GorselYukleyici.cs` |
| Güncelleme ekranı | `Services/BakimSayfasi.cs` |
| Blog yazısını sayfaya çevirme | `Services/BlogMetni.cs` |
| Yasal metinler | `Services/YasalMetin.cs` |
| Görünüm yardımcıları, simgeler | `Services/Gorunum.cs`, `Services/SiteGorunumu.cs`, `Services/Ikonlar.cs` |
| Siteleri 4 dk'da bir uyanık tutma | `Services/SicakTutma.cs` |
| Ana ekran uygulaması | `Services/Uygulama.cs` |
| Formlardaki Türkçe uyarılar | `Services/TurkceDogrulama.cs` |
| Açılış ayarları, güvenlik başlıkları | `Program.cs` |
| Site görünümü / hareketleri | `wwwroot/assets/style.css`, `wwwroot/assets/site.js` |
| Panel görünümü / hareketleri | `wwwroot/assets/yonetim.css`, `wwwroot/assets/yonetim.js` |

## 8. Yayın

`main` dalına gönderilen her değişiklik kendiliğinden yayına çıkar (GitHub → Actions → **cevikpos.com yayını**):
derleme → yalnızca değişen dosyaların yüklenmesi (sunucudaki `yayin-ozet.txt` ile karşılaştırılır) → "Siteyi kontrol et" → arama motorlarına bildirim.

Yarıda kaldıysa: Actions → kırmızı çalışma → **Re-run jobs**. Dosyalar karıştıysa: **Run workflow** → "bütün dosyaları yeniden yükle".

Hız ve DNS ölçümü (dört site birden): Actions → **DNS kontrol**.

Bilgisayarda çalıştırma:

```bash
dotnet run
```

Bu projede otomatik test yoktur; değişiklikten sonra ana sayfa ve panel elle kontrol edilir.

## 9. Yedek ve geri yükleme

| Ne zaman | Yol |
|---|---|
| Az önce yanlış bir şey kaydettim | Panel → **Yedekler** → geri yükle (son 30 kayıt) |
| Dünkü hale dönmek istiyorum | Actions → **Geri yükle** → Run workflow → tarih (boş = en son) + "Eminim" |
| Gece yedeği alındı mı | Actions → **Yedek (her gece)**: 03:23, olmazsa 05:23 ve 08:23. Şifreli, 30 gün |
| Google Drive kopyası | `GDRIVE_TOKEN` secret'ı eklenince kendiliğinden başlar |

Her iki geri yüklemede de önce o anki hal yedeklenir. İkisini de yalnızca sen yapabilirsin.

## 10. Adım adım hata bulma

1. **İçerik mi, kod mu?** Yazı, görsel ve sıra yanlışsa paneldedir. Sayfa bozuksa ya da açılmıyorsa koddadır.
2. **Ne zaman başladı?** Actions'taki son yayınla aynı saatse son değişikliğe bak (repo → Commits).
3. **Belirtiyi [2. bölümde](#2-sorun-var-nereye-bakayım) bul**, yazan dosyayı ya da alanı aç.
4. **Eski görünüm mü?** Ctrl+F5 ya da gizli pencerede dene.
5. **Tarayıcı hatası mı?** F12 → Console (kırmızı yazı) ve Network (404/500 dönen istek).
6. **HTTP 500 varsa sunucu kaydı:** Plesk'te `web.config` içinde `stdoutLogEnabled="true"` yap, hatayı tekrarla, `App_Data/logs/` altındaki dosyayı oku, sonra yeniden `false` yap. Klasör yoksa oluştur.

| Kod | Anlamı |
|---|---|
| 400 | Form süresi dolmuş, sayfayı yenile |
| 404 | Adres yok, ürün ya da yazı gizli |
| 500 | Kod hatası, 6. adıma git |
| 503 | Yayın sürüyor ya da `App_Data` yazma izni yok |

Bana ya da bir geliştiriciye bildirirken: **adres + saat + ne yaptın + ekran görüntüsü** yeterli.
