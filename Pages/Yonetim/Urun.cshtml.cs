using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

/// <summary>Ürün ekleme (id yok) ve düzenleme (/yonetim/urun/{id}).</summary>
public class UrunModel(AyarDeposu depo, GorselYukleyici yukleyici) : PageModel
{
    public const int OzellikAdedi = 4;

    [BindProperty] public Urun Form { get; set; } = new();
    [BindProperty] public IFormFile? Logo { get; set; }
    [BindProperty] public bool LogoKaldir { get; set; }
    [TempData] public string? Bilgi { get; set; }

    public bool Yeni { get; private set; }
    public string MevcutLogo { get; private set; } = "";

    public IActionResult OnGet(string? id)
    {
        Yeni = id is null;
        if (Yeni)
        {
            Form = new Urun();
        }
        else
        {
            var u = depo.Kopya().Urunler.Find(x => x.Id == id);
            if (u is null) return NotFound();
            Form = u;
            MevcutLogo = u.LogoYolu;
        }
        Doldur();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(string? id)
    {
        Yeni = id is null;
        var mevcut = Yeni ? null : depo.Oku().Urunler.Find(x => x.Id == id);
        if (!Yeni && mevcut is null) return NotFound();
        MevcutLogo = mevcut?.LogoYolu ?? "";

        Form.Ad = Form.Ad.Trim();
        var otomatikKod = string.IsNullOrWhiteSpace(Form.Id);
        Form.Id = otomatikKod ? Gorunum.KisaKod(Form.Ad) : Form.Id.Trim().ToLowerInvariant();
        Form.Adres = Form.Adres.Trim();
        ModelState.Remove("Form.Id");
        if (otomatikKod && Form.Ad.Length == 0)
        {
            // Ad boşsa yalnızca "Ürün adı boş olamaz" uyarısı yeter
        }
        else if (otomatikKod && Form.Id.Length == 0)
            ModelState.AddModelError("Form.Id", "Addan kısa kod üretilemedi. Bu alana örneğin qr-menu yazın.");
        else if (!System.Text.RegularExpressions.Regex.IsMatch(Form.Id, "^[a-z0-9-]{1,40}$"))
            ModelState.AddModelError("Form.Id", "Kısa kod yalnızca küçük harf (Türkçe karakter olmadan), rakam ve tire içerebilir.");
        else if (depo.Oku().Urunler.Any(u => u.Id == Form.Id && u.Id != id))
            ModelState.AddModelError("Form.Id", otomatikKod
                ? $"Bu addan üretilen kısa kod ({Form.Id}) başka bir üründe kullanılıyor. Kısa kod alanına farklı bir kod yazın."
                : "Bu kısa kod başka bir üründe kullanılıyor.");

        if (Form.Durum is not (UrunDurumu.Canli or UrunDurumu.Yakinda)) Form.Durum = UrunDurumu.Yakinda;
        if (Form.Adres.Length > 0 && !Gorunum.GecerliAdres(Form.Adres))
            ModelState.AddModelError("Form.Adres", "Adres https:// ile başlayan tam bir link olmalı. Örnek: https://iadego.cevikpos.com");
        if (Form.Durum == UrunDurumu.Canli && Form.Adres.Length == 0)
            ModelState.AddModelError("Form.Adres", "Canlı ürün için adres (link) gerekli.");
        if (!Gorunum.GecerliRenk(Form.Renk1)) ModelState.AddModelError("Form.Renk1", "Geçerli bir renk seçin.");
        if (!Gorunum.GecerliRenk(Form.Renk2)) ModelState.AddModelError("Form.Renk2", "Geçerli bir renk seçin.");
        if (!Ikonlar.Var(Form.Ikon)) Form.Ikon = "yildiz";
        for (var i = 0; i < Form.Ozellikler.Count; i++)
            if (Form.Ozellikler[i]?.Length > 60) ModelState.AddModelError($"Form.Ozellikler[{i}]", "Özellik en fazla 60 karakter olabilir.");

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
            // Otomatik bırakılan kısa kod, ad değişirse yeniden üretilebilsin diye boş kalır
            if (otomatikKod && !ModelState.ContainsKey("Form.Id")) Form.Id = "";
            Doldur();
            return Page();
        }

        var kayit = new Urun
        {
            Id = Form.Id,
            Ad = Form.Ad,
            Kisa = Form.Kisa.Trim(),
            Kimin = Form.Kimin.Trim(),
            Aciklama = Form.Aciklama.Trim(),
            Ozellikler = Form.Ozellikler.Take(OzellikAdedi).Select(o => (o ?? "").Trim()).Where(o => o.Length > 0).ToList(),
            Adres = Form.Adres,
            Durum = Form.Durum,
            Renk1 = Form.Renk1,
            Renk2 = Form.Renk2,
            Ikon = Form.Ikon,
            Gorunur = Form.Gorunur,
            LogoYolu = yeniLogo ?? (LogoKaldir ? "" : MevcutLogo)
        };

        depo.Guncelle(a =>
        {
            var i = Yeni ? -1 : a.Urunler.FindIndex(x => x.Id == id);
            if (i >= 0) a.Urunler[i] = kayit;
            else a.Urunler.Add(kayit);
        });
        // Eski görsel silinmez: Yedekler sayfasından geri dönülürse yine görünsün.

        Bilgi = Yeni ? $"{kayit.Ad} eklendi." : $"{kayit.Ad} kaydedildi.";
        return RedirectToPage("/Yonetim/Urunler");
    }

    private void Doldur()
    {
        Form.Ozellikler = Form.Ozellikler.Take(OzellikAdedi).ToList();
        while (Form.Ozellikler.Count < OzellikAdedi) Form.Ozellikler.Add("");
    }
}
