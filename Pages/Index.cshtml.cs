using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages;

public class IndexModel(AyarDeposu depo) : PageModel
{
    public SiteGorunumu Site { get; private set; } = default!;

    /// <summary>Süreç adımlarının yanında görünen, git geçmişini andıran kısa kodlar (süs).</summary>
    public static readonly string[] Ozetler = ["a3f9c1e", "7b2d04f", "e91c5a2", "4f0b8d3", "c6e2a97", "1d8f3b5"];

    public void OnGet() => Site = SiteGorunumu.Olustur(depo.Oku());

    /// <summary>"{urun_sayisi}" yer tutucusunu görünen ürün sayısıyla değiştirir.</summary>
    public string SayiDegeri(string deger) => deger.Replace("{urun_sayisi}", Site.Urunler.Count.ToString());
}
