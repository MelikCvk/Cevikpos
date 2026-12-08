using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Html;

namespace CevikposWeb.Services;

/// <summary>
/// Blog yazısının sade biçimini güvenli HTML'e çevirir. Önce her şey kodlanır, sonra yalnızca
/// şu işaretler etkinleşir: "## " ara başlık, "- " madde, **kalın**, [metin](/adres veya https://...).
/// </summary>
public static partial class BlogMetni
{
    public static IHtmlContent Html(string? metin)
    {
        var sb = new StringBuilder();
        var bloklar = Regex.Split((metin ?? "").Replace("\r\n", "\n").Trim(), @"\n\s*\n");
        foreach (var blok in bloklar)
        {
            var satirlar = blok.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (satirlar.Length == 0) continue;
            if (satirlar.Length == 1 && satirlar[0].StartsWith("## "))
            {
                var baslik = satirlar[0][3..].Trim();
                sb.Append("<h2 id=\"").Append(Gorunum.KisaKod(baslik)).Append("\">").Append(Satir(baslik)).Append("</h2>\n");
            }
            else if (satirlar.All(s => s.StartsWith("- ")))
            {
                sb.Append("<ul>");
                foreach (var s in satirlar) sb.Append("<li>").Append(Satir(s[2..])).Append("</li>");
                sb.Append("</ul>\n");
            }
            else
            {
                sb.Append("<p>").Append(string.Join("<br>", satirlar.Select(Satir))).Append("</p>\n");
            }
        }
        return new HtmlString(sb.ToString());
    }

    /// <summary>Ara başlıklar (içindekiler listesi için).</summary>
    public static IReadOnlyList<(string Kod, string Baslik)> Basliklar(string? metin) =>
        (metin ?? "").Replace("\r\n", "\n").Split('\n')
            .Select(s => s.Trim())
            .Where(s => s.StartsWith("## "))
            .Select(s => s[3..].Trim().Replace("**", ""))
            .Select(b => (Gorunum.KisaKod(b), b))
            .ToList();

    private static string Satir(string ham)
    {
        var s = WebUtility.HtmlEncode(ham);
        s = Kalin().Replace(s, "<strong>$1</strong>");
        return Baglanti().Replace(s, m =>
        {
            var adres = WebUtility.HtmlDecode(m.Groups[2].Value);
            var ic = adres.StartsWith('/') && !adres.StartsWith("//");
            var dis = Uri.TryCreate(adres, UriKind.Absolute, out var u) && u.Scheme is "https" or "http";
            if (!ic && !dis) return m.Groups[1].Value;
            return $"<a href=\"{WebUtility.HtmlEncode(adres)}\"{(dis ? " rel=\"noopener\"" : "")}>{m.Groups[1].Value}</a>";
        });
    }

    [GeneratedRegex(@"\*\*(.+?)\*\*")]
    private static partial Regex Kalin();

    [GeneratedRegex(@"\[([^\]]+)\]\(([^)\s]+)\)")]
    private static partial Regex Baglanti();
}
