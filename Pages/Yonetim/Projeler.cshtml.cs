using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

/// <summary>"Yapılan projeler" listesi ve bölümün yazıları.</summary>
public class ProjelerModel(AyarDeposu depo) : PageModel
{
    [BindProperty] public ProjeAyarlari Form { get; set; } = new();
    [TempData] public string? Bilgi { get; set; }
    public IReadOnlyList<Proje> Projeler { get; private set; } = [];

    public void OnGet()
    {
        Form = depo.Kopya().Projeler;
        Projeler = Form.Maddeler;
    }

    /// <summary>Bölümün yazıları; proje listesine dokunmaz.</summary>
    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            Projeler = depo.Oku().Projeler.Maddeler;
            return Page();
        }
        depo.Guncelle(a =>
        {
            a.Projeler.Etiket = Form.Etiket.Trim();
            a.Projeler.Baslik = Form.Baslik.Trim();
            a.Projeler.Alt = Form.Alt.Trim();
            a.Projeler.SonBaslik = Form.SonBaslik.Trim();
            a.Projeler.SonMetin = Form.SonMetin.Trim();
        });
        Bilgi = "Bölüm yazıları kaydedildi.";
        return RedirectToPage();
    }

    public IActionResult OnPostTasi(string id, int yon)
    {
        depo.Guncelle(a =>
        {
            var l = a.Projeler.Maddeler;
            var i = l.FindIndex(p => p.Id == id);
            var j = i + Math.Sign(yon);
            if (i < 0 || j < 0 || j >= l.Count) return;
            (l[i], l[j]) = (l[j], l[i]);
        });
        return RedirectToPage(null, null, null, "p-" + id);
    }

    public IActionResult OnPostGorunurluk(string id)
    {
        Proje? p = null;
        depo.Guncelle(a =>
        {
            p = a.Projeler.Maddeler.Find(x => x.Id == id);
            if (p is not null) p.Gorunur = !p.Gorunur;
        });
        if (p is null) return RedirectToPage();
        Bilgi = p.Gorunur ? $"{p.Ad} artık sitede görünüyor." : $"{p.Ad} sitede gizlendi.";
        return RedirectToPage(null, null, null, "p-" + id);
    }

    public IActionResult OnPostSil(string id)
    {
        Proje? p = null;
        depo.Guncelle(a =>
        {
            p = a.Projeler.Maddeler.Find(x => x.Id == id);
            if (p is not null) a.Projeler.Maddeler.Remove(p);
        });
        // Görseller silinmez; yedekten geri alınırsa yine görünsün
        if (p is not null) Bilgi = $"{p.Ad} silindi. Gerekirse Yedekler sayfasından geri alabilirsiniz.";
        return RedirectToPage();
    }
}
