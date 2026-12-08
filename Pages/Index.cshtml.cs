using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages;

public class IndexModel(AyarDeposu depo) : PageModel
{
    public SiteAyarlari Ayarlar { get; private set; } = default!;
    public IReadOnlyList<Urun> Urunler { get; private set; } = [];
    public string? Whatsapp { get; private set; }
    public IReadOnlyList<Kanal> Kanallar { get; private set; } = [];
    public IReadOnlyList<string> Teknolojiler { get; private set; } = [];
    public IReadOnlyList<SurecAdimi> Adimlar { get; private set; } = [];
    public IReadOnlyList<Hizmet> Hizmetler { get; private set; } = [];
    public string HizmetTeklifAdresi { get; private set; } = "#iletisim";
    public int CanliSayisi => Urunler.Count(u => u.CanliMi);

    /// <summary>Süreç adımlarının yanında görünen, git geçmişini andıran kısa kodlar (süs).</summary>
    public static readonly string[] Ozetler = ["a3f9c1e", "7b2d04f", "e91c5a2", "4f0b8d3", "c6e2a97", "1d8f3b5"];

    public void OnGet()
    {
        Ayarlar = depo.Oku();
        Urunler = Ayarlar.Urunler.Where(u => u.Gorunur).ToList();
        Teknolojiler = Ayarlar.Bolumler.Teknolojiler
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Take(30).ToList();
        Adimlar = Ayarlar.Bolumler.SurecAdimlari.Where(s => !string.IsNullOrWhiteSpace(s.Baslik)).Take(6).ToList();
        var il = Ayarlar.Iletisim;
        Whatsapp = Gorunum.WhatsappAdresi(il, il.WhatsappMesaji);

        var h = Ayarlar.Hizmetler;
        Hizmetler = h.Gorunur ? h.Maddeler.Where(m => !string.IsNullOrWhiteSpace(m.Baslik)).Take(9).ToList() : [];
        HizmetTeklifAdresi = Gorunum.WhatsappAdresi(il, string.IsNullOrWhiteSpace(h.WhatsappMesaji) ? il.WhatsappMesaji : h.WhatsappMesaji) ?? "#iletisim";

        var kanallar = new List<Kanal>();
        if (Whatsapp is not null)
            kanallar.Add(new("whatsapp", "WhatsApp", il.WhatsappAltYazi, "WhatsApp", Whatsapp, Ikonlar.WhatsappYolu));
        if (Gorunum.TelefonAdresi(il.Telefon) is { } tel)
            kanallar.Add(new("telefon", "Telefon", il.Telefon, il.Telefon, tel, Ikonlar.TelefonYolu));
        if (!string.IsNullOrWhiteSpace(il.Eposta))
            kanallar.Add(new("eposta", "E-posta", il.Eposta, il.Eposta, "mailto:" + il.Eposta, Ikonlar.EpostaYolu));
        if (!string.IsNullOrWhiteSpace(il.Adres))
            kanallar.Add(new("adres", "Adres", il.Adres, il.Adres,
                "https://www.google.com/maps/search/?api=1&query=" + Uri.EscapeDataString(il.Adres), Ikonlar.AdresYolu));
        Kanallar = kanallar;
    }

    /// <summary>"{urun_sayisi}" yer tutucusunu görünen ürün sayısıyla değiştirir.</summary>
    public string SayiDegeri(string deger) => deger.Replace("{urun_sayisi}", Urunler.Count.ToString());

    public string MutlakAdres(string yol) => $"{Request.Scheme}://{Request.Host}{yol}";

    public record Kanal(string Tur, string Baslik, string Deger, string KisaYazi, string Adres, string IkonYolu)
    {
        public bool DisLink => Adres.StartsWith("http", StringComparison.Ordinal);
    }
}
