namespace CevikposWeb.Services;

/// <summary>Paneldeki "Nasıl yapılır?" notları. Her sayfanın başında açılır satırlar olarak görünür
/// (Pages/Shared/_PanelNotlari.cshtml). Metinler yalnızca buradadır; kısa HTML (b, code, a) yazılabilir.</summary>
public static class PanelNotlari
{
    public sealed record Not(string Soru, string[] Adimlar, string? Dikkat = null);

    private const string Kaydet = "En alttaki <b>Kaydet</b> düğmesine basın. Değişiklik hemen sitede görünür.";
    private const string Yildiz = "Renkli görünmesini istediğiniz kelimeyi yıldız içine alın: <code>*böyle*</code>";

    public static IReadOnlyList<Not> Bul(string sayfa) => Sayfalar.TryGetValue(sayfa, out var n) ? n : [];

    /// <summary>Genel bakıştaki "Ne yapmak istiyorsunuz?" listesi.</summary>
    public static readonly IReadOnlyList<(string Is, string Yer, string Sayfa)> Isler =
    [
        ("Telefon, WhatsApp veya Instagram'ı değiştirmek", "İletişim", "/Yonetim/Iletisim"),
        ("Yaptığım yeni siteyi göstermek", "Projeler", "/Yonetim/Projeler"),
        ("Yeni ürün eklemek veya “Yakında”yı canlıya almak", "Ürünler", "/Yonetim/Urunler"),
        ("Sayfanın en üstündeki büyük yazıyı değiştirmek", "Giriş bölümü", "/Yonetim/Vitrin"),
        ("Verdiğim hizmetleri ve sık sorulanları yazmak", "Web çözümleri", "/Yonetim/Hizmetler"),
        ("Bir bölümün başlığını değiştirmek", "Bölüm metinleri", "/Yonetim/Bolumler"),
        ("Bölümlerin yerini değiştirmek veya gizlemek", "Bölüm düzeni", "/Yonetim/Duzen"),
        ("Logoyu veya Google'daki yazıyı değiştirmek", "Marka ve SEO", "/Yonetim/Genel"),
        ("Blog yazısı eklemek", "Blog", "/Yonetim/Blog"),
        ("Yanlış bir değişikliği geri almak", "Yedekler", "/Yonetim/Yedekler"),
    ];

    private static readonly Not[] ProjeFormu =
    [
        new("Kutudaki site görüntüsü nasıl kayar?",
        [
            "Siteyi bilgisayarda Chrome ile açın.",
            "<b>F12</b>'ye, sonra <b>Ctrl + Shift + P</b>'ye basın. <code>full size screenshot</code> yazıp Enter'a basın; bütün sayfanın görüntüsü iner.",
            "Bu dosyayı aşağıdaki <b>Bilgisayar görüntüsü</b> alanına yükleyin. Gerisi kendiliğinden olur.",
        ], "Kısa görüntü de olur ama kaymaz. Sitenin tasarımı değişirse yeni görüntüyü sizin yüklemeniz gerekir."),
        new("En az neyi doldurmalıyım?",
        [
            "<b>Proje adı</b>, <b>Site adresi</b> ve <b>Bilgisayar görüntüsü</b> yeterli.",
            "<b>Sitenin ana rengi</b>ni seçin; kutu o renge bürünür.",
            "Hazır değilse <b>Sitede göster</b> işaretini kaldırın, sonra açarsınız.",
        ], "Müşterinin adını ve logosunu koymadan önce iznini alın."),
    ];

    private static readonly Not[] UrunFormu =
    [
        new("“Yakında” ürünü nasıl canlıya alırım?",
        [
            "<b>Durum ve link</b> kutusunda <b>Canlı</b>'yı seçin.",
            "<b>Adres (link)</b> alanına ürünün adresini yazın: <code>https://urun.cevikpos.com</code>",
            Kaydet,
        ]),
        new("Yazdıklarım sitede nerede görünür?",
        [
            "Ana sayfadaki kartta: ad, kısa tanım, logo ya da ikon.",
            "<b>Ürünlerimiz</b> sayfasında: ayrıca açıklama, kimler için ve özellikler.",
        ]),
    ];

    private static readonly Dictionary<string, Not[]> Sayfalar = new()
    {
        ["/Yonetim/Vitrin"] =
        [
            new("En üstteki büyük yazıyı nasıl değiştiririm?",
            [
                "<b>Ana başlık</b> alanına yeni yazıyı yazın.",
                Yildiz,
                Kaydet,
            ], "Kısa tutun: 5–7 kelime telefonda en iyi görünür."),
        ],
        ["/Yonetim/Urunler"] =
        [
            new("Yeni ürün nasıl eklerim?",
            [
                "<b>+ Yeni ürün ekle</b>'ye basın.",
                "Adını ve kısa tanımını yazın, durumunu seçin (Canlı ya da Yakında).",
                "<b>Ürünü ekle</b>'ye basın; ürün listenin sonuna gelir. Oklarla yukarı taşıyın.",
            ]),
            new("Ürünü silmeden siteden nasıl kaldırırım?",
            [
                "Ürünün yanındaki <b>Gizle</b>'ye basın. Bilgileri durur.",
                "Geri getirmek için <b>Göster</b>'e basın.",
            ]),
        ],
        ["/Yonetim/Urun"] = UrunFormu,
        ["/Yonetim/Hizmetler"] =
        [
            new("Hizmet nasıl eklerim, nasıl kaldırırım?",
            [
                "<b>Hizmetler</b> kutusunda “(boş)” yazan bir kutuyu doldurun. Boş kutu kalmadıysa sınıra ulaşmışsınızdır.",
                "Kaldırmak için o kutunun başlığını silin.",
                Kaydet,
            ]),
            new("Teklif düğmesi kime gider?",
            [
                "<b>İletişim</b> sayfasındaki WhatsApp numaranıza gider. Numarayı <a href=\"/yonetim/iletisim\">oradan</a> değiştirirsiniz.",
                "Müşterinin mesaj kutusunda hazır gelen yazıyı bu sayfadaki <b>WhatsApp hazır mesajı</b> belirler.",
            ]),
        ],
        ["/Yonetim/Projeler"] =
        [
            new("Yeni proje nasıl eklerim?",
            [
                "Projenin bilgisayardan tam sayfa ekran görüntüsünü alın (nasıl alınacağı ekleme sayfasında yazıyor).",
                "<b>+ Yeni proje ekle</b>'ye basın; adını, adresini ve görüntüyü girin.",
                "<b>Projeyi ekle</b>'ye basın. Kutu ana sayfada hemen görünür.",
            ]),
            new("Müşteri kutusunun kaldırılmasını isterse?",
            [
                "Projenin yanındaki <b>Gizle</b>'ye basın; siteden hemen kalkar, bilgileri durur.",
            ]),
        ],
        ["/Yonetim/Proje"] = ProjeFormu,
        ["/Yonetim/Bolumler"] =
        [
            new("Hangi kutu sitede nerede?",
            [
                "Kutuların adı, ana sayfadaki bölümlerin adıyla aynıdır.",
                "<b>Menü ve etiket adı</b> üst menüde ve bölümün üstündeki küçük yazıda, <b>Başlık</b> büyük yazıda, <b>Açıklama</b> onun altında görünür.",
                Yildiz,
            ], "Projeler, Web çözümleri ve Blog'un yazıları kendi sayfalarındadır."),
            new("Bir adımı ya da maddeyi nasıl kaldırırım?",
            [
                "Başlığını silin; o kutu sitede görünmez.",
                Kaydet,
            ]),
        ],
        ["/Yonetim/Duzen"] =
        [
            new("Bölümün yerini nasıl değiştiririm?",
            [
                "Bölümün yanındaki <b>↑</b> ya da <b>↓</b>'ye basın. Kaydetmeye gerek yok, hemen uygulanır.",
                "Üst menünün sırası da birlikte değişir.",
            ]),
            new("Yeni bölüm nasıl eklerim?",
            [
                "En alttaki <b>Yeni bölüm ekle</b> kutusunda türü seçip <b>+ Bölümü ekle</b>'ye basın.",
                "Açılan sayfayı doldurup kaydedin.",
                "Bu listeye dönüp <b>Göster</b>'e basın; basmadan sitede görünmez.",
            ], "Ürünler ve İletişim bölümleri gizlenemez."),
        ],
        ["/Yonetim/OzelBolum"] =
        [
            new("Bölüm sitede neden görünmüyor?",
            [
                "Yeni bölüm gizli eklenir. Önce burayı doldurup kaydedin.",
                "<a href=\"/yonetim/duzen\">Bölüm düzeni</a> sayfasında bölümün yanındaki <b>Göster</b>'e basın.",
            ]),
        ],
        ["/Yonetim/Iletisim"] =
        [
            new("Numaram değişti, ne yapmalıyım?",
            [
                "<b>WhatsApp numarası</b> ve <b>Telefon</b> alanlarının ikisini de değiştirin; ayrı ayrı kullanılırlar.",
                Kaydet,
                "Siteyi açıp <b>Proje başlat</b>'a dokunun, yeni numaranın açıldığını görün.",
            ]),
            new("LinkedIn veya başka bir kanalı nasıl açıp kapatırım?",
            [
                "Açmak için alanını doldurun, kapatmak için boş bırakın.",
                Kaydet,
            ]),
        ],
        ["/Yonetim/Genel"] =
        [
            new("Logoyu nasıl değiştiririm?",
            [
                "<b>Yeni logo yükle</b>'den dosyayı seçin; önizlemesi yanında görünür.",
                Kaydet,
            ], "Site koyu renkli: arka planı şeffaf, açık renkli logo seçin."),
            new("Google'da görünen yazıyı nasıl değiştiririm?",
            [
                "<b>Sekme başlığı</b> mavi bağlantıyı, <b>Google açıklaması</b> altındaki yazıyı belirler.",
                Kaydet,
                "Google'ın yenilemesi birkaç gün ile birkaç hafta sürebilir; hemen değişmemesi normaldir.",
            ], "Doğrulama kodunu silmeyin; silinirse Search Console bağlantısı kopabilir."),
        ],
        ["/Yonetim/Blog"] =
        [
            new("Yeni yazıyı nasıl yayınlarım?",
            [
                "<b>+ Yeni yazı</b>'ya basın; başlık, özet ve yazıyı doldurun.",
                "Bitmediyse <b>Sitede göster</b> işaretini kaldırıp kaydedin; taslak olarak durur.",
                "Hazır olunca bu listeden <b>Yayınla</b>'ya basın.",
            ]),
        ],
        ["/Yonetim/BlogYazi"] =
        [
            new("Yazı nasıl biçimlendirilir?",
            [
                "Paragraflar arasında bir satır boş bırakın.",
                "Ara başlık için satıra <code>## Başlık</code>, madde için <code>- madde</code> yazın.",
                "Kalın yazı <code>**kalın**</code>, bağlantı <code>[QR Menü](/urunler/qrmenu)</code>",
            ]),
        ],
        ["/Yonetim/Yedekler"] =
        [
            new("Bir şeyi bozdum, nasıl geri alırım?",
            [
                "Listede değişikliği yaptığınız saati bulun.",
                "Yanındaki <b>Geri yükle</b>'ye basın; site o kayıttan önceki hâline döner.",
                "Yanlış yedeği seçtiyseniz sorun değil: geri yüklemeden önceki hâl de listenin başına eklenir.",
            ], "Yedek bütün ayarları birlikte geri alır; o saatten sonraki diğer değişiklikler de geri gider."),
        ],
        ["/Yonetim/Sifre"] =
        [
            new("Şifremi unutursam ne olur?",
            [
                "Plesk → Dosyalar → <code>App_Data</code> klasöründe <code>yonetici.json</code> dosyasının adını <code>yonetici-eski.json</code> yapın.",
                "Uygulamayı Plesk'ten yeniden başlatın. Aynı klasörde <code>kurulum-kodu.txt</code> oluşur.",
                "O kodla <code>cevikpos.com/yonetim/kurulum</code> adresinden yeni hesap açın. Sitenin içeriği silinmez.",
            ]),
        ],
    };
}
