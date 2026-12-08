using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

/// <summary>Yönetimden eklenen bir bölümün içeriği.</summary>
public class OzelBolumModel(AyarDeposu depo, GorselYukleyici yukleyici) : PageModel
{
    /// <summary>Formda gösterilen boş madde satırı sayısı (boş bırakılanlar kaydedilmez).</summary>
    public const int FormMadde = DuzenAyarlari.AzamiMadde;

    [BindProperty] public OzelBolum Form { get; set; } = new();
    [BindProperty] public IFormFile? Gorsel { get; set; }
    [BindProperty] public bool GorselKaldir { get; set; }
    public string MevcutGorsel { get; private set; } = "";
    public string? Hata { get; private set; }

    public IActionResult OnGet(string id)
    {
        if (depo.Kopya().Duzen.OzelBul(id) is not { } o) return NotFound();
        Form = o;
        MevcutGorsel = o.GorselYolu;
        Doldur();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string id)
    {
        if (depo.Oku().Duzen.OzelBul(id) is not { } mevcut) return NotFound();
        MevcutGorsel = mevcut.GorselYolu;
        Form.Id = mevcut.Id;
        Form.Tur = mevcut.Tur; // tür sonradan değişmez: içerik kaybolmasın
        Form.GorselYolu = mevcut.GorselYolu;

        string? yeni = null;
        if (Form.Tur == "gorsel" && Gorsel is { Length: > 0 })
        {
            var (yol, hata) = await yukleyici.KaydetAsync(Gorsel);
            if (hata is not null) { Hata = hata; Doldur(); return Page(); }
            yeni = yol;
        }
        Form.GorselYolu = yeni ?? (GorselKaldir ? "" : mevcut.GorselYolu);

        Hata = OzelBolumKurallari.Temizle(Form);
        if (Hata is not null)
        {
            yukleyici.Sil(yeni);
            Doldur();
            return Page();
        }

        depo.Guncelle(a =>
        {
            var i = a.Duzen.Ozel.FindIndex(x => x.Id == id);
            if (i >= 0) a.Duzen.Ozel[i] = Form;
        });
        var gorunur = depo.Oku().Duzen.Sira.Find(x => x.Kod == id)?.Gorunur ?? false;
        TempData["Bilgi"] = gorunur ? "Bölüm kaydedildi." : "Bölüm kaydedildi. Şu an gizli: sitede görünmesi için listeden “Göster”e basın.";
        return RedirectToPage("/Yonetim/Duzen", null, null, "b-" + id);
    }

    private void Doldur()
    {
        if (Form.Tur is not ("kartlar" or "sss")) return;
        Form.Maddeler = (Form.Maddeler ?? []).Take(FormMadde).ToList();
        while (Form.Maddeler.Count < FormMadde) Form.Maddeler.Add(new OzelMadde());
    }
}
