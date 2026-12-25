using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

/// <summary>Proje ekleme (id yok) ve düzenleme (/yonetim/proje/{id}).</summary>
public class ProjeModel(AyarDeposu depo, GorselYukleyici yukleyici) : PageModel
{
    [BindProperty] public Proje Form { get; set; } = new();
    [BindProperty] public IFormFile? Logo { get; set; }
    [BindProperty] public IFormFile? Pc { get; set; }
    [BindProperty] public IFormFile? Tel { get; set; }
    [BindProperty] public bool LogoKaldir { get; set; }
    [BindProperty] public bool PcKaldir { get; set; }
    [BindProperty] public bool TelKaldir { get; set; }
    [TempData] public string? Bilgi { get; set; }

    public bool Yeni { get; private set; }
    public Proje? Mevcut { get; private set; }

    public IActionResult OnGet(string? id)
    {
        Yeni = id is null;
        if (Yeni) return Page();
        Mevcut = depo.Kopya().Projeler.Maddeler.Find(x => x.Id == id);
        if (Mevcut is null) return NotFound();
        Form = Mevcut;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? id)
    {
        Yeni = id is null;
        Mevcut = Yeni ? null : depo.Oku().Projeler.Maddeler.Find(x => x.Id == id);
        if (!Yeni && Mevcut is null) return NotFound();

        Form.Adres = Form.Adres.Trim();
        if (Form.Adres.Length > 0 && !Form.Adres.Contains("://")) Form.Adres = "https://" + Form.Adres;
        if (Form.Adres.Length > 0 && !Gorunum.GecerliAdres(Form.Adres))
            ModelState.AddModelError("Form.Adres", "Sitenin tam adresini yazın. Örnek: https://ornek.com");
        if (!Gorunum.GecerliRenk(Form.Renk1)) ModelState.AddModelError("Form.Renk1", "Geçerli bir renk seçin.");
        if (!Gorunum.GecerliRenk(Form.Renk2)) ModelState.AddModelError("Form.Renk2", "Geçerli bir renk seçin.");
        if (Proje.Temalar.All(t => t.Kod != Form.Tema)) Form.Tema = "sade";

        var yuklenen = new List<string>();
        async Task<string?> Yukle(IFormFile? dosya, string alan)
        {
            if (dosya is not { Length: > 0 }) return null;
            var (yol, hata) = await yukleyici.KaydetAsync(dosya);
            if (hata is not null) ModelState.AddModelError(alan, hata);
            if (yol is not null) yuklenen.Add(yol);
            return yol;
        }
        var logo = await Yukle(Logo, nameof(Logo));
        var pc = await Yukle(Pc, nameof(Pc));
        var tel = await Yukle(Tel, nameof(Tel));

        if (!ModelState.IsValid)
        {
            yuklenen.ForEach(yukleyici.Sil);
            return Page();
        }

        var kayit = new Proje
        {
            Ad = Form.Ad.Trim(), Tur = Form.Tur.Trim(), Baslik = Form.Baslik.Trim(), Metin = Form.Metin.Trim(),
            Adres = Form.Adres, Dugme = Form.Dugme.Trim(), Tema = Form.Tema, Renk1 = Form.Renk1, Renk2 = Form.Renk2,
            Genis = Form.Genis, Gorunur = Form.Gorunur,
            LogoYolu = logo ?? (LogoKaldir ? "" : Mevcut?.LogoYolu ?? ""),
            PcGorseli = pc ?? (PcKaldir ? "" : Mevcut?.PcGorseli ?? ""),
            TelGorseli = tel ?? (TelKaldir ? "" : Mevcut?.TelGorseli ?? "")
        };
        depo.Guncelle(a =>
        {
            var l = a.Projeler.Maddeler;
            var i = Yeni ? -1 : l.FindIndex(x => x.Id == id);
            if (i >= 0) { kayit.Id = id!; l[i] = kayit; return; }
            var kod = Gorunum.KisaKod(kayit.Ad);
            if (kod.Length == 0) kod = "proje";
            kayit.Id = kod;
            for (var n = 2; l.Any(x => x.Id == kayit.Id); n++) kayit.Id = kod + "-" + n;
            l.Add(kayit);
        });

        Bilgi = Yeni ? $"{kayit.Ad} eklendi." : $"{kayit.Ad} kaydedildi.";
        return RedirectToPage("/Yonetim/Projeler");
    }
}
