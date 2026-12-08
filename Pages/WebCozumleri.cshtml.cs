using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages;

public class WebCozumleriModel(AyarDeposu depo) : PageModel
{
    public SiteGorunumu Site { get; private set; } = default!;

    public IActionResult OnGet()
    {
        Site = SiteGorunumu.Olustur(depo.Oku());
        return Site.HizmetVar ? Page() : NotFound();
    }
}
