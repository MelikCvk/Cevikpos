using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

public class HizmetlerModel(AyarDeposu depo) : PageModel
{
    public const int AzamiHizmet = 9;
    public const int AzamiSoru = 8;

    [BindProperty] public HizmetAyarlari Form { get; set; } = new();
    [TempData] public string? Bilgi { get; set; }

    public void OnGet()
    {
        Form = depo.Kopya().Hizmetler;
        Doldur();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            Doldur();
            return Page();
        }

        var maddeler = Form.Maddeler.Take(AzamiHizmet)
            .Where(m => !string.IsNullOrWhiteSpace(m.Baslik))
            .Select(m => new Hizmet
            {
                Baslik = m.Baslik.Trim(),
                Metin = m.Metin.Trim(),
                Etiketler = string.Join(", ", m.Etiketler.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)),
                Ikon = Ikonlar.Var(m.Ikon) ? m.Ikon : "yildiz",
                Renk1 = Gorunum.Renk(m.Renk1, "#818cf8"),
                Renk2 = Gorunum.Renk(m.Renk2, "#4f46e5")
            }).ToList();

        var sorular = Form.Sorular.Take(AzamiSoru)
            .Where(q => !string.IsNullOrWhiteSpace(q.Baslik) && !string.IsNullOrWhiteSpace(q.Cevap))
            .Select(q => new Soru { Baslik = q.Baslik.Trim(), Cevap = q.Cevap.Trim() })
            .ToList();

        depo.Guncelle(a => a.Hizmetler = new HizmetAyarlari
        {
            Gorunur = Form.Gorunur,
            Etiket = Form.Etiket.Trim(),
            Baslik = Form.Baslik.Trim(),
            Alt = Form.Alt.Trim(),
            Dugme = Form.Dugme.Trim(),
            DugmeAlt = Form.DugmeAlt.Trim(),
            WhatsappMesaji = Form.WhatsappMesaji.Trim(),
            Maddeler = maddeler,
            Sorular = sorular
        });
        Bilgi = "Web çözümleri bölümü kaydedildi.";
        return RedirectToPage();
    }

    private void Doldur()
    {
        Form.Maddeler = Form.Maddeler.Take(AzamiHizmet).ToList();
        while (Form.Maddeler.Count < AzamiHizmet) Form.Maddeler.Add(new Hizmet());
        Form.Sorular = Form.Sorular.Take(AzamiSoru).ToList();
        while (Form.Sorular.Count < AzamiSoru) Form.Sorular.Add(new Soru());
    }
}
