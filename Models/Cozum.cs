namespace CevikposWeb.Models;

/// <summary>
/// Google'da aranan hizmetlerin kendi sayfaları (/cozumler/{Kod}) ve ürün sayfalarının ek metinleri.
/// Metinler buradadır; yalnızca gerçekten verilen hizmet ve ürünlerde olan özellik yazılır.
/// Yeni sayfa eklemek için listeye bir Cozum ekleyin: menü, alt bilgi ve site haritasına kendiliğinden girer.
/// </summary>
public sealed record Cozum(string Kod, string Ad, string SeoBaslik, string Aciklama, string Baslik, string Giris)
{
    public required (string Baslik, string Metin)[] Kapsam { get; init; }
    public required string UygunBaslik { get; init; }
    public required string[] Uygun { get; init; }
    public required (string Baslik, string Metin)[] Anlatim { get; init; }
    public required (string Soru, string Cevap)[] Sorular { get; init; }
    /// <summary>Örnek olarak gösterilecek proje (Projeler panelindeki kısa kod); gizliyse görünmez.</summary>
    public string Proje { get; init; } = "";
    /// <summary>İlgili hazır ürünler (ürün kısa kodları).</summary>
    public string[] Urunler { get; init; } = [];
    /// <summary>Web çözümleri kartından bu sayfaya bağlantı verilecek hizmetin kısa kodu.</summary>
    public string Hizmet { get; init; } = "";

    public static Cozum? Bul(string kod) => Hepsi.FirstOrDefault(c => c.Kod == kod);
    public static Cozum? HizmetIcin(string hizmetKodu) => Hepsi.FirstOrDefault(c => c.Hizmet == hizmetKodu);

    public static readonly IReadOnlyList<Cozum> Hepsi =
    [
        new("kurumsal-web-sitesi", "Kurumsal web sitesi",
            "Kurumsal Web Sitesi: Şirketler İçin Web Tasarım | ÇevikPos",
            "Şirketiniz için telefonda hızlı açılan, Google'a uygun kurumsal web sitesi. Tasarım, yönetim paneli, alan adı, hosting ve kurumsal e-posta tek elden.",
            "Şirketiniz için *kurumsal web sitesi*",
            "Müşteri sizi aramadan önce Google'a bakar. Ne iş yaptığınızı açıkça anlatan, telefonda hızlı açılan ve kendiniz güncelleyebildiğiniz bir şirket sitesi kuruyoruz.")
        {
            Hizmet = "kurumsal-web-sitesi", Proje = "rendy",
            Kapsam =
            [
                ("Size özel tasarım", "Hazır tema değil. Logonuza, renginize ve sektörünüze göre çizilir; yayına çıkmadan önce onayınıza sunulur."),
                ("Yönetim paneli", "Yazı, fotoğraf, telefon ve hizmetlerinizi kod bilmeden kendiniz değiştirirsiniz."),
                ("Google'a uygun yapı", "Sayfa başlıkları, açıklamalar, site haritası ve Search Console kaydı kurulumla birlikte yapılır."),
                ("Alan adı, hosting, e-posta", "firmaniz.com adresi, SSL sertifikası ve info@ ile başlayan kurumsal e-posta kurulumu."),
                ("Kolay ulaşım", "WhatsApp düğmesi, dokununca arayan telefon ve harita bağlantısı her sayfada elinizin altında."),
                ("Bakım ve yedek", "Güncelleme, yedekleme ve küçük değişiklikler için yayından sonra da yanınızdayız."),
            ],
            UygunBaslik = "Kimler için uygun?",
            Uygun = ["Yeni kurulan şirketler", "Sitesi eskiyen ya da telefonda bozuk görünen firmalar", "Usta, servis ve yerel hizmet işletmeleri", "Klinik, ofis ve danışmanlık firmaları", "Üretici ve toptancılar"],
            Anlatim =
            [
                ("Kurumsal bir sitede hangi sayfalar olmalı?", "Çoğu işletme için ana sayfa, hizmetler, hakkımızda, yapılan işler ve iletişim yeterlidir. Birden fazla hizmetiniz varsa her birine ayrı sayfa açmak faydalıdır: Google'da “kombi servisi” arayan biri, o işi anlatan sayfaya doğrudan ulaşır."),
                ("Süreç nasıl ilerliyor?", "Önce ne yaptığınızı ve müşterinizin kim olduğunu konuşuyoruz. Ardından tasarımı görsel olarak gönderiyoruz. Onayınızdan sonra kodluyor, içeriği yerleştiriyor ve yayına alıyoruz."),
            ],
            Sorular =
            [
                ("Kurumsal web sitesi ne kadar sürede hazır olur?", "Metin ve fotoğraflar hazırsa genellikle 1–2 hafta içinde yayına alınır. Kesin tarihi ilk görüşmede veriyoruz."),
                ("Kurumsal web sitesi fiyatı ne kadar?", "Sayfa sayısı, tasarım ve panel ihtiyacına göre değişir. İhtiyacınızı yazın, kalem kalem açık bir teklif hazırlayalım. İlk görüşme ve teklif ücretsizdir."),
                ("Mevcut sitemi yenileyebilir misiniz?", "Evet. Alan adınız aynı kalır, içeriğiniz taşınır. Google'daki eski sayfa adresleriniz yenilerine yönlendirilir."),
            ]
        },
        new("e-ticaret-sitesi", "E-ticaret (satış) sitesi",
            "E-Ticaret Sitesi Kurulumu: Kendi Satış Siteniz | ÇevikPos",
            "Ürünlerinizi kendi sitenizden satın: sepet, sipariş takibi, stok, kampanya ve yönetim paneli. Şirketinize özel e-ticaret ve web satış sitesi kurulumu.",
            "Ürünlerinizi *kendi sitenizden* satın",
            "Pazaryerlerine bağlı kalmadan kendi adınızla satış yapın. Ürün, stok, sipariş ve müşterilerinizi tek panelden yönettiğiniz bir satış sitesi kuruyoruz.")
        {
            Hizmet = "e-ticaret-sitesi", Proje = "kuantum-guvenlik",
            Kapsam =
            [
                ("Ürün ve kategori yönetimi", "Fotoğraf, fiyat, stok ve kategorileri panelden girersiniz. Çok ürün varsa Excel ile toplu yüklenebilir."),
                ("Sepet ve sipariş takibi", "Müşteri sipariş verir, durumunu görür. Siz yeni siparişi panelden onaylar, hazırlar ve kapatırsınız."),
                ("Ödeme seçenekleri", "Havale/EFT ile başlayabilirsiniz. Kartla ödeme, anlaştığınız ödeme kuruluşunun hesabıyla siteye bağlanır."),
                ("Kampanya ve kupon", "İndirim, kupon ve öne çıkan ürünleri kendiniz tanımlarsınız."),
                ("Teklif ve keşif talebi", "Fiyatı duruma göre değişen işlerde müşteri sepet yerine teklif ya da keşif isteyebilir."),
                ("Google'da ürün sayfaları", "Her ürün ve kategori kendi başlığı ve adresiyle açılır, site haritasına eklenir."),
            ],
            UygunBaslik = "Kimler için uygun?",
            Uygun = ["Mağazası olup internetten de satmak isteyenler", "Pazaryeri komisyonunu azaltmak isteyenler", "Bayisine sipariş ekranı açmak isteyen toptancılar", "Ürünle birlikte montaj ya da hizmet satanlar"],
            Anlatim =
            [
                ("Hazır e-ticaret paketi mi, özel site mi?", "Az ürünle hızlı başlamak istiyorsanız aylık ücretli hazır paketler yeterli olabilir. Montaj seçeneği, dolar kuruyla fiyat, bayi fiyatı ya da keşif talebi gibi size özgü bir akış varsa özel site daha doğru olur. Hangisinin size uyduğunu ilk görüşmede açıkça söylüyoruz."),
                ("Satışa başlamadan önce neler gerekir?", "Ürün fotoğrafları ve fiyatları, şirket bilgileriniz, teslimat ve iade koşullarınız, bir de ödeme alacağınız hesap. Eksik olanları birlikte listeler, sırayla tamamlarız."),
            ],
            Sorular =
            [
                ("E-ticaret sitesi kurmak için şirket gerekir mi?", "İnternetten düzenli satış ticari faaliyettir; genelde en az şahıs şirketi gerekir. Size uygun olanı mali müşavirinize danışın. Site hazırlığını bu sırada yürütebiliriz."),
                ("Ürünleri ben mi gireceğim?", "İsterseniz siz panelden girersiniz, isterseniz ilk yüklemeyi biz yaparız. Ürün listeniz Excel'deyse toplu aktarılabilir."),
                ("Kartla ödeme alabilir miyim?", "Evet. Bir ödeme kuruluşuyla kendi adınıza sözleşme yaparsınız, biz siteye bağlarız. Komisyon ve ödeme günü o kuruluşa bağlıdır."),
            ]
        },
        new("pazarlama-ve-tanitim-sitesi", "Pazarlama ve tanıtım sitesi",
            "Tanıtım ve Pazarlama Sitesi, Landing Page | ÇevikPos",
            "Reklam ve kampanyalarınız için tek hedefe odaklanan tanıtım sitesi: hızlı açılış, WhatsApp ve form ile talep toplama, ziyaret ve dönüşüm ölçümü.",
            "Ziyaretçiyi müşteriye çeviren *tanıtım sitesi*",
            "Google ya da Instagram reklamı veriyorsanız ziyaretçinin düştüğü sayfa sonucu belirler. Tek ürünü ya da hizmeti anlatan, tek adıma yönlendiren pazarlama sayfaları hazırlıyoruz.")
        {
            Proje = "firmaradar", Urunler = ["firmaradar"],
            Kapsam =
            [
                ("Tek hedefli sayfa", "Arama, WhatsApp ya da form: sayfanın tamamı seçtiğiniz tek adıma yönlendirir."),
                ("Hızlı açılış", "Reklamdan gelen ziyaretçi beklemez. Görseller küçültülür, gereksiz kod eklenmez."),
                ("Talep toplama", "Form ve WhatsApp mesajları size ulaşır; müşterinin hangi hizmeti sorduğu mesajda hazır yazar."),
                ("Ölçüm", "İsterseniz Google Analytics ve reklam dönüşüm ölçümü bağlanır; hangi reklamın işe yaradığını görürsünüz."),
                ("Kampanyaya göre değişiklik", "Başlık, fiyat ve görselleri panelden değiştirip yeni kampanyaya hazır edersiniz."),
                ("Paylaşım görünümü", "Link WhatsApp ve sosyal medyada başlığı ve görseliyle düzgün görünür."),
            ],
            UygunBaslik = "Ne zaman işe yarar?",
            Uygun = ["Google veya Instagram reklamı verirken", "Yeni bir ürün ya da şube duyururken", "Tek bir hizmeti öne çıkarırken", "Etkinlik ve ön kayıt toplarken"],
            Anlatim =
            [
                ("Kurumsal siteden farkı ne?", "Kurumsal site şirketinizin tamamını anlatır. Tanıtım sayfası ise tek bir teklifi anlatır ve ziyaretçiden tek bir şey ister. Reklam bütçesi harcıyorsanız ikisi birlikte daha iyi çalışır."),
                ("Reklamı da siz mi yönetiyorsunuz?", "Bizim işimiz sayfa ve yazılım. Reklamı siz ya da ajansınız yönetir; biz sayfayı reklama uygun hazırlar, ölçüm kodlarını ekleriz."),
            ],
            Sorular =
            [
                ("Tanıtım sitesi tek sayfa mı olur?", "Çoğunlukla evet. Birden fazla hizmet için reklam verecekseniz her hizmete ayrı sayfa açmak daha iyi sonuç verir."),
                ("Mevcut siteme eklenebilir mi?", "Evet. Alan adınızın altında ayrı bir sayfa ya da alt alan adı olarak yayınlanabilir."),
            ]
        },
        new("ozel-yazilim", "İşletmeye özel yazılım",
            "Özel Yazılım Geliştirme: Şirketinize Özel Program | ÇevikPos",
            "Excel ve kâğıtla yürüyen işleriniz için şirketinize özel web yazılımı: talep, sipariş, stok, randevu, rapor ve kullanıcı yetkileri tek panelde.",
            "İşinize göre yazılmış *özel yazılım*",
            "Hazır programlar işinizin yarısını karşılıyor, kalanını Excel ve WhatsApp ile mi yürütüyorsunuz? Kendi akışınıza göre çalışan, tarayıcıdan açılan bir program geliştiriyoruz.")
        {
            Hizmet = "size-ozel-web-yazilimi", Proje = "firmaradar", Urunler = ["iadego", "rendy", "firmaradar"],
            Kapsam =
            [
                ("Kendi iş akışınız", "Ekranlar sizin adımlarınıza göre çizilir. Kullanmadığınız menüler olmaz."),
                ("Kullanıcı ve yetki", "Kim neyi görür, kim onaylar siz belirlersiniz. Şube bazlı yetki verilebilir."),
                ("Rapor ve Excel", "Günlük ve aylık raporlar ekranda; isterseniz Excel olarak iner."),
                ("Mevcut veriniz", "Excel listeleriniz yeni programa aktarılır, sıfırdan başlamazsınız."),
                ("Her cihazda", "Bilgisayar, tablet ve telefonda aynı program çalışır; kurulum gerekmez."),
                ("Yedek ve bakım", "Düzenli yedek, güncelleme ve geliştirmeyi yapan kişiyle doğrudan iletişim."),
            ],
            UygunBaslik = "Hangi işler için?",
            Uygun = ["Sipariş, talep ve iş emri takibi", "Servis ve saha ekibi takibi", "Stok, depo ve iade takibi", "Randevu ve müşteri takibi", "Bayi ve şube yönetimi", "Teklif hazırlama ve onay"],
            Anlatim =
            [
                ("Hazır program mı, özel yazılım mı?", "Muhasebe ve e-fatura gibi herkes için aynı olan işlerde hazır program daha ucuz ve hızlıdır. İşinizi rakiplerinizden ayıran, hazır programa sığmayan kısım için özel yazılım mantıklıdır. İkisi birlikte de kullanılabilir."),
                ("Küçük başlayıp büyütün", "Bütün ihtiyacı tek seferde yazmak yerine en çok zaman kaybettiren işle başlıyoruz. Ekip kullanmaya başlayınca sıradaki adımı gerçek kullanıma göre belirliyoruz. Böylece hem bütçe hem risk küçük kalır."),
            ],
            Sorular =
            [
                ("Özel yazılım fiyatı nasıl belirlenir?", "Ekran sayısı, kullanıcı yetkileri, raporlar ve bağlanacak sistemlere göre. İlk görüşmede kapsamı yazar, kalem kalem teklif veririz."),
                ("Program bilgisayara mı kurulur?", "Hayır, tarayıcıdan açılır. İsterseniz telefonun ana ekranına uygulama gibi eklenir."),
                ("Sonradan yeni özellik eklenebilir mi?", "Evet. Program sizin için yazıldığından yeni ekran ve raporlar sonradan eklenebilir."),
            ]
        },
        new("stok-takip-programi", "Stok takip programı",
            "Stok Takip Programı: İşletmenize Özel Depo Takibi | ÇevikPos",
            "İşletmenize özel stok takip programı: ürün giriş çıkışı, kritik stok uyarısı, şube ve depo takibi, barkod ve Excel raporu. Telefon ve bilgisayardan.",
            "İşletmenize özel *stok takip programı*",
            "Rafta ne var, ne bitiyor, hangi şubede kaç adet kaldı? Excel'i güncel tutmaya uğraşmadan telefondan ve bilgisayardan görebileceğiniz bir stok takip programını işletmenize göre kuruyoruz.")
        {
            Urunler = ["iadego", "cevikpos"],
            Kapsam =
            [
                ("Giriş ve çıkış kaydı", "Gelen mal, satış, fire ve sayım farkı kayda geçer. Kimin, ne zaman girdiği görünür."),
                ("Kritik stok uyarısı", "Belirlediğiniz adedin altına inen ürünler listede öne çıkar."),
                ("Şube ve depo", "Her şubenin stoğu ayrı tutulur, şubeler arası aktarım yapılır."),
                ("Barkod", "Barkod okuyucu ya da telefon kamerasıyla ürün bulunur."),
                ("Sayım", "Sayımı telefonla yaparsınız; fark listesi kendiliğinden çıkar."),
                ("Excel ve rapor", "Ürün listenizi Excel'den alır, stok ve hareket raporunu Excel olarak veririz."),
            ],
            UygunBaslik = "Kimler için uygun?",
            Uygun = ["Mağaza, market ve şarküteri", "Depo ve toptancılar", "Yedek parça ve teknik servis", "Küçük üretim ve atölyeler", "Birden fazla şubesi olan işletmeler"],
            Anlatim =
            [
                ("Bu hazır bir paket mi?", "Hayır, işletmenize göre kurulan bir programdır. Yukarıdakilerden hangilerine ihtiyacınız olduğunu birlikte seçeriz; kullanmayacağınız özellik için ücret ödemezsiniz. Yalnızca temel stok ve e-fatura gerekiyorsa hazır bir ön muhasebe programı daha uygun olabilir, bunu da açıkça söyleriz."),
                ("Tedarikçiye dönen ürünler ne olacak?", "Bozuk, hasarlı ve tarihi geçen ürünler çoğu stok programında kaybolur. Bunun için hazır ürünümüz İadeGo var: iadeyi firma firma takip eder, teslim tutanağıyla kapatırsınız."),
            ],
            Sorular =
            [
                ("Stok takip programı telefondan çalışır mı?", "Evet. Tarayıcıdan açılır; telefon, tablet ve bilgisayarda aynı veriyi görürsünüz."),
                ("Excel'deki ürün listem aktarılır mı?", "Evet. Listenizi gönderirsiniz, ilk yüklemeyi biz yaparız."),
                ("Kasa ve satış ekranı da var mı?", "Satış ekranı için ÇevikPOS'u geliştiriyoruz, yakında yayında. O zamana kadar stok çıkışı program içinden kaydedilir."),
            ]
        },
        new("mobil-uygulama", "Mobil ve özel uygulama",
            "Mobil Uygulama: Telefona Kurulan Web Uygulaması | ÇevikPos",
            "İşletmenize özel, telefonun ana ekranına eklenen web uygulaması (PWA). Mağaza onayı beklemeden Android ve iPhone'da çalışır, bildirim gönderebilir.",
            "Mağazaya girmeden *telefona kurulan* uygulama",
            "Müşteriniz ya da ekibiniz için uygulama gibi açılan, ama App Store ve Google Play'den indirme gerektirmeyen web uygulamaları (PWA) geliştiriyoruz.")
        {
            Hizmet = "telefona-kurulan-web-uygulamasi", Proje = "rendy", Urunler = ["qrmenu", "rendy", "davetiye"],
            Kapsam =
            [
                ("Ana ekranda ikon", "Kendi logonuzla ana ekrana eklenir, tam ekran açılır."),
                ("Tek kod, her cihaz", "Android, iPhone, tablet ve bilgisayarda aynı uygulama çalışır."),
                ("Bildirim", "Yeni sipariş, çağrı ya da hatırlatma için telefona bildirim gönderilebilir. iPhone'da uygulamanın ana ekrana eklenmiş olması gerekir."),
                ("Anında güncelleme", "Yeni sürüm mağaza onayı beklemez; kullanıcı açtığında güncel hâlini görür."),
                ("Giriş ve yetki", "Müşteri, personel ve yönetici ayrı ekranlar görür."),
                ("Yönetim paneli", "İçeriği ve kullanıcıları kendiniz yönetirsiniz."),
            ],
            UygunBaslik = "Hangi işler için?",
            Uygun = ["Saha ve servis ekibi uygulaması", "Müşteri sipariş ve randevu ekranı", "Garson ve mutfak ekranı", "Bayi ve şube uygulaması", "Şirket içi talep ve onay"],
            Anlatim =
            [
                ("Mağaza uygulaması mı, web uygulaması mı?", "Bluetooth cihaz bağlantısı, arka planda sürekli konum ya da mağazada görünmek şartsa mağaza uygulaması gerekir. Sipariş, takip, randevu ve form gibi işlerin çoğunda web uygulaması yeterlidir; tek kodla her cihazda çalıştığı için geliştirmesi ve güncellemesi daha kolaydır."),
                ("Kendi ürünlerimiz de böyle çalışıyor", "QR Menü'nün garson ekranı, Rendy ve Online Davetiye tarayıcıdan açılır; panelleri ana ekrana eklenebilir. Nasıl çalıştığını indirmeden deneyebilirsiniz."),
            ],
            Sorular =
            [
                ("App Store ve Google Play'de görünür mü?", "Hayır, link ya da QR kodla açılır ve ana ekrana eklenir. Mağazada olması şartsa bunu ilk görüşmede konuşalım."),
                ("İnternet olmadan çalışır mı?", "Bazı ekranlar çevrimdışı açılacak şekilde hazırlanabilir. Verinin güncel kalması için internet gerekir."),
            ]
        },
    ];
}

/// <summary>Sayfa altındaki anlatım ve sık sorulanlar (Pages/Shared/_Metin.cshtml).</summary>
public sealed record MetinBlogu((string Baslik, string Metin)[] Anlatim, (string Soru, string Cevap)[] Sorular);

/// <summary>Ürün sayfalarının Google başlığı ve ek metinleri. Ürünün kısa kodu (Id) ile eşleşir; yoksa sayfa eskisi gibi görünür.</summary>
public sealed record UrunMetni(string SeoBaslik, string Aciklama, (string Baslik, string Metin)[] Anlatim, (string Soru, string Cevap)[] Sorular)
{
    public static UrunMetni? Bul(string id) => Hepsi.GetValueOrDefault(id);

    private static readonly Dictionary<string, UrunMetni> Hepsi = new()
    {
        ["iadego"] = new("İade Takip Programı: Tedarikçi İadeleri | İadeGo",
            "Market ve mağazalar için iade takip programı. Tedarikçiye dönecek ürünleri saniyeler içinde kaydedin, firma firma takip edin, teslim tutanağıyla kapatın.",
            [
                ("Tedarikçi iadesi neden ayrı takip edilmeli?", "Bozuk, hasarlı ya da tarihi geçen ürün raftan ayrılır, bir köşede bekler ve unutulur. Bedeli alınmadıkça paranız tedarikçide kalır. İadeGo her iadeyi firma, ürün, adet ve tutarla kaydeder; en uzun bekleyenler öne çıkar."),
                ("Nasıl çalışır?", "Ürün ayrıldığında telefondan kayıt açılır. Firma temsilcisi geldiğinde bekleyen liste ekrandadır. Teslim edilenler seçilir, teslim alan kişinin adı yazılır ve tutanak yazdırılır. Ay sonunda firma ve şube bazında rapor Excel olarak alınır."),
            ],
            [
                ("İadeGo müşteri iadesi için mi?", "Hayır. Mağazanın tedarikçiye geri verdiği ürünler için geliştirildi."),
                ("Birden fazla şubede kullanılır mı?", "Evet. Kayıtlar şube şube tutulur, kullanıcılara göre yetki verilir."),
                ("Kurulum gerekir mi?", "Hayır. Telefon, tablet ve bilgisayarda tarayıcıdan açılır; ana ekrana eklenebilir."),
            ]),
        ["qrmenu"] = new("QR Menü Programı: Restoran ve Kafe İçin | ÇevikPos",
            "Restoran ve kafeler için QR menü programı: fotoğraflı dijital menü, anında fiyat güncelleme, masadan garson ve hesap çağırma. Uygulama indirmeden açılır.",
            [
                ("Masada QR kod, telefonda menü", "Misafir masadaki kodu okutur, menünüz tarayıcıda açılır. Kategoriler, fotoğraflar, açıklamalar ve fiyatlar sizin panelden girdiğiniz hâliyle görünür. Fiyat değişince menü bastırmazsınız."),
                ("Garson ve hesap çağırma", "Misafir masadan garson ya da hesap isteyebilir. Çağrı, hangi masadan geldiğiyle birlikte garson ekranına düşer."),
                ("İşletmenize göre görünüm", "Hazır şablonlardan birini seçer, kapak görselinizi ve logonuzu eklersiniz. Menü birden fazla dilde gösterilebilir."),
            ],
            [
                ("QR menü için uygulama indirmek gerekir mi?", "Hayır. Misafir telefon kamerasıyla kodu okutur, menü tarayıcıda açılır."),
                ("Fiyatları kendim değiştirebilir miyim?", "Evet. Panelden değiştirdiğiniz fiyat bütün masalarda hemen güncellenir."),
                ("QR menü fiyatı ne kadar?", "Güncel paket ve deneme bilgisi için QR Menü sitesine bakabilir ya da WhatsApp'tan sorabilirsiniz."),
            ]),
        ["davetiye"] = new("Online Davetiye: Düğün, Nişan ve Kına | ÇevikPos",
            "Düğün, nişan, kına, sünnet ve doğum günü için müzikli, animasyonlu online davetiye. WhatsApp'tan tek linkle paylaşın, katılım yanıtlarını tek ekranda görün.",
            [
                ("WhatsApp'tan gönderilen dijital davetiye", "Davetiyeniz isimlerinizle hazırlanan kısa bir linkte açılır. Açılış animasyonu, müzik, geri sayım, tarih, mekân ve yol tarifi tek sayfadadır. Misafir uygulama indirmez."),
                ("Kim geliyor, tek ekranda", "Misafir gelip gelmeyeceğini ve kaç kişi olacağını davetiyeden bildirir. Siz yanıtları size özel linkten izler, listeyi Excel olarak alırsınız."),
                ("Düğünden sonra da işe yarar", "Misafirler etkinlik günü çektikleri fotoğrafları anı albümüne yükleyebilir. Fotoğrafları siz görür ve topluca indirirsiniz."),
            ],
            [
                ("Hangi davetler için kullanılabilir?", "Düğün, nişan, söz, kına, sünnet ve doğum günü için ayrı tasarımlar var. Örneklerini Online Davetiye sitesinde açıp gezebilirsiniz."),
                ("Tarih ya da mekân değişirse ne olur?", "Bilgi güncellenir, link aynı kalır. Linki yeniden göndermeniz gerekmez."),
                ("Kendi fotoğrafımız ve müziğimiz olur mu?", "Evet, davetiyeye kendi fotoğraflarınız ve seçtiğiniz müzik eklenebilir."),
            ]),
        ["cevikpos"] = new("POS Programı: Hızlı Satış, Stok ve Şube | ÇevikPOS",
            "Mağaza, restoran ve kafeler için POS satış programı. Hızlı satış ekranı, stok ve şube yönetimi, internetsiz çalışma. Yakında yayında, haber listesine yazılın.",
            [
                ("ÇevikPOS şu an geliştiriliyor", "Kasada hızlı satış, stok düşümü ve şube yönetimini tek yazılımda toplayan bir satış programı hazırlıyoruz. Yayına çıktığında ilk haber alanlardan olmak için WhatsApp'tan yazabilirsiniz."),
                ("Banka POS cihazından farkı", "Banka POS'u karttan para çeker. POS programı ise satışın kendisini yönetir: ürünü seçer, fişi oluşturur, stoktan düşer ve gün sonunu verir."),
            ],
            [
                ("İnternet kesilince satış durur mu?", "Hayır, program bunun için tasarlanıyor: satış sürer, bağlantı gelince veriler buluta aktarılır."),
                ("Şimdi stok takibine ihtiyacım var, ne yapabilirim?", "Beklemeden işletmenize özel bir stok takip programı kurabiliriz. Stok takip programı sayfamıza bakın."),
            ]),
        ["rendy"] = new("Online Randevu Programı: Kuaför ve Klinik | Rendy",
            "Kuaför, güzellik merkezi, klinik ve stüdyolar için online randevu programı. 7/24 randevu sayfası, hatırlatma, kasa, müşteri ve personel yönetimi.",
            [
                ("Telefon trafiği azalır", "Müşteri boş saatleri görür, randevusunu gece yarısı bile kendisi alır. Randevu takvime düşer, aynı saate iki kişi yazılmaz."),
                ("Randevudan kasaya tek program", "Randevu, müşteri geçmişi, personel ve kasa aynı paneldedir. Gün sonunda kimin ne iş yaptığı ve ne kadar tahsilat olduğu görünür."),
            ],
            [
                ("Hangi işletmeler kullanabilir?", "Kuaför, berber, güzellik merkezi, klinik ve stüdyo gibi randevuyla çalışan işletmeler."),
                ("Müşterim uygulama indirecek mi?", "Hayır. Size özel randevu linkini açar, saatini seçer."),
            ]),
        ["firmaradar"] = new("Firma Bulma ve Müşteri Takip Programı | FirmaRadar",
            "Satış ekipleri için firma bulma programı: il, ilçe ve sektör seçin, firmaları telefon ve sitesiyle listeleyin, mail ve SMS gönderin, satışı takip edin.",
            [
                ("Yeni müşteri aramak yerine listeden başlayın", "Bölge ve sektörü seçersiniz; firmalar telefonu, sitesi ve bulunabilen e-postasıyla listelenir. Uygun olanları takibe alır, görüşme notunu aynı yerde tutarsınız."),
                ("Mail ve SMS göndermeden önce", "Ticari ileti göndermede yasal kurallar vardır. Alıcının tacir olup olmadığına ve İYS kaydına dikkat edin; ret bildiren firmaya yeniden göndermeyin."),
            ],
            [
                ("Kimler kullanır?", "Satış ekipleri, ajanslar, toptancılar ve bölgesinde yeni müşteri arayan işletmeler."),
                ("Listeyi dışarı alabilir miyim?", "Evet, Excel'e aktarılır."),
            ]),
    };
}
