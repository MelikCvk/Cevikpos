using System.Text.Encodings.Web;
using System.Text.Json;
using CevikposWeb.Models;
using Microsoft.AspNetCore.Html;

namespace CevikposWeb.Services;

/// <summary>Herkese açık sayfaların (ana sayfa, web çözümleri, ürün sayfaları) ortak kullandığı, ayarlardan türetilen bilgiler.</summary>
public sealed class SiteGorunumu
{
    public required SiteAyarlari Ayarlar { get; init; }
    public required IReadOnlyList<Urun> Urunler { get; init; }
    public required IReadOnlyList<Hizmet> Hizmetler { get; init; }
    public required IReadOnlyList<Soru> Sorular { get; init; }
    /// <summary>"Yapılan projeler" bölümünde görünen kutular.</summary>
    public required IReadOnlyList<Proje> Projeler { get; init; }
    public required string? Whatsapp { get; init; }
    public required string HizmetTeklifAdresi { get; init; }
    public required IReadOnlyList<Kanal> Kanallar { get; init; }
    public required IReadOnlyList<string> Teknolojiler { get; init; }
    public required IReadOnlyList<SurecAdimi> Adimlar { get; init; }
    /// <summary>Sitede görünen blog yazıları, yeniden eskiye.</summary>
    public required IReadOnlyList<BlogYazisi> Yazilar { get; init; }

    public int CanliSayisi => Urunler.Count(u => u.CanliMi);
    public string MarkaDuz => Gorunum.Duz(Ayarlar.Genel.MarkaAdi);
    public bool HizmetVar => Hizmetler.Count > 0;
    public bool BlogVar => Yazilar.Count > 0;

    public static SiteGorunumu Olustur(SiteAyarlari a)
    {
        var il = a.Iletisim;
        var h = a.Hizmetler;
        var whatsapp = Gorunum.WhatsappAdresi(il, il.WhatsappMesaji);

        var kanallar = new List<Kanal>();
        if (whatsapp is not null)
            kanallar.Add(new("whatsapp", "WhatsApp", il.WhatsappAltYazi, "WhatsApp", whatsapp, Ikonlar.WhatsappYolu));
        if (Gorunum.TelefonAdresi(il.Telefon) is { } tel)
            kanallar.Add(new("telefon", "Telefon", il.Telefon, il.Telefon, tel, Ikonlar.TelefonYolu));
        if (!string.IsNullOrWhiteSpace(il.Eposta))
            kanallar.Add(new("eposta", "E-posta", il.Eposta, il.Eposta, "mailto:" + il.Eposta, Ikonlar.EpostaYolu));
        if (Gorunum.InstagramAdresi(il.Instagram) is { } ig)
            kanallar.Add(new("instagram", "Instagram", "@" + ig[(ig.LastIndexOf('/') + 1)..], "Instagram", ig, Ikonlar.InstagramYolu));
        if (Gorunum.LinkedinAdresi(il.Linkedin) is { } li)
            kanallar.Add(new("linkedin", "LinkedIn", Uri.UnescapeDataString(li[(li.LastIndexOf('/') + 1)..]), "LinkedIn", li, Ikonlar.LinkedinYolu));
        if (!string.IsNullOrWhiteSpace(il.Adres))
            kanallar.Add(new("adres", "Adres", il.Adres, il.Adres,
                "https://www.google.com/maps/search/?api=1&query=" + Uri.EscapeDataString(il.Adres), Ikonlar.AdresYolu));

        return new SiteGorunumu
        {
            Ayarlar = a,
            Urunler = a.Urunler.Where(u => u.Gorunur).ToList(),
            Hizmetler = h.Gorunur ? h.Maddeler.Where(m => !string.IsNullOrWhiteSpace(m.Baslik)).Take(9).ToList() : [],
            Sorular = h.Gorunur ? h.Sorular.Where(s => !string.IsNullOrWhiteSpace(s.Baslik) && !string.IsNullOrWhiteSpace(s.Cevap)).Take(10).ToList() : [],
            Projeler = a.Projeler.Maddeler.Where(p => p.Gorunur && !string.IsNullOrWhiteSpace(p.Ad)).ToList(),
            Whatsapp = whatsapp,
            HizmetTeklifAdresi = Gorunum.WhatsappAdresi(il, string.IsNullOrWhiteSpace(h.WhatsappMesaji) ? il.WhatsappMesaji : h.WhatsappMesaji) ?? "/#iletisim",
            Kanallar = kanallar,
            Teknolojiler = a.Bolumler.Teknolojiler.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Take(30).ToList(),
            Adimlar = a.Bolumler.SurecAdimlari.Where(s => !string.IsNullOrWhiteSpace(s.Baslik)).Take(6).ToList(),
            Yazilar = a.Blog.Gorunur
                ? a.Blog.Yazilar.Where(y => y.Gorunur && !string.IsNullOrWhiteSpace(y.Kod)).OrderByDescending(y => y.Tarih).ToList()
                : []
        };
    }

    /// <summary>Kanonik site adresi: localhost dışında hep https, "www." olmadan (Google tek adres görsün).</summary>
    public static string KokAdres(HttpRequest r)
    {
        var host = r.Host.Host;
        var yerel = host is "localhost" or "127.0.0.1" or "::1";
        if (host.StartsWith("www.", StringComparison.OrdinalIgnoreCase)) host = host[4..];
        var port = yerel && r.Host.Port is { } p ? ":" + p : "";
        return (yerel ? r.Scheme : "https") + "://" + host + port;
    }

    private static readonly JsonSerializerOptions SemaSecenekleri = new()
    {
        // Varsayılan kodlayıcı < > & ' karakterlerini kaçışlar: script etiketinin içinden çıkılamaz.
        Encoder = JavaScriptEncoder.Default,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    };

    /// <summary>schema.org yapısal verisini (JSON-LD) güvenli biçimde script etiketi olarak yazar.</summary>
    public static IHtmlContent Sema(object veri) =>
        new HtmlString("<script type=\"application/ld+json\">" + JsonSerializer.Serialize(veri, SemaSecenekleri) + "</script>");

    /// <summary>Sık sorulanların yapısal verisi; soru yoksa boş.</summary>
    public static IHtmlContent SoruSemasi(IEnumerable<(string Soru, string Cevap)> sorular)
    {
        var l = sorular.Select(q => new Dictionary<string, object>
        {
            ["@type"] = "Question",
            ["name"] = q.Soru,
            ["acceptedAnswer"] = new Dictionary<string, string> { ["@type"] = "Answer", ["text"] = q.Cevap }
        }).ToList();
        return l.Count == 0 ? HtmlString.Empty : Sema(new Dictionary<string, object>
        {
            ["@context"] = "https://schema.org", ["@type"] = "FAQPage", ["mainEntity"] = l
        });
    }

    public record Kanal(string Tur, string Baslik, string Deger, string KisaYazi, string Adres, string IkonYolu)
    {
        public bool DisLink => Adres.StartsWith("http", StringComparison.Ordinal);
    }
}
