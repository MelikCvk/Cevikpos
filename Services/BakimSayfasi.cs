using System.Net;
using System.Text.RegularExpressions;
using CevikposWeb.Models;

namespace CevikposWeb.Services;

/// <summary>
/// Güncelleme sırasında gösterilen bekleme sayfasını (App_Data/bakim.htm) üretir.
/// Yayın iş akışı bu dosyayı FTP'den indirip app_offline.htm olarak koyar. O sırada uygulama kapalı
/// olduğu için sayfa başka dosya yükleyemez; logo bu yüzden dosyanın içine gömülür.
/// </summary>
public static partial class BakimSayfasi
{
    private const long AzamiLogo = 1024 * 1024;

    public static void Yaz(SiteAyarlari ayarlar, VeriYollari yollar)
    {
        var hedef = Path.Combine(yollar.Kok, "bakim.htm");
        var gecici = hedef + ".tmp";
        File.WriteAllText(gecici, Uret(ayarlar.Genel, LogoVerisi(ayarlar.Genel.LogoYolu, yollar)));
        File.Move(gecici, hedef, overwrite: true);
    }

    /// <summary>Yüklenen logoyu data: adresi olarak verir; yoksa ya da çok büyükse null.</summary>
    private static string? LogoVerisi(string? webYolu, VeriYollari yollar)
    {
        if (string.IsNullOrEmpty(webYolu) || !webYolu.StartsWith(GorselYukleyici.WebYolu, StringComparison.Ordinal))
            return VarsayilanLogo(yollar);
        var ad = Path.GetFileName(webYolu);
        var tur = Path.GetExtension(ad).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".jpg" or ".jpeg" => "image/jpeg",
            ".webp" => "image/webp",
            _ => null
        };
        var yol = Path.Combine(yollar.YuklemeKlasoru, ad);
        if (tur is null || !File.Exists(yol) || new FileInfo(yol).Length > AzamiLogo) return VarsayilanLogo(yollar);
        return $"data:{tur};base64,{Convert.ToBase64String(File.ReadAllBytes(yol))}";
    }

    /// <summary>Panelden logo yüklenmemişse sitedeki marka işareti (wwwroot/img/marka.png).</summary>
    private static string? VarsayilanLogo(VeriYollari yollar)
    {
        var kok = Path.GetDirectoryName(Path.TrimEndingDirectorySeparator(yollar.Kok));
        if (kok is null) return null;
        var yol = Path.Combine(kok, "wwwroot", "img", "marka.png");
        return File.Exists(yol) ? $"data:image/png;base64,{Convert.ToBase64String(File.ReadAllBytes(yol))}" : null;
    }

    public static string Uret(GenelAyarlar g, string? logo)
    {
        var duz = WebUtility.HtmlEncode(Gorunum.Duz(g.MarkaAdi));
        // *Pos* → renkli kısım
        var marka = YildizDeseni().Replace(WebUtility.HtmlEncode(g.MarkaAdi), "<span class=\"r\">$1</span>");
        var isaret = logo is not null
            ? $"<img src=\"{logo}\" alt=\"{duz}\">"
            : "<svg viewBox=\"0 0 48 48\" aria-hidden=\"true\"><defs><linearGradient id=\"g\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c8693a\"/><stop offset=\".55\" stop-color=\"#e08a4f\"/><stop offset=\"1\" stop-color=\"#b5532a\"/></linearGradient></defs><rect width=\"48\" height=\"48\" rx=\"13\" fill=\"url(#g)\"/><path d=\"M15 14.5 24.5 24 15 33.5M25 14.5 34.5 24 25 33.5\" fill=\"none\" stroke=\"#fff\" stroke-width=\"4.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>";
        var adGoster = logo is null || g.MarkaAdiGoster || string.IsNullOrEmpty(g.LogoYolu) ? $"<span class=\"ad\">{marka}</span>" : "";

        return $$$"""
<!DOCTYPE html>
<html lang="tr">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<meta name="robots" content="noindex">
<meta name="theme-color" content="#0c0d10">
<meta http-equiv="refresh" content="10">
<title>Kısa bir güncelleme · {{{duz}}}</title>
<style>
html,body{height:100%;margin:0}
body{display:grid;place-items:center;padding:24px;box-sizing:border-box;text-align:center;color:#f4f1ed;
background:radial-gradient(70% 60% at 10% 0%,rgba(224,138,79,.35),transparent 60%),radial-gradient(60% 50% at 100% 100%,rgba(181,83,42,.25),transparent 60%),#0c0d10;
font-family:"Segoe UI Variable Display",-apple-system,BlinkMacSystemFont,"Segoe UI",Roboto,Arial,sans-serif;-webkit-font-smoothing:antialiased}
main{max-width:32rem}
.marka{display:flex;align-items:center;justify-content:center;gap:12px;margin-bottom:36px}
.marka img{max-height:60px;max-width:240px;width:auto;height:auto;object-fit:contain}
.marka svg{width:52px;height:52px;flex:none}
.ad{font-weight:800;font-size:26px;letter-spacing:-.03em}
.r{background:linear-gradient(100deg,#f0a46c,#e48c50,#fb923c);-webkit-background-clip:text;background-clip:text;color:transparent}
h1{margin:0;font-size:clamp(1.7rem,1.1rem + 2.6vw,2.7rem);line-height:1.15;letter-spacing:-.035em}
p{margin:14px 0 0;color:rgba(236,228,220,.76);font-size:1.06rem;line-height:1.6}
.cubuk{position:relative;width:200px;height:4px;margin:34px auto 0;border-radius:4px;background:rgba(255,255,255,.1);overflow:hidden}
.cubuk i{position:absolute;top:0;bottom:0;left:0;width:40%;border-radius:4px;background:linear-gradient(90deg,#f0a46c,#e48c50,#fb923c);animation:k 1.4s ease-in-out infinite}
@keyframes k{from{transform:translateX(-100%)}to{transform:translateX(260%)}}
@media (prefers-reduced-motion:reduce){.cubuk i{animation:none;width:100%}}
</style>
</head>
<body>
<main>
<div class="marka">{{{isaret}}}{{{adGoster}}}</div>
<h1>Kısa bir güncelleme yapıyoruz</h1>
<p>Site birkaç saniye içinde yeni haliyle geri dönecek. Sayfa kendiliğinden yenilenir.</p>
<div class="cubuk" aria-hidden="true"><i></i></div>
</main>
</body>
</html>
""";
    }

    [GeneratedRegex(@"\*([^*]+)\*")]
    private static partial Regex YildizDeseni();
}
