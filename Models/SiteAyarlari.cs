using System.ComponentModel.DataAnnotations;

namespace CevikposWeb.Models;

/// <summary>Ana sayfadaki her şey. App_Data/ayarlar.json dosyasında saklanır.</summary>
public class SiteAyarlari
{
    public GenelAyarlar Genel { get; set; } = new();
    public VitrinAyarlari Vitrin { get; set; } = new();
    public List<Urun> Urunler { get; set; } = Urun.Varsayilanlar();
    public BolumAyarlari Bolumler { get; set; } = new();
    public HizmetAyarlari Hizmetler { get; set; } = new();
    public ProjeAyarlari Projeler { get; set; } = new();
    public BlogAyarlari Blog { get; set; } = new();
    public IletisimAyarlari Iletisim { get; set; } = new();
    /// <summary>Ana sayfa bölümlerinin sırası, görünürlüğü ve yönetimden eklenen özel bölümler.</summary>
    public DuzenAyarlari Duzen { get; set; } = new();
}

public class GenelAyarlar
{
    [Display(Name = "Marka adı"), Required(ErrorMessage = "Marka adı boş olamaz."), StringLength(40)]
    public string MarkaAdi { get; set; } = "Çevik*Pos*";

    /// <summary>Boşsa yerleşik logo işareti kullanılır.</summary>
    public string LogoYolu { get; set; } = "";

    [Display(Name = "Logonun yanında marka adını göster")]
    public bool MarkaAdiGoster { get; set; } = true;

    [Display(Name = "Sekme başlığı (SEO)"), Required(ErrorMessage = "Sekme başlığı boş olamaz."), StringLength(90)]
    public string SeoBaslik { get; set; } = YeniSeoBaslik;

    public const string EskiSeoBaslik = "ÇevikPos · Yazılım stüdyosu ve işletme uygulamaları";
    public const string YeniSeoBaslik = "ÇevikPos | Web Sitesi Kurulumu, Özel Yazılım ve İşletme Uygulamaları";
    public const string EskiSeoAciklama = "ÇevikPos; mağaza, restoran ve özel günler için kolay kullanılan uygulamalar geliştirir: İadeGo iade takibi, QR Menü, Online Davetiye ve ÇevikPOS satış yazılımı.";
    public const string YeniSeoAciklama = "Kurumsal web sitesi, e-ticaret ve işletmenize özel web yazılımı kuruyoruz. İadeGo iade takibi, QR Menü ve Online Davetiye gibi hazır uygulamalarla işinizi hızlandırın.";

    [Display(Name = "Google açıklaması (SEO)"), StringLength(300)]
    public string SeoAciklama { get; set; } = YeniSeoAciklama;

    [Display(Name = "Google Search Console doğrulama kodu"), StringLength(100)]
    [RegularExpression("^[A-Za-z0-9_-]*$", ErrorMessage = "Yalnızca kodun kendisini yapıştırın (content=\"...\" içindeki kısım).")]
    public string GoogleDogrulama { get; set; } = "";

    [Display(Name = "Alt bilgi metni"), StringLength(240)]
    public string AltBilgiMetni { get; set; } = "İşletmeler ve özel günler için kolay kullanılan, bulut tabanlı uygulamalar.";
}

public class VitrinAyarlari
{
    [Display(Name = "Üstteki küçük rozet"), StringLength(80)]
    public string Rozet { get; set; } = "Yazılım stüdyosu · Yerli ve özgün kod";

    [Display(Name = "Ana başlık"), Required(ErrorMessage = "Ana başlık boş olamaz."), StringLength(120)]
    public string Baslik { get; set; } = "Fikrinizi *çalışan yazılıma* dönüştürüyoruz";

    [Display(Name = "Açıklama"), StringLength(400)]
    public string AltMetin { get; set; } = "ÇevikPos; işletmeler için telefonda da bilgisayarda da çalışan uygulamalar tasarlar, geliştirir ve yayında tutar. Hazır ürünlerimizi hemen kullanın ya da size özel yazılımı birlikte kuralım.";

    [Display(Name = "Birinci düğme"), Required(ErrorMessage = "Düğme yazısı boş olamaz."), StringLength(40)]
    public string AnaDugme { get; set; } = "Ürünleri incele";

    [Display(Name = "İkinci düğme (WhatsApp)"), StringLength(40)]
    public string IkinciDugme { get; set; } = "Projenizi konuşalım";

    [Display(Name = "Terminaldeki son satır"), StringLength(90)]
    public string TerminalMesaji { get; set; } = "İhtiyacınızı anlatın, birlikte tasarlayıp kodlayalım.";

    public List<Sayi> Sayilar { get; set; } =
    [
        new() { Deger = "{urun_sayisi}", Aciklama = "ürün ve hizmet" },
        new() { Deger = "Uçtan uca", Aciklama = "tasarım · kod · yayın · destek" },
        new() { Deger = "Her cihaz", Aciklama = "telefon · tablet · bilgisayar" }
    ];
}

public class Sayi
{
    [StringLength(24)] public string Deger { get; set; } = "";
    [StringLength(60)] public string Aciklama { get; set; } = "";
}

public static class UrunDurumu
{
    public const string Canli = "canli";
    public const string Yakinda = "yakinda";
}

public class Urun
{
    [Display(Name = "Kısa kod")]
    [RegularExpression("^[a-z0-9-]{1,40}$", ErrorMessage = "Yalnızca küçük harf (Türkçe karakter olmadan), rakam ve tire kullanın.")]
    public string Id { get; set; } = "";

    [Display(Name = "Ürün adı"), Required(ErrorMessage = "Ürün adı boş olamaz."), StringLength(40)]
    public string Ad { get; set; } = "";

    [Display(Name = "Kısa tanım"), StringLength(60)]
    public string Kisa { get; set; } = "";

    [Display(Name = "Kimler için"), StringLength(70)]
    public string Kimin { get; set; } = "";

    [Display(Name = "Açıklama"), StringLength(400)]
    public string Aciklama { get; set; } = "";

    public List<string> Ozellikler { get; set; } = [];

    [Display(Name = "Adres (link)"), StringLength(200)]
    public string Adres { get; set; } = "";

    [Display(Name = "Durum")]
    public string Durum { get; set; } = UrunDurumu.Yakinda;

    [Display(Name = "Açık renk")] public string Renk1 { get; set; } = "#818cf8";
    [Display(Name = "Koyu renk")] public string Renk2 { get; set; } = "#4f46e5";
    [Display(Name = "İkon")] public string Ikon { get; set; } = "yildiz";

    /// <summary>Boşsa ikon gösterilir.</summary>
    public string LogoYolu { get; set; } = "";

    [Display(Name = "Sitede göster")]
    public bool Gorunur { get; set; } = true;

    public bool CanliMi => Durum == UrunDurumu.Canli && !string.IsNullOrWhiteSpace(Adres);

    public static List<Urun> Varsayilanlar() =>
    [
        new()
        {
            Id = "iadego", Ad = "İadeGo", Kisa = "Mağaza iade takibi",
            Kimin = "Market, şarküteri ve zincir mağazalar",
            Aciklama = "Tedarikçiye dönecek ürünleri saniyeler içinde kaydedin, firma firma takip edin, teslim tutanağıyla kapatın. Kayıp iade yok, unutulan alacak yok.",
            Ozellikler = ["10 saniyede iade kaydı", "Firma firma alacak takibi", "Teslim tutanağı ve Excel rapor"],
            Adres = "https://iadego.cevikpos.com", Durum = UrunDurumu.Canli,
            Renk1 = "#10b981", Renk2 = "#047857", Ikon = "iade", LogoYolu = "/img/iadego.png"
        },
        new()
        {
            Id = "qrmenu", Ad = "QR Menü", Kisa = "Temassız dijital menü",
            Kimin = "Restoran, kafe ve oteller",
            Aciklama = "Misafiriniz masadaki QR kodu okutur, menünüz telefonunda açılır. Ürünleri ve fiyatları anında güncelleyin; baskı masrafına son.",
            Ozellikler = ["Fotoğraflı, kategorili menü", "Fiyatları anında güncelleme", "Uygulama indirmeden açılır"],
            Renk1 = "#fbbf24", Renk2 = "#ea580c", Ikon = "qr", LogoYolu = "/img/qrmenu.png"
        },
        new()
        {
            Id = "davetiye", Ad = "Online Davetiye", Kisa = "Dijital davetiye ve LCV",
            Kimin = "Düğün, nişan, kına ve özel günler",
            Aciklama = "Özel gününüz için şık bir davetiye sayfası hazırlayın, linki WhatsApp'tan paylaşın, katılım yanıtlarını tek ekranda toplayın.",
            Ozellikler = ["Size özel tasarım ve fotoğraf", "Konum, tarih ve geri sayım", "Katılım (LCV) takibi"],
            Renk1 = "#fb7185", Renk2 = "#c026d3", Ikon = "davetiye", LogoYolu = "/img/davetiye.png"
        },
        new()
        {
            Id = "cevikpos", Ad = "ÇevikPOS", Kisa = "Satış noktası (POS) yazılımı",
            Kimin = "Perakende, restoran ve kafeler",
            Aciklama = "Kasada hızlı satış, stok ve şube yönetimi tek yazılımda. İnternet kesilse de satış sürer, bağlantı gelince veriler buluta aktarılır.",
            Ozellikler = ["Hızlı satış ekranı", "İnternetsiz çalışma, bulut eşitleme", "Çok şube, tek merkezden yönetim"],
            Renk1 = "#38bdf8", Renk2 = "#4f46e5", Ikon = "pos", LogoYolu = "/img/cevikpos.png"
        },
        .. SonradanEklenenler()
    ];

    /// <summary>İlk kurulumdan sonra çıkan ürünler; kayıtlı siteye bir kez eklenir (bkz. AyarDeposu.UrunleriGuncelle).</summary>
    public static List<Urun> SonradanEklenenler() =>
    [
        new()
        {
            Id = "rendy", Ad = "Rendy", Kisa = "Randevu ve işletme yönetimi",
            Kimin = "Kuaför, güzellik merkezi, klinik ve stüdyolar",
            Aciklama = "Müşteriniz boş saatleri görür, uygulama indirmeden randevusunu kendisi alır. Takvim, hatırlatma, kasa, müşteri ve personel yönetimi tek panelde.",
            Ozellikler = ["7/24 açık online randevu sayfası", "Randevu hatırlatmaları", "Kasa, müşteri ve personel yönetimi"],
            Adres = "https://rendy.com.tr", Durum = UrunDurumu.Canli,
            Renk1 = "#14b8a6", Renk2 = "#0f766e", Ikon = "takvim", LogoYolu = "/img/rendy.svg"
        },
        new()
        {
            Id = "firmaradar", Ad = "FirmaRadar", Kisa = "Yeni müşteri bulma ve satış takibi",
            Kimin = "Satış ekipleri, ajanslar ve toptancılar",
            Aciklama = "İl, ilçe ve sektör seçin; firmalar telefonu, sitesi ve bulunabilen e-postasıyla listenize gelsin. Mail ve SMS'i aynı panelden gönderin, satışı takip edin.",
            Ozellikler = ["276 hazır sektörle firma arama", "Tek panelden mail ve SMS", "Satış takibi ve Excel'e aktarma"],
            Adres = "https://firmaradar.cevikpos.com", Durum = UrunDurumu.Canli,
            Renk1 = "#34d399", Renk2 = "#1f2937", Ikon = "arama", LogoYolu = "/img/firmaradar.svg"
        }
    ];
}

public class BolumAyarlari
{
    [Display(Name = "Menü ve etiket adı"), Required(ErrorMessage = "Boş olamaz."), StringLength(30)]
    public string UrunlerEtiket { get; set; } = "Ürünlerimiz";
    [Display(Name = "Başlık"), StringLength(120)]
    public string UrunlerBaslik { get; set; } = "Her işe uygun, *çevik* bir uygulama";
    [Display(Name = "Açıklama"), StringLength(300)]
    public string UrunlerAlt { get; set; } = "Her ürünümüz kendi adresinde çalışır. Kartın üzerine tıklayın, doğrudan uygulamaya geçin.";

    [Display(Name = "Canlı ürün düğmesi"), Required(ErrorMessage = "Boş olamaz."), StringLength(40)]
    public string CanliDugme { get; set; } = "Uygulamaya git";
    [Display(Name = "Yakında ürün düğmesi"), Required(ErrorMessage = "Boş olamaz."), StringLength(40)]
    public string YakindaDugme { get; set; } = "Yakında yayında";
    [Display(Name = "Yakında düğmesinin alt yazısı"), StringLength(60)]
    public string YakindaDugmeAlt { get; set; } = "Haber almak için yazın";

    [Display(Name = "Menü ve etiket adı"), Required(ErrorMessage = "Boş olamaz."), StringLength(30)]
    public string NedenEtiket { get; set; } = "Neden ÇevikPos";
    [Display(Name = "Başlık"), StringLength(120)]
    public string NedenBaslik { get; set; } = "Karmaşık değil, *işinize odaklı*";
    [Display(Name = "Açıklama"), StringLength(300)]
    public string NedenAlt { get; set; } = "Uygulamalarımızı sahadaki ihtiyaçlarla birlikte tasarlıyoruz: az tık, net ekranlar, hızlı sonuç.";

    public List<NedenMaddesi> NedenMaddeleri { get; set; } =
    [
        new() { Ikon = "simsek", Renk1 = "#6366f1", Renk2 = "#4338ca", Baslik = "Dakikalar içinde kurulum", Metin = "Kurulum ve eğitim derdi yok. Hesabınızı açın, aynı gün kullanmaya başlayın." },
        new() { Ikon = "cihaz", Renk1 = "#ec4899", Renk2 = "#be185d", Baslik = "Her cihazda çalışır", Metin = "Telefon, tablet ve bilgisayarda aynı kolay deneyim. Uygulama indirmek gerekmez." },
        new() { Ikon = "kalkan", Renk1 = "#10b981", Renk2 = "#047857", Baslik = "Güvenli altyapı", Metin = "Şifreli bağlantı, kullanıcıya göre yetki ve düzenli yedekleme ile verileriniz korunur." },
        new() { Ikon = "sohbet", Renk1 = "#f59e0b", Renk2 = "#ea580c", Baslik = "Yakın destek", Metin = "Sorunuz olduğunda karşınızda bir çağrı merkezi değil, ürünü geliştiren ekip var." }
    ];

    [Display(Name = "Menü ve etiket adı"), Required(ErrorMessage = "Boş olamaz."), StringLength(30)]
    public string SurecEtiket { get; set; } = "Nasıl çalışıyoruz";
    [Display(Name = "Başlık"), StringLength(120)]
    public string SurecBaslik { get; set; } = "Fikirden *canlı ürüne*";
    [Display(Name = "Açıklama"), StringLength(300)]
    public string SurecAlt { get; set; } = "Her projeyi aynı disiplinle yürütüyoruz: önce dinliyor, sonra tasarlıyor, test ederek kodluyor ve yayına aldıktan sonra da yanınızda kalıyoruz.";

    public List<SurecAdimi> SurecAdimlari { get; set; } =
    [
        new() { Baslik = "Dinliyoruz", Metin = "İşinizi yerinde anlıyoruz: hangi adım zaman kaybettiriyor, hangi bilgi kayboluyor?" },
        new() { Baslik = "Tasarlıyoruz", Metin = "Ekranları sizinle birlikte çiziyoruz. Kod yazmadan önce akışı birlikte onaylıyoruz." },
        new() { Baslik = "Geliştiriyoruz", Metin = "Modern altyapıyla, test ederek kodluyoruz. İlerlemeyi adım adım görürsünüz." },
        new() { Baslik = "Yayına alıyoruz", Metin = "Kurulum, veri aktarımı ve ekip eğitimi bizden. Sizin işiniz sadece kullanmak." },
        new() { Baslik = "Yanınızdayız", Metin = "Güncellemeler, yedekler ve destek sürer. Geri bildiriminiz bir sonraki sürüme girer." }
    ];

    [Display(Name = "Teknoloji şeridi başlığı"), StringLength(60)]
    public string TeknolojiBaslik { get; set; } = "Kullandığımız teknolojiler";
    [Display(Name = "Teknolojiler (virgülle ayırın)"), StringLength(500)]
    public string Teknolojiler { get; set; } = "ASP.NET Core, C#, Laravel, PHP, Next.js, React, TypeScript, MySQL, REST API, PWA";

    [Display(Name = "Menü ve etiket adı"), Required(ErrorMessage = "Boş olamaz."), StringLength(30)]
    public string IletisimEtiket { get; set; } = "İletişim";
    [Display(Name = "Başlık"), StringLength(120)]
    public string IletisimBaslik { get; set; } = "Aklınızdaki projeyi *konuşalım*";
    [Display(Name = "Açıklama"), StringLength(400)]
    public string IletisimMetin { get; set; } = "Hazır ürünlerimizden biri mi, yoksa size özel bir yazılım mı? Yazın; kısa bir görüşmeyle ihtiyacınızı netleştirip size en uygun yolu birlikte seçelim.";
}

/// <summary>"Web yazılım çözümleri" bölümü: ÇevikPos'un sunduğu web sitesi ve yazılım hizmetleri.</summary>
public class HizmetAyarlari
{
    [Display(Name = "Bölümü sitede göster")]
    public bool Gorunur { get; set; } = true;

    [Display(Name = "Menü ve etiket adı"), Required(ErrorMessage = "Boş olamaz."), StringLength(30)]
    public string Etiket { get; set; } = "Web çözümleri";

    [Display(Name = "Başlık"), StringLength(120)]
    public string Baslik { get; set; } = "İşletmenize özel *web yazılım çözümleri*";

    [Display(Name = "Açıklama"), StringLength(300)]
    public string Alt { get; set; } = "Kurumsal web sitesinden size özel yönetim paneline kadar; tasarlıyor, kodluyor, yayına alıyor ve bakımını üstleniyoruz. Tek muhatap, uçtan uca hizmet.";

    [Display(Name = "Teklif düğmesi"), Required(ErrorMessage = "Boş olamaz."), StringLength(40)]
    public string Dugme { get; set; } = "Ücretsiz teklif alın";

    [Display(Name = "Düğmenin yanındaki yazı"), StringLength(120)]
    public string DugmeAlt { get; set; } = "İhtiyacınızı anlatın, aynı gün size özel teklif hazırlayalım.";

    [Display(Name = "WhatsApp hazır mesajı"), StringLength(200)]
    public string WhatsappMesaji { get; set; } = "Merhaba, web sitesi / yazılım hizmetiniz hakkında teklif almak istiyorum.";

    public List<Hizmet> Maddeler { get; set; } =
    [
        new() { Ikon = "web", Renk1 = "#818cf8", Renk2 = "#4f46e5", Baslik = "Kurumsal web sitesi", Metin = "Firmanızı en iyi anlatan, hızlı açılan, telefonda kusursuz görünen ve Google'da bulunan bir site.", Etiketler = "Mobil uyumlu, SEO, Yönetim paneli" },
        new() { Ikon = "sepet", Renk1 = "#f472b6", Renk2 = "#be185d", Baslik = "E-ticaret sitesi", Metin = "Ürünlerinizi internetten satın: ürün, stok, sipariş ve müşteri takibi tek panelde.", Etiketler = "Sipariş takibi, Stok, Kampanya" },
        new() { Ikon = "kod", Renk1 = "#c084fc", Renk2 = "#7c3aed", Baslik = "Size özel web yazılımı", Metin = "Excel'le, kâğıtla yürüyen işlerinizi size özel bir web uygulamasına taşıyalım: talep, stok, randevu, rapor.", Etiketler = "Özel panel, Kullanıcı yetkileri, Raporlar" },
        new() { Ikon = "cihaz", Renk1 = "#22d3ee", Renk2 = "#0e7490", Baslik = "Telefona kurulan web uygulaması", Metin = "Mağazadan indirmeden telefonun ana ekranına eklenen, uygulama gibi çalışan web uygulamaları (PWA).", Etiketler = "Ana ekrana ekle, Bildirim, Her cihaz" },
        new() { Ikon = "sunucu", Renk1 = "#34d399", Renk2 = "#047857", Baslik = "Alan adı, hosting ve e-posta", Metin = "Alan adı, sunucu, SSL ve kurumsal e-posta kurulumu bizden; siteniz güvenle yayında kalsın.", Etiketler = "SSL, Kurumsal e-posta, Yedekleme" },
        new() { Ikon = "kalkan", Renk1 = "#fbbf24", Renk2 = "#ea580c", Baslik = "Bakım ve destek", Metin = "Güncelleme, yedekleme, güvenlik ve içerik değişiklikleri bizde; siz işinize odaklanın.", Etiketler = "Düzenli yedek, Güvenlik, Hızlı destek" }
    ];

    /// <summary>Web çözümleri sayfasındaki sık sorulan sorular (Google'da soru-cevap olarak da görünebilir).</summary>
    public List<Soru> Sorular { get; set; } =
    [
        new() { Baslik = "Web sitesi kaç günde hazır olur?", Cevap = "İçerikler hazırsa kurumsal bir site genellikle 1–2 hafta içinde yayına alınır. Kapsamı ilk görüşmede netleştirip size kesin bir tarih veriyoruz." },
        new() { Baslik = "Web sitesi fiyatları nasıl belirleniyor?", Cevap = "Sayfa sayısı, tasarım, yönetim paneli ve entegrasyon ihtiyacına göre size özel teklif hazırlıyoruz. İlk görüşme ve teklif ücretsizdir." },
        new() { Baslik = "Siteyi sonradan kendim güncelleyebilir miyim?", Cevap = "Evet. Sitenize yönetim paneli ekliyoruz; metin, görsel ve ürünleri kod bilmeden kendiniz değiştirebilirsiniz." },
        new() { Baslik = "Alan adı, hosting ve e-posta da sizden mi?", Cevap = "İsterseniz alan adı, hosting, SSL sertifikası ve kurumsal e-posta kurulumunu da biz yapıyoruz. Mevcut hizmetlerinizle çalışmaya devam etmek de mümkün." },
        new() { Baslik = "Sitem Google'da çıkar mı?", Cevap = "Siteleri hızlı açılan, mobil uyumlu ve arama motorlarına uygun yapıda kuruyor, Google Search Console kaydını yapıyoruz. Sıralama zamanla içerik ve rekabete göre oluşur." },
        new() { Baslik = "Yayından sonra destek veriyor musunuz?", Cevap = "Evet. Bakım hizmetiyle güncelleme, yedekleme, güvenlik ve içerik değişikliklerini biz üstleniyoruz; sorunuz olduğunda doğrudan geliştirici ekiple konuşursunuz." }
    ];
}

public class Soru
{
    [StringLength(120)] public string Baslik { get; set; } = "";
    [StringLength(500)] public string Cevap { get; set; } = "";
}

public class Hizmet
{
    public string Ikon { get; set; } = "yildiz";
    public string Renk1 { get; set; } = "#818cf8";
    public string Renk2 { get; set; } = "#4f46e5";
    [StringLength(60)] public string Baslik { get; set; } = "";
    [StringLength(240)] public string Metin { get; set; } = "";

    /// <summary>Kartın altındaki küçük etiketler, virgülle ayrılmış.</summary>
    [StringLength(120)] public string Etiketler { get; set; } = "";

    public IEnumerable<string> EtiketListesi() =>
        Etiketler.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Take(4);
}

public class SurecAdimi
{
    [StringLength(40)] public string Baslik { get; set; } = "";
    [StringLength(200)] public string Metin { get; set; } = "";
}

public class NedenMaddesi
{
    public string Ikon { get; set; } = "yildiz";
    public string Renk1 { get; set; } = "#6366f1";
    public string Renk2 { get; set; } = "#4338ca";
    [StringLength(60)] public string Baslik { get; set; } = "";
    [StringLength(240)] public string Metin { get; set; } = "";
}

public class IletisimAyarlari
{
    [Display(Name = "WhatsApp numarası"), StringLength(20)]
    [RegularExpression(@"^[0-9 +()\-]*$", ErrorMessage = "Yalnızca rakam, boşluk ve + ( ) - kullanın.")]
    public string Whatsapp { get; set; } = "";

    [Display(Name = "WhatsApp alt yazısı"), StringLength(60)]
    public string WhatsappAltYazi { get; set; } = "Hemen yazın, hızlı dönelim";

    [Display(Name = "WhatsApp hazır mesajı"), StringLength(200)]
    public string WhatsappMesaji { get; set; } = "Merhaba, ÇevikPos ürünleri hakkında bilgi almak istiyorum.";

    [Display(Name = "Telefon"), StringLength(24)]
    [RegularExpression(@"^[0-9 +()\-]*$", ErrorMessage = "Yalnızca rakam, boşluk ve + ( ) - kullanın.")]
    public string Telefon { get; set; } = "";

    [Display(Name = "E-posta"), StringLength(120)]
    [RegularExpression(@"^$|^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Geçerli bir e-posta adresi yazın.")]
    public string Eposta { get; set; } = "";

    [Display(Name = "Adres"), StringLength(200)]
    public string Adres { get; set; } = "";

    /// <summary>Tam adres ya da yalnızca hesap adı ("@cevikpos"). Eski kayıtlarda bu alan yoksa buradaki değer kullanılır; panelde boşaltılırsa boş kalır.</summary>
    [Display(Name = "Instagram"), StringLength(200)]
    public string Instagram { get; set; } = "https://www.instagram.com/cevikpos";

    [Display(Name = "LinkedIn"), StringLength(200)]
    public string Linkedin { get; set; } = "";

    /// <summary>KVKK metinlerindeki veri sorumlusu (şirket yoksa işletme sahibinin adı soyadı).</summary>
    [Display(Name = "Veri sorumlusu"), StringLength(120)]
    public string VeriSorumlusu { get; set; } = VarsayilanVeriSorumlusu;

    /// <summary>Panelde boş bırakılırsa kullanılan veri sorumlusu.</summary>
    public const string VarsayilanVeriSorumlusu = "Melik Çevik";

    [Display(Name = "KVKK başvuru e-postası"), StringLength(120)]
    [RegularExpression(@"^$|^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Geçerli bir e-posta adresi yazın.")]
    public string KvkkEposta { get; set; } = "";

    [Display(Name = "Yazılı başvuru adresi"), StringLength(250)]
    public string KvkkAdres { get; set; } = "";
}

public class BlogAyarlari
{
    [Display(Name = "Blogu sitede göster")]
    public bool Gorunur { get; set; } = true;

    [Display(Name = "Menü adı"), Required(ErrorMessage = "Boş olamaz."), StringLength(30)]
    public string Etiket { get; set; } = "Blog";

    [Display(Name = "Sayfa başlığı"), Required(ErrorMessage = "Boş olamaz."), StringLength(120)]
    public string Baslik { get; set; } = "Rehber ve *ipuçları*";

    [Display(Name = "Açıklama"), StringLength(300)]
    public string Alt { get; set; } = "Web sitesi, işletme yazılımları ve dijitalleşme üzerine sade, işinize yarayacak yazılar.";

    public List<BlogYazisi> Yazilar { get; set; } = BlogYazisi.Varsayilanlar();
}

public class BlogYazisi
{
    [Display(Name = "Adres (kısa kod)"), StringLength(80)]
    public string Kod { get; set; } = "";

    [Display(Name = "Başlık"), Required(ErrorMessage = "Başlık boş olamaz."), StringLength(110)]
    public string Baslik { get; set; } = "";

    [Display(Name = "Özet (Google açıklaması)"), Required(ErrorMessage = "Özet boş olamaz."), StringLength(180)]
    public string Ozet { get; set; } = "";

    [Display(Name = "Yazı"), Required(ErrorMessage = "Yazı boş olamaz."), StringLength(20000)]
    public string Icerik { get; set; } = "";

    [Display(Name = "Yayın tarihi")]
    public DateOnly Tarih { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);

    [Display(Name = "Sitede göster")]
    public bool Gorunur { get; set; } = true;

    /// <summary>Okuma süresi (dakika); dakikada ~200 kelime.</summary>
    public int OkumaDakikasi() => Math.Max(1, (int)Math.Round(Icerik.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length / 200.0));

    public static List<BlogYazisi> Varsayilanlar() => BlogVarsayilanlari.Yazilar();
}
