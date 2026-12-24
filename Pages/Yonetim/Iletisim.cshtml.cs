using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

public class IletisimModel(AyarDeposu depo) : PageModel
{
    [BindProperty] public IletisimAyarlari Form { get; set; } = new();
    [TempData] public string? Bilgi { get; set; }

    public void OnGet() => Form = depo.Kopya().Iletisim;

    public IActionResult OnPost()
    {
        if (Form.Whatsapp.Trim().Length > 0 && Gorunum.UluslararasiNumara(Form.Whatsapp) is null)
            ModelState.AddModelError("Form.Whatsapp", "Numarayı 0532 123 45 67 biçiminde yazın.");
        if (Form.Telefon.Trim().Length > 0 && Gorunum.UluslararasiNumara(Form.Telefon) is null)
            ModelState.AddModelError("Form.Telefon", "Numarayı 0532 123 45 67 ya da 0212 123 45 67 biçiminde yazın.");
        if (Form.Instagram.Trim().Length > 0 && Gorunum.InstagramAdresi(Form.Instagram) is null)
            ModelState.AddModelError("Form.Instagram", "Hesap adını (@cevikpos) ya da profil linkini yazın.");
        if (Form.Linkedin.Trim().Length > 0 && Gorunum.LinkedinAdresi(Form.Linkedin) is null)
            ModelState.AddModelError("Form.Linkedin", "linkedin.com/in/… ya da linkedin.com/company/… adresini yazın.");
        if (!ModelState.IsValid) return Page();

        depo.Guncelle(a => a.Iletisim = new IletisimAyarlari
        {
            Whatsapp = Form.Whatsapp.Trim(),
            WhatsappAltYazi = Form.WhatsappAltYazi.Trim(),
            WhatsappMesaji = Form.WhatsappMesaji.Trim(),
            Telefon = Form.Telefon.Trim(),
            Eposta = Form.Eposta.Trim(),
            Adres = Form.Adres.Trim(),
            Instagram = Gorunum.InstagramAdresi(Form.Instagram) ?? "",
            Linkedin = Gorunum.LinkedinAdresi(Form.Linkedin) ?? "",
            VeriSorumlusu = string.IsNullOrWhiteSpace(Form.VeriSorumlusu) ? IletisimAyarlari.VarsayilanVeriSorumlusu : Form.VeriSorumlusu.Trim(),
            KvkkEposta = Form.KvkkEposta.Trim(),
            KvkkAdres = Form.KvkkAdres.Trim()
        });
        Bilgi = "İletişim bilgileri kaydedildi.";
        return RedirectToPage();
    }
}
