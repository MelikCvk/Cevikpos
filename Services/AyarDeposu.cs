using System.Text.Encodings.Web;
using System.Text.Json;
using CevikposWeb.Models;

namespace CevikposWeb.Services;

/// <summary>App_Data altındaki dosya yolları. Bu klasör yayın paketine girmez.</summary>
public sealed class VeriYollari
{
    public VeriYollari(string kok)
    {
        Kok = kok;
        Directory.CreateDirectory(Kok);
        Directory.CreateDirectory(YuklemeKlasoru);
        Directory.CreateDirectory(YedekKlasoru);
    }

    public string Kok { get; }
    public string AyarDosyasi => Path.Combine(Kok, "ayarlar.json");
    public string YoneticiDosyasi => Path.Combine(Kok, "yonetici.json");
    public string KurulumKoduDosyasi => Path.Combine(Kok, "kurulum-kodu.txt");
    public string YuklemeKlasoru => Path.Combine(Kok, "yuklenen");
    public string YedekKlasoru => Path.Combine(Kok, "yedekler");
    public string AnahtarKlasoru => Path.Combine(Kok, "anahtarlar");

    /// <summary>Sunucuda App_Data yazma izni yoksa burada hata verir.</summary>
    public void YazmaDene()
    {
        var deneme = Path.Combine(Kok, ".yazma-denemesi");
        File.WriteAllText(deneme, DateTime.UtcNow.ToString("O"));
        File.Delete(deneme);
    }
}

/// <summary>
/// Site ayarlarını JSON dosyasında tutar. Okumalar bellekteki kopyadan yapılır;
/// her kayıttan önce önceki sürüm App_Data/yedekler klasörüne alınır.
/// </summary>
public sealed class AyarDeposu
{
    private const int SaklananYedek = 30;

    internal static readonly JsonSerializerOptions JsonSecenekleri = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly VeriYollari _yollar;
    private readonly ILogger<AyarDeposu> _log;
    private readonly Lock _kilit = new();
    private SiteAyarlari _ayarlar;

    public AyarDeposu(VeriYollari yollar, ILogger<AyarDeposu> log)
    {
        _yollar = yollar;
        _log = log;
        _ayarlar = DosyadanOku() ?? new SiteAyarlari();
        EskiVarsayilanlariGuncelle(_ayarlar);
        _ayarlar.Duzen ??= new();
        _ayarlar.Duzen.Onar(); // eski dosyalarda bölüm sırası yok: varsayılan kurulur
        BakimSayfasiniYaz(_ayarlar);
        UrunleriGuncelle();
    }

    private const int UrunSurumu = 4;

    /// <summary>
    /// Kayıtlı sitenin ürünlerini bir kez günceller; yapılan son adım App_Data/urun-surumu.txt'de durur.
    /// 1: Rendy ve FirmaRadar eklenir (varsa atlanır, sonradan silinirse geri gelmez).
    /// 2: Logosu olmayan QR Menü, Davetiye ve ÇevikPOS kendi logosunu alır (panelden yüklenmiş logoya dokunulmaz).
    /// 3: ÇevikPOS "Yakında" olur; bağlantısı cevikpos.com'un kendisine dönüyordu.
    /// 4: Ana sayfanın Google başlığı aranan kelimeleri içerir (yalnızca eski başlık hiç değiştirilmemişse).
    /// </summary>
    private void UrunleriGuncelle()
    {
        var isaret = Path.Combine(_yollar.Kok, "urun-surumu.txt");
        try
        {
            var surum = File.Exists(isaret) && int.TryParse(File.ReadAllText(isaret).Trim(), out var n) ? n : 0;
            if (surum >= UrunSurumu) return;
            if (File.Exists(_yollar.AyarDosyasi))
            {
                // Dosya bozuksa bellekte varsayılanlar vardır; üzerine yazılmaz, sonraki açılışta yeniden denenir
                if (DosyadanOku() is null) return;
                Guncelle(a =>
                {
                    if (surum < 1)
                        a.Urunler.AddRange(Urun.SonradanEklenenler().Where(y => !a.Urunler.Any(u => AyniUrun(u, y))));
                    foreach (var v in surum < 2 ? Urun.Varsayilanlar() : [])
                        if (a.Urunler.FirstOrDefault(u => u.Id == v.Id) is { } u && string.IsNullOrWhiteSpace(u.LogoYolu))
                            u.LogoYolu = v.LogoYolu;
                    if (a.Genel.SeoBaslik == "ÇevikPos · İşletmeler için dijital çözümler")
                        a.Genel.SeoBaslik = "Web Sitesi, E-Ticaret ve Özel Yazılım | ÇevikPos";
                    if (surum < 3 && a.Urunler.FirstOrDefault(u => u.Id == "cevikpos") is { } pos) pos.Durum = UrunDurumu.Yakinda;
                });
            }
            File.WriteAllText(isaret, UrunSurumu.ToString());
        }
        catch (Exception ex) { _log.LogWarning(ex, "Ürünler güncellenemedi; sonraki açılışta yeniden denenecek."); }
    }

    private static bool AyniUrun(Urun a, Urun b) =>
        a.Id == b.Id
        || string.Equals(a.Ad.Replace(" ", ""), b.Ad, StringComparison.OrdinalIgnoreCase)
        || string.Equals(a.Adres.TrimEnd('/'), b.Adres, StringComparison.OrdinalIgnoreCase);

    /// <summary>
    /// Hiç değiştirilmemiş eski varsayılan SEO metinlerini yenileriyle değiştirir (yalnızca bellekte; ilk kayıtta dosyaya yazılır).
    /// Yönetici kendi metnini yazdıysa dokunulmaz.
    /// </summary>
    private static void EskiVarsayilanlariGuncelle(SiteAyarlari a)
    {
        if (a.Genel.SeoBaslik == GenelAyarlar.EskiSeoBaslik) a.Genel.SeoBaslik = GenelAyarlar.YeniSeoBaslik;
        if (a.Genel.SeoAciklama == GenelAyarlar.EskiSeoAciklama) a.Genel.SeoAciklama = GenelAyarlar.YeniSeoAciklama;
        if (string.IsNullOrWhiteSpace(a.Iletisim.VeriSorumlusu)) a.Iletisim.VeriSorumlusu = IletisimAyarlari.VarsayilanVeriSorumlusu;
        // İlk sürümdeki bir varsayılan yazının özeti 170 karakter sınırını 1 karakter aşıyordu; panelde kaydedilemiyordu
        foreach (var y in a.Blog?.Yazilar ?? [])
            if (y.Ozet == "Aynı iş için çok farklı teklifler mi aldınız? Web sitesi fiyatını belirleyen tasarım, sayfa sayısı, panel, e-ticaret, hosting ve bakım kalemlerini sade bir dille anlattık.")
                y.Ozet = "Aynı iş için çok farklı teklifler mi aldınız? Web sitesi fiyatını belirleyen tasarım, sayfa sayısı, panel, e-ticaret, hosting ve bakım kalemlerini sade dille anlattık.";
    }

    /// <summary>Güncelleme sırasında gösterilecek sayfayı güncel logo ve marka adıyla yeniler.</summary>
    private void BakimSayfasiniYaz(SiteAyarlari ayarlar)
    {
        try { BakimSayfasi.Yaz(ayarlar, _yollar); }
        catch (Exception ex) { _log.LogWarning(ex, "bakim.htm yazılamadı."); }
    }

    /// <summary>Geçerli ayarlar. Yalnızca okuyun; değiştirmek için <see cref="Guncelle"/> kullanın.</summary>
    public SiteAyarlari Oku() => Volatile.Read(ref _ayarlar);

    /// <summary>Düzenleme formları için bağımsız bir kopya.</summary>
    public SiteAyarlari Kopya() => Kopyala(Oku());

    /// <summary>Ayarların bir kopyasını değiştirip kaydeder.</summary>
    public void Guncelle(Action<SiteAyarlari> degistir)
    {
        lock (_kilit)
        {
            var kopya = Kopyala(_ayarlar);
            degistir(kopya);
            kopya.Duzen ??= new();
            kopya.Duzen.Onar();
            Yaz(kopya);
            Volatile.Write(ref _ayarlar, kopya);
        }
    }

    public IReadOnlyList<FileInfo> Yedekler() =>
        new DirectoryInfo(_yollar.YedekKlasoru).GetFiles("ayarlar-*.json")
            .OrderByDescending(f => f.Name).ToList();

    /// <summary>Seçilen yedeği geri yükler (geri yüklemeden önce güncel hali de yedeklenir).</summary>
    public bool YedektenDon(string dosyaAdi)
    {
        var ad = Path.GetFileName(dosyaAdi);
        if (!System.Text.RegularExpressions.Regex.IsMatch(ad, @"^ayarlar-[0-9-]+\.json$")) return false;
        var yol = Path.Combine(_yollar.YedekKlasoru, ad);
        if (!File.Exists(yol)) return false;
        var yedek = JsonSerializer.Deserialize<SiteAyarlari>(File.ReadAllText(yol), JsonSecenekleri);
        if (yedek is null) return false;
        yedek.Duzen ??= new();
        yedek.Duzen.Onar();
        lock (_kilit)
        {
            Yaz(yedek);
            Volatile.Write(ref _ayarlar, yedek);
        }
        return true;
    }

    private SiteAyarlari? DosyadanOku()
    {
        if (!File.Exists(_yollar.AyarDosyasi)) return null;
        try
        {
            return JsonSerializer.Deserialize<SiteAyarlari>(File.ReadAllText(_yollar.AyarDosyasi), JsonSecenekleri);
        }
        catch (Exception ex)
        {
            // Bozuk dosyanın üzerine yazmıyoruz; varsayılanlarla açılır, ilk kayıtta bozuk dosya yedeklenir.
            _log.LogError(ex, "ayarlar.json okunamadı, varsayılan ayarlar kullanılıyor.");
            return null;
        }
    }

    private void Yaz(SiteAyarlari ayarlar)
    {
        var hedef = _yollar.AyarDosyasi;
        if (File.Exists(hedef))
        {
            // Sunucunun saat dilimi ne olursa olsun yedek saatleri Türkiye saatiyle görünsün
            var yedekAdi = $"ayarlar-{Gorunum.TurkiyeSaati():yyyyMMdd-HHmmss-fff}.json";
            File.Copy(hedef, Path.Combine(_yollar.YedekKlasoru, yedekAdi), overwrite: true);
            foreach (var eski in Yedekler().Skip(SaklananYedek)) eski.Delete();
        }

        var gecici = hedef + ".tmp";
        File.WriteAllText(gecici, JsonSerializer.Serialize(ayarlar, JsonSecenekleri));
        File.Move(gecici, hedef, overwrite: true);
        BakimSayfasiniYaz(ayarlar);
    }

    private static SiteAyarlari Kopyala(SiteAyarlari a) =>
        JsonSerializer.Deserialize<SiteAyarlari>(JsonSerializer.Serialize(a, JsonSecenekleri), JsonSecenekleri)!;
}
