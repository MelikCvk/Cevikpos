using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages;

/// <summary>Aranan hizmetlerin sayfaları: /cozumler/{kod}. İçerik: Models/Cozum.cs</summary>
public class CozumModel(AyarDeposu depo) : PageModel
{
    public SiteGorunumu Site { get; private set; } = default!;
    public Cozum Cozum { get; private set; } = default!;

    public IActionResult OnGet(string kod)
    {
        Site = SiteGorunumu.Olustur(depo.Oku());
        if (!Site.HizmetVar || Models.Cozum.Bul(kod) is not { } c) return NotFound();
        Cozum = c;
        return Page();
    }
}
