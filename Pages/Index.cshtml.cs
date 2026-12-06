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

    public void OnGet()
    {
        Ayarlar = depo.Oku();
        Urunler = Ayarlar.Urunler.Where(u => u.Gorunur).ToList();
        var il = Ayarlar.Iletisim;
        Whatsapp = Gorunum.WhatsappAdresi(il, il.WhatsappMesaji);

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
