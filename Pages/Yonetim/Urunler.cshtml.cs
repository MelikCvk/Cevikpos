using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

public class UrunlerModel(AyarDeposu depo) : PageModel
{
    public IReadOnlyList<Urun> Urunler { get; private set; } = [];
    [TempData] public string? Bilgi { get; set; }

    public void OnGet() => Urunler = depo.Oku().Urunler;

    public IActionResult OnPostTasi(string id, int yon)
    {
        var bulundu = false;
        depo.Guncelle(a =>
        {
            var i = a.Urunler.FindIndex(u => u.Id == id);
            var j = i + Math.Sign(yon);
            if (i < 0 || j < 0 || j >= a.Urunler.Count) return;
            (a.Urunler[i], a.Urunler[j]) = (a.Urunler[j], a.Urunler[i]);
            bulundu = true;
        });
        return Listeye(bulundu ? id : null);
    }

    /// <summary>İşlemden sonra liste, işlem yapılan ürünün hizasında açılır.</summary>
    private RedirectToPageResult Listeye(string? id) =>
        RedirectToPage(null, null, null, id is null ? null : "u-" + id);

    public IActionResult OnPostGorunurluk(string id)
    {
        string? ad = null; var gorunur = false;
        depo.Guncelle(a =>
        {
            var u = a.Urunler.Find(x => x.Id == id);
            if (u is null) return;
            u.Gorunur = !u.Gorunur;
            ad = u.Ad; gorunur = u.Gorunur;
        });
        if (ad is not null) Bilgi = gorunur ? $"{ad} artık sitede görünüyor." : $"{ad} sitede gizlendi.";
        return Listeye(ad is null ? null : id);
    }

    public IActionResult OnPostSil(string id)
    {
        Urun? silinen = null;
        depo.Guncelle(a =>
        {
            silinen = a.Urunler.Find(x => x.Id == id);
            if (silinen is not null) a.Urunler.Remove(silinen);
        });
        if (silinen is not null)
        {
            // Görsel dosyası silinmez; yedekten geri alınırsa logo da geri gelir.
            Bilgi =$"{silinen.Ad} silindi. Gerekirse Yedekler sayfasından geri alabilirsiniz.";
        }
        return RedirectToPage();
    }
}
