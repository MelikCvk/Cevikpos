using System.ComponentModel.DataAnnotations;

namespace CevikposWeb.Models;

/// <summary>"Yapılan projeler" bölümü. Eski ayar dosyalarında bu alan yoktur; ilk açılışta buradaki değerler kullanılır.</summary>
public class ProjeAyarlari
{
    [Display(Name = "Menü ve etiket adı"), Required(ErrorMessage = "Boş olamaz."), StringLength(30)]
    public string Etiket { get; set; } = "Projeler";

    [Display(Name = "Başlık"), StringLength(120)]
    public string Baslik { get; set; } = "Yaptığımız işler, *canlı yayında*";

    [Display(Name = "Açıklama"), StringLength(300)]
    public string Alt { get; set; } = "Her işletmeye kendi kimliğiyle site kuruyoruz. Bir kutuya dokunun, siteyi canlı gezin.";

    [Display(Name = "Son kutunun başlığı"), StringLength(80)]
    public string SonBaslik { get; set; } = "Sıradaki kutu sizin işletmeniz olsun";

    [Display(Name = "Son kutunun yazısı"), StringLength(160)]
    public string SonMetin { get; set; } = "İhtiyacınızı yazın, size özel tasarımı birlikte planlayalım.";

    public List<Proje> Maddeler { get; set; } = Proje.Varsayilanlar();
}

public class Proje
{
    public string Id { get; set; } = "";

    [Display(Name = "Proje adı"), Required(ErrorMessage = "Proje adı boş olamaz."), StringLength(50)]
    public string Ad { get; set; } = "";

    /// <summary>Başlığın üstündeki küçük yazı: "E-ticaret sitesi", "Kendi ürünümüz"…</summary>
    [Display(Name = "Türü"), StringLength(40)]
    public string Tur { get; set; } = "";

    [Display(Name = "Kutu başlığı"), StringLength(80)]
    public string Baslik { get; set; } = "";

    [Display(Name = "Kısa açıklama"), StringLength(200)]
    public string Metin { get; set; } = "";

    [Display(Name = "Site adresi"), StringLength(200)]
    public string Adres { get; set; } = "";

    [Display(Name = "Düğme yazısı"), StringLength(30)]
    public string Dugme { get; set; } = "Siteyi gezin";

    /// <summary>Kutunun görünüşü: <see cref="Temalar"/>.</summary>
    public string Tema { get; set; } = "sade";

    [Display(Name = "Sitenin ana rengi")] public string Renk1 { get; set; } = "#f0a46c";
    [Display(Name = "İkinci renk")] public string Renk2 { get; set; } = "#d2723c";

    [Display(Name = "Büyük kutu (tam genişlik)")]
    public bool Genis { get; set; }

    [Display(Name = "Sitede göster")]
    public bool Gorunur { get; set; } = true;

    public string LogoYolu { get; set; } = "";
    /// <summary>Bilgisayar ekran görüntüsü; uzunsa kutunun içinde kayar.</summary>
    public string PcGorseli { get; set; } = "";
    public string TelGorseli { get; set; } = "";

    public static readonly IReadOnlyList<(string Kod, string Ad, string Aciklama)> Temalar =
    [
        ("isik", "Işıklı koyu", "Siyah zemin, arkadan renkli ışık, eğik kalın başlık."),
        ("aydinlik", "Aydınlık", "Açık zemin, yumuşak köşeler, koyu yazı."),
        ("radar", "Halkalı koyu", "Koyu zemin, köşeden yayılan renkli halkalar."),
        ("sade", "Sade koyu", "Sitenin kendi koyu zemini, renkli küçük ayrıntılar."),
    ];

    public static List<Proje> Varsayilanlar() =>
    [
        new()
        {
            // Müşteri onayı gelene kadar gizli; panelden "Göster" ile açılır
            Id = "kuantum-guvenlik", Ad = "Kuantum Güvenlik", Tur = "E-ticaret sitesi", Gorunur = false,
            Baslik = "Kamera mağazası *ve keşif* tek sitede",
            Metin = "Kamera ve alarm satışı, sepet, sipariş takibi ve ücretsiz keşif talebi.",
            Adres = "https://kuantumguvenlik.cevikpos.com", Tema = "isik", Genis = true,
            Renk1 = "#e3140d", Renk2 = "#7a0f0c",
            LogoYolu = "/img/proje/kuantum-logo.webp", PcGorseli = "/img/proje/kuantum-pc.webp", TelGorseli = "/img/proje/kuantum-tel.webp"
        },
        new()
        {
            Id = "rendy", Ad = "Rendy", Tur = "Kendi ürünümüz",
            Baslik = "Rendy ile randevular *dakik*",
            Metin = "Kuaför, klinik ve stüdyolar için online randevu ve kasa.",
            Adres = "https://rendy.com.tr", Tema = "aydinlik",
            Renk1 = "#0b7f75", Renk2 = "#ffb020",
            PcGorseli = "/img/proje/rendy-pc.webp", TelGorseli = "/img/proje/rendy-tel.webp"
        },
        new()
        {
            Id = "firmaradar", Ad = "FirmaRadar", Tur = "Kendi ürünümüz",
            Baslik = "FirmaRadar ile yeni müşteri *haritada*",
            Metin = "Satış ekipleri için firma arama, mail ve SMS paneli.",
            Adres = "https://firmaradar.cevikpos.com", Tema = "radar",
            Renk1 = "#34d399", Renk2 = "#1d9e75",
            PcGorseli = "/img/proje/firmaradar-pc.webp", TelGorseli = "/img/proje/firmaradar-tel.webp"
        },
        new()
        {
            Id = "melik-cevik", Ad = "Melik Çevik", Tur = "Kurucumuz",
            Baslik = "Melik Çevik",
            Metin = "Bu projeleri tasarlayan ve kodlayan kişiyle doğrudan çalışırsınız.",
            Adres = "https://melikcvk.com", Dugme = "CV'sini inceleyin", Tema = "sade", Genis = true,
            Renk1 = "#f0a46c", Renk2 = "#d2723c",
            LogoYolu = "/img/proje/melik-cevik.webp"
        }
    ];
}
