using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using CevikposWeb.Models;
using Microsoft.AspNetCore.Html;

namespace CevikposWeb.Services;

/// <summary>Sayfa şablonlarında kullanılan küçük yardımcılar.</summary>
public static partial class Gorunum
{
    /// <summary>*yıldız* içindeki kısmı renkli geçişle yazar, geri kalanı HTML olarak kodlar.</summary>
    public static IHtmlContent Vurgula(string? metin, string sinif = "renkli")
    {
        if (string.IsNullOrEmpty(metin)) return HtmlString.Empty;
        var parcalar = metin.Split('*');
        var sb = new StringBuilder();
        for (var i = 0; i < parcalar.Length; i++)
        {
            var kod = WebUtility.HtmlEncode(parcalar[i]);
            // Tek kalan yıldız (kapanmamış) düz metin sayılır
            var vurgulu = i % 2 == 1 && i < parcalar.Length - 1;
            sb.Append(vurgulu ? $"<span class=\"{sinif}\">{kod}</span>" : (i % 2 == 1 ? "*" + kod : kod));
        }
        return new HtmlString(sb.ToString());
    }

    /// <summary>Yıldız işaretlerini atar (sekme başlığı, alt metin vb. için).</summary>
    public static string Duz(string? metin) => (metin ?? "").Replace("*", "");

    /// <summary>Türkiye saati (UTC+3, yaz saati uygulaması yok). Sunucu UTC'de çalışsa da doğru saat.</summary>
    public static DateTime TurkiyeSaati() => DateTime.UtcNow.AddHours(3);

    /// <summary>"0532 123 45 67" → "905321234567". Geçersizse null.</summary>
    public static string? UluslararasiNumara(string? numara)
    {
        var rakam = Regex.Replace(numara ?? "", @"\D", "");
        if (rakam.StartsWith("00")) rakam = rakam[2..];
        if (rakam.Length == 11 && rakam.StartsWith('0')) rakam = "90" + rakam[1..];
        else if (rakam.Length == 10 && rakam.StartsWith('5')) rakam = "90" + rakam;
        return rakam.Length is >= 10 and <= 15 ? rakam : null;
    }

    public static string? WhatsappAdresi(IletisimAyarlari il, string? mesaj = null)
    {
        var no = UluslararasiNumara(il.Whatsapp);
        if (no is null) return null;
        return "https://wa.me/" + no + (string.IsNullOrWhiteSpace(mesaj) ? "" : "?text=" + Uri.EscapeDataString(mesaj));
    }

    public static string? TelefonAdresi(string? telefon)
    {
        var no = UluslararasiNumara(telefon);
        return no is null ? null : "tel:+" + no;
    }

    /// <summary>"Bilgi al" düğmesi: önce WhatsApp, yoksa e-posta.</summary>
    public static string? BilgiAdresi(IletisimAyarlari il, Urun u)
    {
        var mesaj = u.Ad + " hakkında bilgi almak istiyorum.";
        return WhatsappAdresi(il, mesaj)
               ?? (string.IsNullOrWhiteSpace(il.Eposta) ? null : "mailto:" + il.Eposta + "?subject=" + Uri.EscapeDataString(u.Ad));
    }

    /// <summary>"@cevikpos" ya da "instagram.com/cevikpos?igsh=…" → "https://www.instagram.com/cevikpos". Başka siteye giden adres null döner.</summary>
    public static string? InstagramAdresi(string? deger)
    {
        var m = InstagramDeseni().Match((deger ?? "").Trim());
        return m.Success ? "https://www.instagram.com/" + m.Groups[1].Value : null;
    }

    /// <summary>"melikcvk" ya da linkedin.com/in/… , /company/… adresi → tam adres. Başka siteye giden adres null döner.</summary>
    public static string? LinkedinAdresi(string? deger)
    {
        var m = LinkedinDeseni().Match((deger ?? "").Trim());
        if (!m.Success) return null;
        return "https://www.linkedin.com/" + (m.Groups[1].Success ? m.Groups[1].Value.ToLowerInvariant() : "in") + "/" + m.Groups[2].Value;
    }

    public static string AlanAdi(string? adres) =>
        Uri.TryCreate(adres, UriKind.Absolute, out var u) ? u.Host : adres ?? "";

    public static bool GecerliAdres(string? adres) =>
        Uri.TryCreate(adres, UriKind.Absolute, out var u) && (u.Scheme == Uri.UriSchemeHttps || u.Scheme == Uri.UriSchemeHttp);

    public static bool GecerliRenk(string? renk) => renk is not null && RenkDeseni().IsMatch(renk);

    public static string Renk(string? renk, string yedek) => GecerliRenk(renk) ? renk! : yedek;

    public static string RenkStili(string? r1, string? r2) => $"--c1:{Renk(r1, "#818cf8")};--c2:{Renk(r2, "#4f46e5")}";

    /// <summary>Bu renkte bir düğmenin üstünde okunan yazı rengi (WCAG parlaklığına göre beyaz ya da koyu).</summary>
    public static string UstuneYazi(string? renk)
    {
        var r = Renk(renk, "#818cf8");
        double K(int i) { var v = Convert.ToInt32(r.Substring(i, 2), 16) / 255.0; return v <= .04045 ? v / 12.92 : Math.Pow((v + .055) / 1.055, 2.4); }
        return .2126 * K(1) + .7152 * K(3) + .0722 * K(5) > .3 ? "#14110e" : "#ffffff";
    }

    /// <summary>Yalnızca sitenin kendi yollarındaki görsellere izin verir.</summary>
    public static bool GuvenliGorsel(string? yol) =>
        !string.IsNullOrEmpty(yol) && yol.StartsWith('/') && !yol.StartsWith("//") && !yol.Contains("..");

    /// <summary>Türkçe karakterleri dönüştürüp kısa kod üretir: "QR Menü" → "qr-menu".</summary>
    public static string KisaKod(string? metin)
    {
        var s = (metin ?? "").Trim()
            .Replace('İ', 'i').Replace('I', 'i').Replace('ı', 'i')
            .Replace('Ş', 's').Replace('ş', 's').Replace('Ğ', 'g').Replace('ğ', 'g')
            .Replace('Ü', 'u').Replace('ü', 'u').Replace('Ö', 'o').Replace('ö', 'o')
            .Replace('Ç', 'c').Replace('ç', 'c')
            .ToLowerInvariant();
        s = Regex.Replace(s, "[^a-z0-9]+", "-").Trim('-');
        return s.Length > 40 ? s[..40].Trim('-') : s;
    }

    [GeneratedRegex(@"^(?:@|(?:https?://)?(?:www\.|m\.)?instagram\.com/)?([A-Za-z0-9._]{1,30})/?(?:[?#]\S*)?$", RegexOptions.IgnoreCase)]
    private static partial Regex InstagramDeseni();

    [GeneratedRegex(@"^(?:@|(?:https?://)?(?:[a-z]{2,3}\.)?linkedin\.com/(in|company)/)?([\p{L}0-9%_-]{2,100})/?(?:[?#]\S*)?$", RegexOptions.IgnoreCase)]
    private static partial Regex LinkedinDeseni();

    [GeneratedRegex("^#[0-9a-fA-F]{6}$")]
    private static partial Regex RenkDeseni();
}
