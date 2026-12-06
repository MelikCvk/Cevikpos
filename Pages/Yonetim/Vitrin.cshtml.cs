using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

public class VitrinModel(AyarDeposu depo) : PageModel
{
    public const int SayiAdedi = 3;

    [BindProperty] public VitrinAyarlari Form { get; set; } = new();
    [TempData] public string? Bilgi { get; set; }

    public void OnGet()
    {
        Form = depo.Kopya().Vitrin;
        Doldur();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            Doldur();
            return Page();
        }
        depo.Guncelle(a => a.Vitrin = new VitrinAyarlari
        {
            Rozet = Form.Rozet.Trim(),
            Baslik = Form.Baslik.Trim(),
            AltMetin = Form.AltMetin.Trim(),
            AnaDugme = Form.AnaDugme.Trim(),
            IkinciDugme = Form.IkinciDugme.Trim(),
            TerminalMesaji = Form.TerminalMesaji.Trim(),
            Sayilar = Form.Sayilar.Take(SayiAdedi)
                .Select(s => new Sayi { Deger = s.Deger.Trim(), Aciklama = s.Aciklama.Trim() }).ToList()
        });
        Bilgi = "Giriş bölümü kaydedildi.";
        return RedirectToPage();
    }

    private void Doldur()
    {
        Form.Sayilar = Form.Sayilar.Take(SayiAdedi).ToList();
        while (Form.Sayilar.Count < SayiAdedi) Form.Sayilar.Add(new Sayi());
    }
}
