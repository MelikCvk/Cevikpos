using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages;

public class GizlilikModel(AyarDeposu depo) : PageModel
{
    public SiteGorunumu Site { get; private set; } = default!;
    public void OnGet() => Site = SiteGorunumu.Olustur(depo.Oku());
}
