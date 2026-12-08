using System.Text.RegularExpressions;
using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

/// <summary>Blog yazısı ekleme (kod yok) ve düzenleme (/yonetim/blogyazi/{kod}).</summary>
public partial class BlogYaziModel(AyarDeposu depo) : PageModel
{
    [BindProperty] public BlogYazisi Form { get; set; } = new();
    [TempData] public string? Bilgi { get; set; }
    public bool Yeni { get; private set; }

    public IActionResult OnGet(string? kod)
    {
        Yeni = kod is null;
        if (Yeni) return Page();
        var y = depo.Kopya().Blog.Yazilar.Find(x => x.Kod == kod);
        if (y is null) return NotFound();
        Form = y;
        return Page();
    }

    public IActionResult OnPost(string? kod)
    {
        Yeni = kod is null;
        if (!Yeni && depo.Oku().Blog.Yazilar.All(x => x.Kod != kod)) return NotFound();

        Form.Baslik = Form.Baslik.Trim();
        Form.Ozet = Form.Ozet.Trim();
        Form.Icerik = Form.Icerik.Trim();
        var otomatik = string.IsNullOrWhiteSpace(Form.Kod);
        Form.Kod = otomatik ? Gorunum.KisaKod(Form.Baslik) : Form.Kod.Trim().ToLowerInvariant();
        if (Form.Kod.Length > 80) Form.Kod = Form.Kod[..80].TrimEnd('-');
        ModelState.Remove("Form.Kod");

        if (Form.Baslik.Length > 0 && !KodDeseni().IsMatch(Form.Kod))
            ModelState.AddModelError("Form.Kod", "Adres yalnızca küçük harf (Türkçe karakter olmadan), rakam ve tire içerebilir.");
        else if (depo.Oku().Blog.Yazilar.Any(x => x.Kod == Form.Kod && x.Kod != kod))
            ModelState.AddModelError("Form.Kod", $"“{Form.Kod}” adresi başka bir yazıda kullanılıyor. Adres alanına farklı bir değer yazın.");

        if (!ModelState.IsValid)
        {
            if (otomatik && !ModelState.ContainsKey("Form.Kod")) Form.Kod = "";
            return Page();
        }

        var kayit = new BlogYazisi { Kod = Form.Kod, Baslik = Form.Baslik, Ozet = Form.Ozet, Icerik = Form.Icerik, Tarih = Form.Tarih, Gorunur = Form.Gorunur };
        depo.Guncelle(a =>
        {
            var i = Yeni ? -1 : a.Blog.Yazilar.FindIndex(x => x.Kod == kod);
            if (i >= 0) a.Blog.Yazilar[i] = kayit;
            else a.Blog.Yazilar.Add(kayit);
        });
        Bilgi = Yeni ? $"“{kayit.Baslik}” eklendi." : $"“{kayit.Baslik}” kaydedildi.";
        return RedirectToPage("/Yonetim/Blog");
    }

    [GeneratedRegex("^[a-z0-9]+(-[a-z0-9]+)*$")]
    private static partial Regex KodDeseni();
}
