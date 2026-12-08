using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

/// <summary>Ana sayfa bölümlerinin sırası ve görünürlüğü; yönetimden eklenen özel bölümler.</summary>
public class DuzenModel(AyarDeposu depo) : PageModel
{
    /// <summary>Sitenin amacı iletişim ve ürünler: bunlar taşınabilir ama gizlenemez.</summary>
    public static readonly IReadOnlySet<string> Gizlenemez = new HashSet<string> { "urunler", "iletisim" };

    public SiteAyarlari Ayarlar { get; private set; } = null!;
    [TempData] public string? Bilgi { get; set; }

    public void OnGet() => Ayarlar = depo.Oku();

    /// <summary>Listede görünen ad.</summary>
    public string Ad(string kod) =>
        DuzenAyarlari.Hazirlar.FirstOrDefault(h => h.Kod == kod).Ad
        ?? (Ayarlar.Duzen.OzelBul(kod) is { } o ? (o.Etiket.Length > 0 ? o.Etiket : Gorunum.Duz(o.Baslik)) : kod);

    /// <summary>Web çözümlerinin görünürlüğü kendi sayfasındaki ayardır; tek yerden yönetilsin.</summary>
    public bool Gorunur(DuzenSatiri s) => s.Kod == "hizmetler" ? Ayarlar.Hizmetler.Gorunur : s.Gorunur;

    public IActionResult OnPostTasi(string kod, int yon)
    {
        depo.Guncelle(a =>
        {
            var i = a.Duzen.Sira.FindIndex(x => x.Kod == kod);
            var j = i + Math.Sign(yon);
            if (i < 0 || j < 0 || j >= a.Duzen.Sira.Count) return;
            (a.Duzen.Sira[i], a.Duzen.Sira[j]) = (a.Duzen.Sira[j], a.Duzen.Sira[i]);
        });
        return Listeye(kod);
    }

    public IActionResult OnPostGorunurluk(string kod)
    {
        if (Gizlenemez.Contains(kod)) return Listeye(kod);
        depo.Guncelle(a =>
        {
            var s = a.Duzen.Sira.Find(x => x.Kod == kod);
            if (s is null) return;
            if (kod == "hizmetler") a.Hizmetler.Gorunur = !a.Hizmetler.Gorunur;
            else s.Gorunur = !s.Gorunur;
        });
        return Listeye(kod);
    }

    public IActionResult OnPostEkle(string? tur)
    {
        if (depo.Oku().Duzen.Ozel.Count >= DuzenAyarlari.AzamiOzel)
        {
            Bilgi = $"En fazla {DuzenAyarlari.AzamiOzel} özel bölüm eklenebilir.";
            return RedirectToPage();
        }
        var t = DuzenAyarlari.OzelTurler.Any(x => x.Kod == tur) ? tur! : "metin";
        var yeni = new OzelBolum
        {
            Id = DuzenAyarlari.YeniKimlik(),
            Tur = t,
            Etiket = DuzenAyarlari.TurAdi(t),
            Baslik = "Yeni bölüm",
            Maddeler = t is "kartlar" or "sss" ? [new() { Baslik = t == "sss" ? "Soru" : "Kart başlığı", Metin = t == "sss" ? "Cevap" : "Kısa açıklama" }] : [],
        };
        // Yeni bölüm, yayına hazır olana dek gizli eklenir
        depo.Guncelle(a =>
        {
            a.Duzen.Ozel.Add(yeni);
            var iletisim = a.Duzen.Sira.FindIndex(x => x.Kod == "iletisim");
            a.Duzen.Sira.Insert(iletisim < 0 ? a.Duzen.Sira.Count : iletisim, new DuzenSatiri { Kod = yeni.Id, Gorunur = false });
        });
        Bilgi = "Bölüm eklendi (gizli). İçeriğini doldurup kaydedin, sonra listeden “Göster”e basın.";
        return RedirectToPage("/Yonetim/OzelBolum", new { id = yeni.Id });
    }

    public IActionResult OnPostSil(string kod)
    {
        string? ad = null;
        depo.Guncelle(a =>
        {
            var o = a.Duzen.OzelBul(kod);
            if (o is null) return;
            ad = o.Etiket.Length > 0 ? o.Etiket : Gorunum.Duz(o.Baslik);
            a.Duzen.Ozel.Remove(o);
            a.Duzen.Sira.RemoveAll(x => x.Kod == kod);
        });
        if (ad is not null) Bilgi = $"“{ad}” silindi. Gerekirse Yedekler sayfasından geri alabilirsiniz.";
        return RedirectToPage();
    }

    private RedirectToPageResult Listeye(string kod) => RedirectToPage(null, null, null, "b-" + kod);
}
