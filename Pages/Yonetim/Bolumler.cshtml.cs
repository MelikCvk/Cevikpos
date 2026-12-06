using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

public class BolumlerModel(AyarDeposu depo) : PageModel
{
    public const int AzamiMadde = 6;
    public const int AzamiAdim = 6;

    [BindProperty] public BolumAyarlari Form { get; set; } = new();
    [TempData] public string? Bilgi { get; set; }

    public void OnGet()
    {
        Form = depo.Kopya().Bolumler;
        Doldur();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            Doldur();
            return Page();
        }

        var maddeler = Form.NedenMaddeleri.Take(AzamiMadde)
            .Where(m => !string.IsNullOrWhiteSpace(m.Baslik))
            .Select(m => new NedenMaddesi
            {
                Baslik = m.Baslik.Trim(),
                Metin = m.Metin.Trim(),
                Ikon = Ikonlar.Var(m.Ikon) ? m.Ikon : "yildiz",
                Renk1 = Gorunum.Renk(m.Renk1, "#818cf8"),
                Renk2 = Gorunum.Renk(m.Renk2, "#4f46e5")
            }).ToList();

        var adimlar = Form.SurecAdimlari.Take(AzamiAdim)
            .Where(s => !string.IsNullOrWhiteSpace(s.Baslik))
            .Select(s => new SurecAdimi { Baslik = s.Baslik.Trim(), Metin = s.Metin.Trim() })
            .ToList();
        var teknolojiler = string.Join(", ", Form.Teknolojiler
            .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));

        depo.Guncelle(a => a.Bolumler = new BolumAyarlari
        {
            SurecEtiket = Form.SurecEtiket.Trim(),
            SurecBaslik = Form.SurecBaslik.Trim(),
            SurecAlt = Form.SurecAlt.Trim(),
            SurecAdimlari = adimlar,
            TeknolojiBaslik = Form.TeknolojiBaslik.Trim(),
            Teknolojiler = teknolojiler,
            UrunlerEtiket = Form.UrunlerEtiket.Trim(),
            UrunlerBaslik = Form.UrunlerBaslik.Trim(),
            UrunlerAlt = Form.UrunlerAlt.Trim(),
            CanliDugme = Form.CanliDugme.Trim(),
            YakindaDugme = Form.YakindaDugme.Trim(),
            YakindaDugmeAlt = Form.YakindaDugmeAlt.Trim(),
            NedenEtiket = Form.NedenEtiket.Trim(),
            NedenBaslik = Form.NedenBaslik.Trim(),
            NedenAlt = Form.NedenAlt.Trim(),
            NedenMaddeleri = maddeler,
            IletisimEtiket = Form.IletisimEtiket.Trim(),
            IletisimBaslik = Form.IletisimBaslik.Trim(),
            IletisimMetin = Form.IletisimMetin.Trim()
        });
        Bilgi = "Bölüm metinleri kaydedildi.";
        return RedirectToPage();
    }

    private void Doldur()
    {
        Form.NedenMaddeleri = Form.NedenMaddeleri.Take(AzamiMadde).ToList();
        while (Form.NedenMaddeleri.Count < AzamiMadde) Form.NedenMaddeleri.Add(new NedenMaddesi());
        Form.SurecAdimlari = Form.SurecAdimlari.Take(AzamiAdim).ToList();
        while (Form.SurecAdimlari.Count < AzamiAdim) Form.SurecAdimlari.Add(new SurecAdimi());
    }
}
