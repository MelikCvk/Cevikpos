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
        var kod = WebUtility.HtmlEncode(Gorunum.KisaKod(Gorunum.Duz(g.MarkaAdi)));
        // *Pos* → sitedeki gibi turuncu degrade
        var marka = YildizDeseni().Replace(WebUtility.HtmlEncode(g.MarkaAdi), "<span class=\"r\">$1</span>");
        var isaret = logo is not null
            ? $"<img src=\"{logo}\" alt=\"{(g.MarkaAdiGoster || string.IsNullOrEmpty(g.LogoYolu) ? "" : duz)}\">"
            : "<svg viewBox=\"0 0 48 48\" aria-hidden=\"true\"><defs><linearGradient id=\"g\" x1=\"0\" y1=\"0\" x2=\"1\" y2=\"1\"><stop offset=\"0\" stop-color=\"#c8693a\"/><stop offset=\".55\" stop-color=\"#e08a4f\"/><stop offset=\"1\" stop-color=\"#b5532a\"/></linearGradient></defs><rect width=\"48\" height=\"48\" rx=\"13\" fill=\"url(#g)\"/><path d=\"M15 14.5 24.5 24 15 33.5M25 14.5 34.5 24 25 33.5\" fill=\"none\" stroke=\"#fff\" stroke-width=\"4.6\" stroke-linecap=\"round\" stroke-linejoin=\"round\"/></svg>";
        var adGoster = logo is null || g.MarkaAdiGoster || string.IsNullOrEmpty(g.LogoYolu) ? $"<span class=\"ad\">{marka}</span>" : "";

        return $$$"""
<!DOCTYPE html>
<html lang="tr">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1, viewport-fit=cover">
<meta name="robots" content="noindex">
<meta name="theme-color" content="#0c0d10">
<meta name="color-scheme" content="dark">
<meta http-equiv="refresh" content="30">
<title>Kısa bir güncelleme · {{{duz}}}</title>
<style>
*,*::before,*::after{box-sizing:border-box}
:root{--zemin:#0c0d10;--cizgi:rgba(255,214,186,.12);--cizgi-2:rgba(255,214,186,.22);--metin:#f4f1ed;--soluk:rgba(236,228,220,.74);--cok-soluk:rgba(236,228,220,.52);
--pembe:#d2723c;--yesil:#34d399;--camgobegi:#22d3ee;--gradyan:linear-gradient(100deg,#f6c49a 0%,#eda06a 35%,#d97a42 70%,#c0602f 100%);
--dongu:linear-gradient(90deg,#f0a46c,#e48c50,#fb923c,#e48c50,#f0a46c);
--yazi:"Segoe UI Variable Display","Segoe UI Variable Text",-apple-system,BlinkMacSystemFont,Inter,"Segoe UI",Roboto,"Helvetica Neue",Arial,sans-serif;
--mono:ui-monospace,"Cascadia Code","JetBrains Mono","SF Mono",Menlo,Consolas,"Liberation Mono",monospace}
html,body{min-height:100%;margin:0;background:var(--zemin)}
body{position:relative;display:flex;flex-direction:column;align-items:center;justify-content:center;min-height:100vh;min-height:100dvh;
padding:max(28px,env(safe-area-inset-top)) 20px max(24px,env(safe-area-inset-bottom));overflow-x:hidden;text-align:center;
color:var(--metin);font-family:var(--yazi);line-height:1.6;-webkit-font-smoothing:antialiased}
.arka{position:fixed;inset:0;z-index:-1;pointer-events:none;
background:radial-gradient(60% 45% at 15% -5%,rgba(224,138,79,.30),transparent 65%),radial-gradient(55% 45% at 100% 105%,rgba(181,83,42,.24),transparent 65%),var(--zemin)}
.arka::before{content:"";position:absolute;inset:0;
background-image:linear-gradient(var(--cizgi) 1px,transparent 1px),linear-gradient(90deg,var(--cizgi) 1px,transparent 1px);background-size:56px 56px;background-position:center top;
-webkit-mask-image:radial-gradient(ellipse 80% 65% at 50% 30%,#000 20%,transparent 75%);mask-image:radial-gradient(ellipse 80% 65% at 50% 30%,#000 20%,transparent 75%)}
main{width:100%;max-width:36rem}
.marka{display:inline-flex;align-items:center;justify-content:center;gap:12px;font-weight:800;font-size:24px;letter-spacing:-.03em;color:#fff}
.marka img{display:block;max-height:52px;max-width:220px;width:auto;height:auto;object-fit:contain}
.marka svg{width:44px;height:44px;flex:none}
.r{background:var(--dongu);background-size:200% auto;-webkit-background-clip:text;background-clip:text;color:transparent;animation:parilti 9s linear infinite}
@keyframes parilti{to{background-position:200% center}}
.rozet{display:inline-flex;align-items:center;gap:10px;margin-top:28px;padding:7px 14px 7px 11px;border-radius:999px;border:1px solid var(--cizgi-2);background:rgba(255,255,255,.04);font:500 12.5px/1.3 var(--mono);color:var(--soluk)}
.rozet i{width:8px;height:8px;flex:none;border-radius:50%;background:#fb923c;animation:nabiz 2s infinite}
@keyframes nabiz{0%{box-shadow:0 0 0 0 rgba(251,146,60,.55)}70%,100%{box-shadow:0 0 0 9px rgba(251,146,60,0)}}
h1{margin:18px 0 0;font-size:clamp(2rem,1.2rem + 3.6vw,3.4rem);line-height:1.06;letter-spacing:-.045em;font-weight:800;text-wrap:balance}
.alt{margin:16px auto 0;max-width:28rem;font-size:clamp(1rem,.95rem + .3vw,1.12rem);color:var(--soluk)}
.sahne{position:relative;margin:34px auto 0;max-width:30rem;text-align:left}
.sahne::before{content:"";position:absolute;inset:10% -6% -6%;z-index:-1;border-radius:40px;background:radial-gradient(closest-side,rgba(200,105,58,.35),transparent);filter:blur(30px)}
.pencere{border-radius:16px;overflow:hidden;background:rgba(16,17,20,.88);border:1px solid var(--cizgi-2);box-shadow:0 40px 90px -30px rgba(0,0,0,.75)}
.cubuk{display:flex;align-items:center;gap:12px;height:38px;padding:0 14px;border-bottom:1px solid var(--cizgi);background:rgba(255,255,255,.025)}
.noktalar{display:flex;gap:7px;flex:none}.noktalar i{width:11px;height:11px;border-radius:50%;background:#ff5f57}.noktalar i:nth-child(2){background:#febc2e}.noktalar i:nth-child(3){background:#28c840}
.pad{flex:1;text-align:center;margin-right:47px;font:12.5px var(--mono);color:var(--cok-soluk);white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
.govde{padding:18px 18px 20px;font:12.5px/1.85 var(--mono);color:var(--soluk)}
@media (min-width:400px){.govde{font-size:13px;padding:20px 22px 22px}}
.s{margin:0;display:flex;gap:1ch;opacity:0;animation:belir .35s ease forwards;overflow-wrap:anywhere}
.s:nth-child(1){animation-delay:.1s}.s:nth-child(2){animation-delay:.7s}.s:nth-child(3){animation-delay:1.3s}.s:nth-child(4){animation-delay:1.9s}.s:nth-child(5){animation-delay:2.5s}
@keyframes belir{from{opacity:0;transform:translateY(4px)}to{opacity:1;transform:none}}
.yol{color:var(--camgobegi)}.ok{color:var(--pembe)}.yazi{color:#fff}
.tamam{color:var(--yesil)}.bekle{color:#fb923c;display:inline-block;animation:don 1s steps(8) infinite}
@keyframes don{to{transform:rotate(360deg)}}
.imlec{display:inline-block;width:.6em;height:1.1em;vertical-align:-.2em;background:#fb923c;animation:yanson 1s steps(1) infinite}
@keyframes yanson{50%{opacity:0}}
.ilerle{position:relative;height:3px;margin:16px 0 0;border-radius:3px;background:rgba(255,255,255,.08);overflow:hidden}
.ilerle i{position:absolute;inset:0 auto 0 0;width:40%;border-radius:3px;background:var(--gradyan);animation:kay 1.6s ease-in-out infinite}
@keyframes kay{from{transform:translateX(-100%)}to{transform:translateX(260%)}}
footer{margin-top:34px;font:12px var(--mono);color:var(--cok-soluk)}
footer b{font-weight:600;color:var(--soluk)}
@media (prefers-reduced-motion:reduce){.s{animation:none;opacity:1}.r,.rozet i,.bekle,.imlec{animation:none}.ilerle i{animation:none;width:100%}}
</style>
</head>
<body>
<div class="arka" aria-hidden="true"></div>
<main>
<div class="marka">{{{isaret}}}{{{adGoster}}}</div>
<div><span class="rozet"><i></i>Güncelleniyor · birkaç saniye</span></div>
<h1>Kısa bir güncelleme <span class="r">yapıyoruz</span></h1>
<p class="alt">Site birkaç saniye içinde yeni haliyle geri dönecek. Sayfa kendiliğinden yenilenir.</p>
<div class="sahne" aria-hidden="true">
<div class="pencere">
<div class="cubuk"><span class="noktalar"><i></i><i></i><i></i></span><span class="pad">{{{kod}}} — yayın</span></div>
<div class="govde">
<p class="s"><span class="yol">~/{{{kod}}}</span><span class="ok">❯</span><span class="yazi">{{{kod}}} yayinla</span></p>
<p class="s"><span class="tamam">✓</span><span>derlendi</span></p>
<p class="s"><span class="tamam">✓</span><span>dosyalar yüklendi</span></p>
<p class="s"><span class="bekle">◌</span><span>site yeniden başlatılıyor</span></p>
<p class="s"><span class="yol">~/{{{kod}}}</span><span class="ok">❯</span><span class="imlec"></span></p>
<div class="ilerle"><i></i></div>
</div>
</div>
</div>
</main>
<footer>Geliştiren <b>ÇevikPos</b></footer>
<script>
(function(){var n=0;function d(){fetch(location.pathname+(location.search?location.search+"&":"?")+"_b="+Date.now(),{method:"HEAD",cache:"no-store"}).then(function(r){if(r.status!==503){location.reload()}else{t()}}).catch(t)}function t(){n++;setTimeout(d,n<10?3000:6000)}t()})();
</script>
</body>
</html>
""";
    }

    [GeneratedRegex(@"\*([^*]+)\*")]
    private static partial Regex YildizDeseni();
}
