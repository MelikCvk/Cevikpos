namespace CevikposWeb.Models;

/// <summary>
/// Blogun ilk yazıları. Yazı biçimi: boş satırla ayrılan paragraflar, "## " ara başlık,
/// "- " madde, **kalın**, [bağlantı metni](/adres). Panelden düzenlenebilir.
/// </summary>
public static class BlogVarsayilanlari
{
    private static readonly DateOnly Tarih = new(2026, 12, 8);

    public static List<BlogYazisi> Yazilar() =>
    [
        new()
        {
            Kod = "web-sitesi-yaptirirken-dikkat-edilmesi-gerekenler",
            Baslik = "Web Sitesi Yaptırırken Dikkat Edilmesi Gereken 10 Şey",
            Ozet = "Kurumsal web sitesi yaptırmadan önce sormanız gerekenler: alan adı kimin adına, site telefonda nasıl görünüyor, Google'da bulunur mu, bakımı kim yapacak?",
            Tarih = Tarih,
            Icerik = """
Web sitesi artık işletmenin vitrini. Müşteri sizi önce Google'da arıyor, sonra sitenize bakıp karar veriyor. Bu yüzden siteyi kimin, nasıl yaptığı en az tasarım kadar önemli. İşte teklif almadan önce kontrol etmeniz gereken 10 madde.

## 1. Alan adı ve hosting sizin adınıza mı?

Alan adı (ör. firmaniz.com) mutlaka **sizin adınıza** kayıtlı olmalı. Ajans değişse bile adresiniz sizde kalır. Hosting ve e-posta hesaplarının giriş bilgilerini de isteyin.

## 2. Telefonda nasıl görünüyor?

Ziyaretçilerin çoğu telefondan geliyor. Teklif aldığınız firmanın daha önce yaptığı siteleri kendi telefonunuzda açın: yazılar okunuyor mu, düğmeler kolay basılıyor mu?

## 3. Hızlı açılıyor mu?

Üç saniyede açılmayan siteyi ziyaretçilerin önemli bir kısmı kapatır. Google da yavaş siteleri geri sıralara iter. Görsellerin küçültülmesi ve sade kod hız için şarttır.

## 4. Google'da bulunacak şekilde mi hazırlanıyor?

Sayfa başlıkları, açıklamalar, site haritası ve Search Console kaydı baştan yapılmalı. Buna arama motoru optimizasyonu (SEO) denir; sonradan eklemek daha zahmetlidir.

## 5. İçeriği kendiniz değiştirebilecek misiniz?

Telefon numarası, fiyat ya da kampanya değiştiğinde her seferinde ajansa yazmak zorunda kalmamalısınız. Basit bir **yönetim paneli** isteyin.

## 6. SSL (https) var mı?

Adres çubuğunda kilit işareti yoksa tarayıcılar "güvenli değil" uyarısı gösterir. SSL sertifikası bugün ücretsiz kurulabiliyor; mutlaka olmalı.

## 7. Yedekleme yapılıyor mu?

Bir hata ya da saldırıda siteniz kaybolmamalı. Yedeklerin ne sıklıkla, nerede alındığını sorun.

## 8. İletişim kolay mı?

WhatsApp düğmesi, tıklayınca arayan telefon numarası ve harita konumu müşteriyi doğrudan size ulaştırır. Formlar tek başına yetmez.

## 9. Bakım ve destek kimde?

Site yayına girdikten sonra güncelleme, güvenlik ve küçük değişiklikler için kime ulaşacağınızı, ne kadar sürede dönüş alacağınızı netleştirin.

## 10. Sözleşmede ne yazıyor?

Teslim süresi, kaç revizyon hakkınız olduğu, yıllık yenileme ücretleri ve sitenin kaynak dosyalarının kime ait olduğu yazılı olmalı.

## Özetle

İyi bir web sitesi; sizin adınıza kayıtlı, telefonda hızlı, Google'da bulunan ve kendi başınıza güncelleyebildiğiniz bir sitedir. [Web sitesi kurulumu hizmetimize](/web-cozumleri) göz atabilir, ihtiyacınızı anlatarak ücretsiz teklif alabilirsiniz.
"""
        },
        new()
        {
            Kod = "web-sitesi-fiyatlari-neye-gore-degisir",
            Baslik = "Web Sitesi Fiyatları Neye Göre Değişir?",
            Ozet = "Aynı iş için çok farklı teklifler mi aldınız? Web sitesi fiyatını belirleyen tasarım, sayfa sayısı, panel, e-ticaret, hosting ve bakım kalemlerini sade bir dille anlattık.",
            Tarih = Tarih,
            Icerik = """
"Web sitesi kaç para?" sorusunun tek bir cevabı yok. Aynı işletme için bir firmadan çok düşük, başka bir firmadan birkaç kat fazla teklif gelebilir. Farkı anlamak için fiyatı oluşturan kalemleri bilmek gerekir.

## Hazır tema mı, özel tasarım mı?

Hazır bir temanın renk ve yazılarını değiştirmek hızlı ve ekonomiktir. Markanıza özel tasarım ise daha fazla emek ister ama sizi rakiplerden ayırır ve gereksiz kod taşımadığı için genelde daha hızlı açılır.

## Sayfa sayısı ve içerik

Tek sayfalık bir tanıtım sitesi ile hizmet, ürün, referans ve blog sayfaları olan bir kurumsal site aynı emeği gerektirmez. Metinleri ve fotoğrafları kimin hazırlayacağı da fiyatı etkiler.

## Yönetim paneli

İçeriği kendiniz güncellemek istiyorsanız siteye bir yönetim paneli eklenir. Panelin ne kadar esnek olacağı (yalnızca yazılar mı, ürünler, kampanyalar, görseller de mi) işçiliği değiştirir.

## E-ticaret ve özel özellikler

Online satış, ödeme altyapısı, stok ve sipariş takibi, randevu sistemi, üyelik ya da özel hesaplama araçları gibi özellikler basit bir tanıtım sitesine göre çok daha fazla geliştirme ve test ister.

## Alan adı, hosting ve e-posta

Bunlar genelde yıllık ödenen kalemlerdir. Teklifte dahil olup olmadıklarına ve ikinci yıldan itibaren yenileme ücretlerine dikkat edin.

## SEO ve hız çalışması

Sayfaların Google'a uygun hazırlanması, site haritası, yapısal veri ve hız iyileştirmeleri bazı tekliflerde vardır, bazılarında yoktur. Ucuz teklifin farkı çoğu zaman buradadır.

## Bakım ve destek

Güncellemeler, yedekleme ve küçük değişiklikler için aylık ya da yıllık bir bakım paketi olup olmadığını sorun. Bakımsız kalan siteler zamanla yavaşlar ve güvenlik açığı verir.

## Doğru teklifi nasıl alırsınız?

İhtiyacınızı ne kadar net anlatırsanız teklif de o kadar net olur: kaç sayfa, panel gerekli mi, online satış olacak mı, metinler hazır mı? Birkaç teklifi karşılaştırırken yalnızca toplam fiyata değil, yukarıdaki kalemlerin hangilerinin dahil olduğuna bakın.

İhtiyacınızı bize anlatın; size özel, kalem kalem açık bir teklif hazırlayalım: [Web çözümleri](/web-cozumleri).
"""
        },
        new()
        {
            Kod = "qr-menu-nedir",
            Baslik = "QR Menü Nedir? Restoran ve Kafeler İçin 7 Avantajı",
            Ozet = "QR menü ile müşterileriniz menüyü telefondan açar; fiyatı tek tıkla güncellersiniz, baskı masrafı biter. QR menünün nasıl çalıştığını ve avantajlarını anlattık.",
            Tarih = Tarih,
            Icerik = """
QR menü, masaya konan bir QR kodu telefon kamerasıyla okutunca açılan dijital menüdür. Müşteri uygulama indirmez; menü doğrudan tarayıcıda açılır.

## Nasıl çalışır?

İşletme, ürünlerini fotoğraf, açıklama ve fiyatlarıyla bir yönetim paneline girer. Sistem her masa için bir QR kod üretir. Kod yazdırılıp masaya konur; müşteri okuttuğunda güncel menü açılır.

## 1. Fiyatı anında güncellersiniz

Fiyat değiştiğinde menüleri yeniden bastırmanıza gerek kalmaz. Panelden değiştirdiğiniz fiyat o anda tüm masalarda güncellenir.

## 2. Baskı masrafı biter

Yıpranan, lekelenen, fiyatı eskiyen basılı menüler için düzenli baskı maliyeti ortadan kalkar.

## 3. Fotoğraflar satışı artırır

Ürün fotoğrafları müşterinin karar vermesini kolaylaştırır; özellikle tatlı ve içecek gibi ek siparişlerde fark yaratır.

## 4. Biten ürünü gizlersiniz

O gün kalmayan bir ürünü tek dokunuşla menüden kaldırırsınız; garson "o kalmadı" demek zorunda kalmaz.

## 5. Yabancı müşteriler için çoklu dil

Menünün İngilizce sürümü turistlerin siparişini kolaylaştırır.

## 6. Alerjen ve porsiyon bilgisi

Alerjen uyarıları ve porsiyon seçenekleri menüde açıkça yer alır; müşteri soru sormadan bilgiye ulaşır.

## 7. Garson çağırma

Bazı QR menü sistemleri masadan garson ya da hesap istemeyi de sağlar; yoğun saatlerde servis hızlanır.

## Kimler için uygun?

Restoran, kafe, pastane, bar, otel ve plaj işletmeleri gibi menüsü sık değişen veya yoğun çalışan her yer için uygundur.

[ÇevikPos QR Menü](/urunler/qrmenu) ile menünüzü dakikalar içinde dijitale taşıyabilirsiniz.
"""
        },
        new()
        {
            Kod = "magaza-iade-takibi-nasil-yapilir",
            Baslik = "Mağazalarda Tedarikçi İade Takibi Nasıl Yapılır?",
            Ozet = "Bozuk, hasarlı ya da tarihi geçen ürünlerin tedarikçiye iadesi unutulunca para kaybedilir. Market ve mağazalar için adım adım iade takibi yöntemini anlattık.",
            Tarih = Tarih,
            Icerik = """
Market, şarküteri ve zincir mağazalarda her gün bozuk, hasarlı ya da son kullanma tarihi geçmiş ürünler ayrılır. Bu ürünler tedarikçiye iade edilip bedeli alınmadıkça işletmenin parası firmada kalır. Sorun çoğu zaman iadenin unutulması ya da kanıtlanamamasıdır.

## Neden iadeler kaybolur?

- Kayıtlar defterde, kâğıtta ya da WhatsApp mesajlarında dağınık kalır.
- Firma temsilcisi geldiğinde kimse bekleyen listeyi bulamaz.
- Tedarikçi "teslim almadık" der, elinizde imzalı bir belge yoktur.
- Birden fazla şube varsa hangi şubede ne beklediği bilinmez.

## Adım 1: İadeyi ayrıldığı anda kaydedin

Ürün raftan ayrıldığı anda firma, ürün, adet ve tutar bilgisiyle kaydedilmeli. İsterseniz bir fotoğraf ekleyin; tartışmaya yer kalmaz.

## Adım 2: Firma firma takip edin

Hangi tedarikçide kaç iade ve ne kadar alacağınız olduğunu tek ekranda görün. En uzun bekleyen iadeler en üstte olsun.

## Adım 3: Gecikmeleri işaretleyin

Belirli bir günü (ör. 3 ya da 7 gün) geçen iadeler renkle işaretlenmeli ve hatırlatılmalı. Böylece firma aranıp iade hızlandırılır.

## Adım 4: Teslim tutanağıyla kapatın

Firma temsilcisi geldiğinde teslim edilen iadeleri seçin, teslim alan kişinin adını yazın ve tutanağı yazdırın. İmzalı tutanak, alacağınızın kanıtıdır.

## Adım 5: Raporlayın

Aylık, firma ve şube bazlı raporlar hangi tedarikçide sorun yaşandığını gösterir; muhasebeyle paylaşmak da kolaylaşır.

## Kâğıt yerine uygulama

Bu adımların hepsini kâğıtla yürütmek zordur. [İadeGo](/urunler/iadego) iade kaydını, firma bazlı takibi, gecikme uyarılarını ve teslim tutanağını tek uygulamada toplar; telefon, tablet ve bilgisayarda çalışır.
"""
        },
        new()
        {
            Kod = "online-davetiye-nasil-hazirlanir",
            Baslik = "Online Davetiye Nedir, Nasıl Hazırlanır?",
            Ozet = "Düğün, nişan, kına ve doğum günü için müzikli, animasyonlu online davetiye; WhatsApp'tan tek linkle paylaşılır, katılım yanıtları tek ekranda toplanır.",
            Tarih = Tarih,
            Icerik = """
Online davetiye, kâğıt davetiyenin telefonda açılan, müzikli ve animasyonlu hâlidir. Tek bir link olarak WhatsApp, SMS ya da sosyal medyadan paylaşılır.

## Kâğıt davetiyeye göre avantajları

- **Baskı ve dağıtım derdi yok:** Link saniyeler içinde herkese ulaşır.
- **Değişiklik kolay:** Saat ya da adres değişirse davetiye güncellenir, herkes yeni bilgiyi görür.
- **Katılım yanıtı (LCV):** Misafirler gelip gelmeyeceğini ve kaç kişi olacaklarını davetiyeden bildirir.
- **Konum:** Tek dokunuşla haritada yol tarifi açılır.
- **Takvime ekleme:** Misafir tarihi kendi takvimine ekler, unutmaz.
- **Fotoğraf albümü:** Etkinlikten sonra misafirler çektikleri fotoğrafları aynı linke yükleyebilir.

## Nasıl hazırlanır?

## 1. Şablon seçin

Düğün, nişan, kına, sünnet ya da doğum günü için uygun bir tasarım ve renk seçin.

## 2. Bilgileri girin

İsimler, tarih, saat, mekân ve kısa bir davet metni yazın. İsterseniz kendi fotoğrafınızı ve müziğinizi ekleyin.

## 3. Önizleyin ve paylaşın

Davetiyeyi telefonda önizleyin, ardından linki WhatsApp'tan gönderin.

## 4. Yanıtları takip edin

Kimlerin geleceğini ve toplam kişi sayısını tek ekranda görün; listeyi Excel olarak indirin.

## Kimler için uygun?

Davetli sayısı kalabalık, zamanı kısıtlı ya da misafirleri farklı şehirlerde olan herkes için pratik bir çözümdür.

[ÇevikPos Online Davetiye](/urunler/davetiye) ile davetiyenizi dakikalar içinde hazırlayabilirsiniz.
"""
        }
    ];
}
