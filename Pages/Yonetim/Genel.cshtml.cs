using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

public class GenelModel(AyarDeposu depo, GorselYukleyici yukleyici) : PageModel
{
    [BindProperty] public GenelAyarlar Form { get; set; } = new();
    [BindProperty] public IFormFile? Logo { get; set; }
    [BindProperty] public bool LogoKaldir { get; set; }
    [TempData] public string? Bilgi { get; set; }

    public string MevcutLogo => depo.Oku().Genel.LogoYolu;

    public void OnGet() => Form = depo.Kopya().Genel;

    public async Task<IActionResult> OnPostAsync()
    {
        string? yeniLogo = null;
        if (Logo is { Length: > 0 })
        {
            var (yol, hata) = await yukleyici.KaydetAsync(Logo);
            if (hata is not null) ModelState.AddModelError(nameof(Logo), hata);
            yeniLogo = yol;
        }
        if (!ModelState.IsValid)
        {
            yukleyici.Sil(yeniLogo);
            return Page();
        }

        // Eski logo dosyası silinmez: Yedekler sayfasından geri dönülürse yine görünsün.
        depo.Guncelle(a =>
        {
            var g = a.Genel;
            g.MarkaAdi = Form.MarkaAdi.Trim();
            g.MarkaAdiGoster = Form.MarkaAdiGoster;
            g.SeoBaslik = Form.SeoBaslik.Trim();
            g.SeoAciklama = Form.SeoAciklama.Trim();
            g.GoogleDogrulama = Form.GoogleDogrulama.Trim();
            g.AltBilgiMetni = Form.AltBilgiMetni.Trim();
            if (yeniLogo is not null || LogoKaldir) g.LogoYolu = yeniLogo ?? "";
        });
        Bilgi = "Marka ve SEO ayarları kaydedildi.";
        return RedirectToPage();
    }
}
