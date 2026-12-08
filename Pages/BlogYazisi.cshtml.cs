using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages;

public class BlogYazisiModel(AyarDeposu depo) : PageModel
{
    public SiteGorunumu Site { get; private set; } = default!;
    public BlogYazisi Yazi { get; private set; } = default!;

    public IActionResult OnGet(string kod)
    {
        Site = SiteGorunumu.Olustur(depo.Oku());
        var yazi = Site.Yazilar.FirstOrDefault(y => y.Kod == kod);
        if (yazi is null) return NotFound();
        Yazi = yazi;
        return Page();
    }
}
