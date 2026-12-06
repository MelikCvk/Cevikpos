using CevikposWeb.Models;
using CevikposWeb.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CevikposWeb.Pages.Yonetim;

public class IndexModel(AyarDeposu depo) : PageModel
{
    public SiteAyarlari Ayarlar { get; private set; } = default!;
    public List<string> Eksikler { get; } = [];

    public void OnGet()
    {
        Ayarlar = depo.Oku();
        var il = Ayarlar.Iletisim;
        if (Gorunum.WhatsappAdresi(il) is null) Eksikler.Add("WhatsApp numarası girilmemiş: WhatsApp düğmeleri ve \"Yakında\" ürünlerin bilgi düğmesi görünmüyor.");
        if (string.IsNullOrWhiteSpace(il.Telefon)) Eksikler.Add("Telefon numarası girilmemiş.");
        if (string.IsNullOrWhiteSpace(il.Eposta)) Eksikler.Add("E-posta adresi girilmemiş.");
        if (string.IsNullOrWhiteSpace(Ayarlar.Genel.LogoYolu)) Eksikler.Add("Firma logosu yüklenmemiş, geçici logo kullanılıyor.");
        if (!Ayarlar.Urunler.Any(u => u.Gorunur)) Eksikler.Add("Sitede görünen hiç ürün yok.");
    }
}
