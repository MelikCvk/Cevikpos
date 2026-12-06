using System.Globalization;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

public class YedeklerModel(AyarDeposu depo) : PageModel
{
    public IReadOnlyList<(string Ad, DateTime? Tarih)> Liste { get; private set; } = [];
    [TempData] public string? Bilgi { get; set; }

    public void OnGet() =>
        Liste = depo.Yedekler().Select(f => (f.Name, Tarih(f.Name))).ToList();

    public IActionResult OnPostGeriYukle(string ad)
    {
        Bilgi = depo.YedektenDon(ad)
            ? "Seçilen yedek geri yüklendi. Geri yüklemeden önceki hâl de yedeklendi."
            : "Yedek bulunamadı.";
        return RedirectToPage();
    }

    private static DateTime? Tarih(string ad) =>
        DateTime.TryParseExact(ad.Replace("ayarlar-", "").Replace(".json", ""), "yyyyMMdd-HHmmss-fff",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out var t) ? t : null;
}
