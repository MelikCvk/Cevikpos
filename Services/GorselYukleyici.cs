using System.Text.RegularExpressions;

namespace CevikposWeb.Services;

/// <summary>
/// Logo/ürün görseli yükleme. Yalnızca PNG, JPEG ve WebP kabul edilir (içerik imzasından kontrol edilir);
/// SVG kabul edilmez çünkü içine betik gömülebilir. Dosyalar App_Data/yuklenen klasörüne rastgele adla yazılır.
/// </summary>
public sealed partial class GorselYukleyici(VeriYollari yollar)
{
    public const long AzamiBoyut = 2 * 1024 * 1024;
    public const string WebYolu = "/yuklenen/";

    public async Task<(string? Yol, string? Hata)> KaydetAsync(IFormFile? dosya)
    {
        if (dosya is null || dosya.Length == 0) return (null, "Dosya seçilmedi.");
        if (dosya.Length > AzamiBoyut) return (null, "Görsel en fazla 2 MB olabilir.");

        var bas = new byte[12];
        await using (var akis = dosya.OpenReadStream())
        {
            var okunan = await akis.ReadAtLeastAsync(bas, bas.Length, throwOnEndOfStream: false);
            if (okunan < bas.Length) return (null, "Dosya okunamadı.");
        }

        var uzanti = Tur(bas);
        if (uzanti is null) return (null, "Yalnızca PNG, JPG veya WebP görsel yükleyebilirsiniz.");

        var ad = Guid.NewGuid().ToString("N") + uzanti;
        var hedef = Path.Combine(yollar.YuklemeKlasoru, ad);
        await using (var cikis = File.Create(hedef))
        {
            await dosya.CopyToAsync(cikis);
        }
        return (WebYolu + ad, null);
    }

    /// <summary>Yalnızca bu sınıfın yüklediği dosyaları siler.</summary>
    public void Sil(string? webYolu)
    {
        if (string.IsNullOrEmpty(webYolu) || !webYolu.StartsWith(WebYolu, StringComparison.Ordinal)) return;
        var ad = webYolu[WebYolu.Length..];
        if (!DosyaAdi().IsMatch(ad)) return;
        var yol = Path.Combine(yollar.YuklemeKlasoru, ad);
        if (File.Exists(yol)) File.Delete(yol);
    }

    private static string? Tur(ReadOnlySpan<byte> b)
    {
        if (b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) return ".png";
        if (b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) return ".jpg";
        if (b[0] == 'R' && b[1] == 'I' && b[2] == 'F' && b[3] == 'F' && b[8] == 'W' && b[9] == 'E' && b[10] == 'B' && b[11] == 'P') return ".webp";
        return null;
    }

    [GeneratedRegex(@"^[0-9a-f]{32}\.(png|jpg|webp)$")]
    private static partial Regex DosyaAdi();
}
