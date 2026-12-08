using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages;

/// <summary>Her ürünün kendi tanıtım sayfası: Google'da ürün adıyla ve ürünün işiyle ilgili aramalarda bulunsun.</summary>
public class UrunSayfasiModel(AyarDeposu depo) : PageModel
{
    public SiteGorunumu Site { get; private set; } = default!;
    public Urun Urun { get; private set; } = default!;

    public IActionResult OnGet(string id)
    {
        Site = SiteGorunumu.Olustur(depo.Oku());
        var urun = Site.Urunler.FirstOrDefault(u => u.Id == id);
        if (urun is null) return NotFound();
        Urun = urun;
        return Page();
    }
}
