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
        var wa = Gorunum.WhatsappAdresi(il) is not null;
        var tel = !string.IsNullOrWhiteSpace(il.Telefon);
        var ep = !string.IsNullOrWhiteSpace(il.Eposta);
        if (!wa && !tel && !ep)
            Eksikler.Add("Hiç iletişim bilgisi yok: İletişim kutusunda ziyaretçinin size ulaşacağı bir kanal görünmüyor.");
        if (!wa) Eksikler.Add("WhatsApp numarası girilmemiş: \"Proje başlat\" düğmesi WhatsApp yerine iletişim bölümüne gidiyor.");
        if (!tel) Eksikler.Add("Telefon numarası girilmemiş.");
        if (!ep) Eksikler.Add("E-posta adresi girilmemiş.");
        if (string.IsNullOrWhiteSpace(Ayarlar.Genel.LogoYolu)) Eksikler.Add("Firma logosu yüklenmemiş, geçici logo kullanılıyor.");
        if (!Ayarlar.Urunler.Any(u => u.Gorunur)) Eksikler.Add("Sitede görünen hiç ürün yok.");
    }
}
