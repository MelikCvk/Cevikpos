using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace CevikposWeb.Models;

/// <summary>Ana sayfadaki bir bölümün yeri ve görünürlüğü. Kod: hazır bölüm ("urunler") ya da özel bölüm kimliği ("o1a2b3c4d").</summary>
public class DuzenSatiri
{
    public string Kod { get; set; } = "";
    public bool Gorunur { get; set; } = true;
}

public class OzelMadde
{
    public string Baslik { get; set; } = "";
    public string Metin { get; set; } = "";
}

/// <summary>Yönetimden eklenen bölüm: düz metin, kartlar, sıkça sorulanlar ya da görsel + metin.</summary>
public class OzelBolum
{
    public string Id { get; set; } = "";
    public string Tur { get; set; } = "metin";
    /// <summary>Üst menüdeki ve bölüm başındaki kısa ad.</summary>
    public string Etiket { get; set; } = "";
    public string Baslik { get; set; } = "";
    public string Alt { get; set; } = "";
    public List<OzelMadde> Maddeler { get; set; } = [];
    public string GorselYolu { get; set; } = "";
    public bool GorselSolda { get; set; }
    public string DugmeMetni { get; set; } = "";
    public string DugmeAdresi { get; set; } = "";
    public bool MenudeGoster { get; set; }
}

public class DuzenAyarlari
{
    public List<DuzenSatiri> Sira { get; set; } = [];
    public List<OzelBolum> Ozel { get; set; } = [];

    public const int AzamiOzel = 10, AzamiMadde = 12;

    /// <summary>Giriş bölümü hep en üsttedir; bunlar onun altında sıralanır.</summary>
    public static readonly IReadOnlyList<(string Kod, string Ad)> Hazirlar =
    [
        ("teknoloji", "Teknoloji şeridi"),
        ("urunler", "Ürünler"),
        ("hizmetler", "Web çözümleri"),
        ("projeler", "Yapılan projeler"),
        ("surec", "Nasıl çalışıyoruz"),
        ("neden", "Neden ÇevikPos"),
        ("iletisim", "İletişim"),
    ];

    public static readonly IReadOnlyList<(string Kod, string Ad, string Aciklama)> OzelTurler =
    [
        ("metin", "Düz metin", "Başlık, paragraflar ve isteğe bağlı bir düğme."),
        ("kartlar", "Kartlar", "Başlık + kısa metinli kart ızgarası."),
        ("sss", "Sıkça sorulanlar", "Açılır kapanır soru-cevap listesi."),
        ("gorsel", "Görsel + metin", "Bir yanda fotoğraf, öbür yanda başlık, metin ve düğme."),
    ];

    public static string TurAdi(string tur) => OzelTurler.FirstOrDefault(t => t.Kod == tur).Ad ?? "Düz metin";

    public static string YeniKimlik() => "o" + Convert.ToHexString(RandomNumberGenerator.GetBytes(4)).ToLowerInvariant();

    /// <summary>
    /// Sırayı onarır: her hazır bölüm ve her özel bölüm tam bir kez bulunur; bilinmeyenler atılır.
    /// Eski ayar dosyalarında (bu alan yokken) varsayılan sıra kurulur.
    /// </summary>
    public void Onar()
    {
        Sira ??= [];
        Ozel ??= [];
        var ozelKimlikler = new HashSet<string>();
        Ozel = Ozel.Where(o => o is not null && Regex.IsMatch(o.Id ?? "", "^o[0-9a-f]{8}$") && ozelKimlikler.Add(o.Id!)).Take(AzamiOzel).ToList();
        foreach (var o in Ozel)
        {
            o.Maddeler = (o.Maddeler ?? []).Take(AzamiMadde).ToList();
            if (OzelTurler.All(t => t.Kod != o.Tur)) o.Tur = "metin";
        }

        var gecerli = Hazirlar.Select(h => h.Kod).Concat(ozelKimlikler).ToHashSet();
        var gorulen = new HashSet<string>();
        Sira = Sira.Where(x => x is not null && gecerli.Contains(x.Kod) && gorulen.Add(x.Kod)).ToList();
        // Eksik hazır bölümleri varsayılan komşusunun ardına koy, eksik özel bölümleri iletişimin önüne
        for (var i = 0; i < Hazirlar.Count; i++)
        {
            var kod = Hazirlar[i].Kod;
            if (gorulen.Contains(kod)) continue;
            var onceki = i == 0 ? -1 : Sira.FindIndex(x => x.Kod == Hazirlar[i - 1].Kod);
            Sira.Insert(onceki + 1, new DuzenSatiri { Kod = kod });
            gorulen.Add(kod);
        }
        foreach (var o in Ozel.Where(o => !gorulen.Contains(o.Id)))
        {
            var iletisim = Sira.FindIndex(x => x.Kod == "iletisim");
            Sira.Insert(iletisim < 0 ? Sira.Count : iletisim, new DuzenSatiri { Kod = o.Id });
        }
    }

    public OzelBolum? OzelBul(string? id) => Ozel.FirstOrDefault(o => o.Id == id);
}

public static class OzelBolumKurallari
{
    /// <summary>Düğme adresi: site içi yol, #bölüm, http(s), mailto:, tel:. javascript: vb. reddedilir.</summary>
    public static bool GuvenliAdres(string? adres) =>
        !string.IsNullOrWhiteSpace(adres) && (
            (adres.StartsWith('/') && !adres.StartsWith("//") && !adres.StartsWith("/\\"))
            || adres.StartsWith('#')
            || Regex.IsMatch(adres, @"^(https?://[^\s/]+|mailto:[^\s]+|tel:\+?[0-9 ()-]+$)", RegexOptions.IgnoreCase));

    /// <summary>Formdan gelen özel bölümü kırpar ve denetler; hata varsa açıklamasını döner.</summary>
    public static string? Temizle(OzelBolum o)
    {
        static string K(string? m, int n) { m = (m ?? "").Replace("\r", "").Trim(); return m.Length > n ? m[..n] : m; }
        o.Etiket = K(o.Etiket, 30);
        o.Baslik = K(o.Baslik, 120);
        o.Alt = K(o.Alt, 1200);
        o.DugmeMetni = K(o.DugmeMetni, 40);
        o.DugmeAdresi = K(o.DugmeAdresi, 300);
        if (DuzenAyarlari.OzelTurler.All(t => t.Kod != o.Tur)) o.Tur = "metin";
        o.Maddeler = (o.Maddeler ?? [])
            .Select(m => new OzelMadde { Baslik = K(m.Baslik, 100), Metin = K(m.Metin, 600) })
            .Where(m => m.Baslik.Length > 0 || m.Metin.Length > 0)
            .Take(DuzenAyarlari.AzamiMadde).ToList();
        if (o.Tur is "metin" or "gorsel") o.Maddeler = [];
        if (o.Tur != "gorsel") o.GorselYolu = "";
        if (o.Baslik.Length == 0 && o.Etiket.Length == 0) return "Bölüme en azından bir başlık ya da kısa ad yazın.";
        if (o.DugmeMetni.Length > 0 && !GuvenliAdres(o.DugmeAdresi))
            return "Düğme adresi geçerli değil. Ör. /web-cozumleri, #iletisim, https://… , mailto:… ya da tel:…";
        if (o.DugmeMetni.Length == 0) o.DugmeAdresi = "";
        return null;
    }
}
