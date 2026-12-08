using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

/// <summary>Blog bölümü ayarları ve yazı listesi.</summary>
public class BlogModel(AyarDeposu depo) : PageModel
{
    [BindProperty] public string Etiket { get; set; } = "";
    [BindProperty] public string Baslik { get; set; } = "";
    [BindProperty] public string Alt { get; set; } = "";
    [BindProperty] public bool Gorunur { get; set; }
    [TempData] public string? Bilgi { get; set; }

    public IReadOnlyList<BlogYazisi> Yazilar { get; private set; } = [];
    public string? Hata { get; private set; }

    public void OnGet() => Doldur(true);

    public IActionResult OnPost()
    {
        Etiket = Etiket.Trim(); Baslik = Baslik.Trim(); Alt = Alt.Trim();
        if (Etiket.Length is 0 or > 30) Hata = "Menü adı 1–30 karakter olmalı.";
        else if (Baslik.Length is 0 or > 120) Hata = "Sayfa başlığı 1–120 karakter olmalı.";
        else if (Alt.Length > 300) Hata = "Açıklama en fazla 300 karakter olabilir.";
        if (Hata is not null) { Doldur(false); return Page(); }

        depo.Guncelle(a => { a.Blog.Etiket = Etiket; a.Blog.Baslik = Baslik; a.Blog.Alt = Alt; a.Blog.Gorunur = Gorunur; });
        Bilgi = "Blog ayarları kaydedildi.";
        return RedirectToPage();
    }

    public IActionResult OnPostGorunurluk(string kod)
    {
        string? baslik = null; var gorunur = false;
        depo.Guncelle(a =>
        {
            var y = a.Blog.Yazilar.Find(x => x.Kod == kod);
            if (y is null) return;
            y.Gorunur = !y.Gorunur;
            (baslik, gorunur) = (y.Baslik, y.Gorunur);
        });
        if (baslik is not null) Bilgi = gorunur ? $"“{baslik}” yayında." : $"“{baslik}” gizlendi.";
        return RedirectToPage();
    }

    public IActionResult OnPostSil(string kod)
    {
        string? baslik = null;
        depo.Guncelle(a =>
        {
            var y = a.Blog.Yazilar.Find(x => x.Kod == kod);
            if (y is null) return;
            a.Blog.Yazilar.Remove(y);
            baslik = y.Baslik;
        });
        if (baslik is not null) Bilgi = $"“{baslik}” silindi. Gerekirse Yedekler sayfasından geri alabilirsiniz.";
        return RedirectToPage();
    }

    private void Doldur(bool formuDa)
    {
        var b = depo.Oku().Blog;
        Yazilar = b.Yazilar.OrderByDescending(y => y.Tarih).ToList();
        if (formuDa) (Etiket, Baslik, Alt, Gorunur) = (b.Etiket, b.Baslik, b.Alt, b.Gorunur);
    }
}
