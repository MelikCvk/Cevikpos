using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages;

/// <summary>Ürünlerimiz: ana sayfadaki sade kartların detayları (açıklama, kimler için, özellikler) tek sayfada.</summary>
public class UrunlerModel(AyarDeposu depo) : PageModel
{
    public SiteGorunumu Site { get; private set; } = default!;

    public IActionResult OnGet()
    {
        Site = SiteGorunumu.Olustur(depo.Oku());
        return Site.Urunler.Count == 0 ? NotFound() : Page();
    }
}
