using CevikposWeb.Models;

namespace CevikposWeb.Services;

/// <summary>KVKK aydınlatma metni ve gizlilik/çerez politikası (cevikpos.com). Veri sorumlusu bilgisi panelde İletişim sayfasından gelir.</summary>
public static class YasalMetin
{
    public static readonly DateOnly Guncelleme = new(2026, 12, 8);

    /// <summary>Blog biçimi başlığın ayrı paragraf olmasını ister: her "## " satırından sonra boş satır.</summary>
    private static string Duzenle(string metin) => System.Text.RegularExpressions.Regex.Replace(metin.Replace("\r\n", "\n"), @"^(## .+)\n(?!\n)", "$1\n\n", System.Text.RegularExpressions.RegexOptions.Multiline);

    private static string Ilk(params string?[] d) => d.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x))?.Trim() ?? "";

    public static string Kvkk(SiteGorunumu site)
    {
        var i = site.Ayarlar.Iletisim;
        var vs = Ilk(i.VeriSorumlusu, site.MarkaDuz);
        var eposta = Ilk(i.KvkkEposta, i.Eposta, "sitedeki WhatsApp ve telefon kanalları");
        var adres = Ilk(i.KvkkAdres, i.Adres, "yazılı başvuru adresi için lütfen e-posta ile iletişime geçin");
        return Duzenle($"""
            Bu metin, **{site.MarkaDuz}** web sitesi (cevikpos.com) üzerinden işlenen kişisel veriler hakkında, 6698 sayılı Kişisel Verilerin Korunması Kanunu'nun (“KVKK”) 10. maddesi uyarınca sizi bilgilendirmek için hazırlanmıştır.

            ## 1. Veri sorumlusu
            - **Veri sorumlusu:** {vs}
            - **Adres:** {adres}
            - **E-posta:** {eposta}

            ## 2. Hangi kişisel verileri işliyoruz?
            - **İletişim bilgileri:** WhatsApp, telefon veya e-posta ile bize ulaştığınızda paylaştığınız ad soyad, telefon numarası, e-posta adresi ve mesaj içeriği.
            - **Teklif ve proje bilgileri:** Proje talebiniz için ilettiğiniz işletme adı, ihtiyaçlar ve benzeri bilgiler.
            - **İşlem güvenliği bilgileri:** Siteyi ziyaret ettiğinizde sunucu tarafından tutulan IP adresi, tarih-saat ve tarayıcı bilgisi.

            ## 3. Hangi amaçlarla işliyoruz?
            - Sorularınıza ve teklif taleplerinize dönüş yapmak
            - Sözleşme öncesi görüşmeleri ve proje sürecini yürütmek
            - Sitenin güvenliğini sağlamak ve kötüye kullanımı önlemek
            - Yasal yükümlülüklerimizi yerine getirmek

            ## 4. Hukuki sebepler
            Kişisel verileriniz KVKK m.5/2 kapsamında; **(c)** bir sözleşmenin kurulması veya ifasıyla doğrudan ilgili olması, **(ç)** hukuki yükümlülüğün yerine getirilmesi ve **(f)** temel hak ve özgürlüklerinize zarar vermemek kaydıyla meşru menfaatimiz için zorunlu olması sebeplerine dayanılarak işlenir.

            ## 5. Kişisel veriler kimlere aktarılır?
            - **Hizmet sağlayıcılar:** Sitenin barındırıldığı sunucu (hosting) hizmeti sağlayıcısı.
            - **Yetkili kurumlar:** Kanunen talep edilmesi hâlinde yetkili kamu kurum ve kuruluşları.

            WhatsApp düğmesine bastığınızda yazışma WhatsApp (Meta Platforms) üzerinden, sizin başlatmanızla gerçekleşir ve WhatsApp'ın kendi gizlilik koşullarına tabidir. Kişisel verileriniz pazarlama amacıyla üçüncü kişilere satılmaz veya kiralanmaz.

            ## 6. Toplama yöntemi
            Verileriniz; WhatsApp, telefon ve e-posta yazışmaları ile sunucu kayıtları aracılığıyla, elektronik ortamda toplanır.

            ## 7. Ne kadar süre saklıyoruz?
            - **Yazışmalar ve teklif bilgileri:** Görüşme sonuçlandıktan sonra en fazla 2 yıl; sözleşme kurulursa ilgili mevzuatta öngörülen süre boyunca.
            - **Sunucu kayıtları:** Güvenlik amacıyla sınırlı süre.

            ## 8. Ürünlerimiz
            İadeGo, QR Menü ve Online Davetiye gibi ürünlerimizin her biri kendi sitesinde, o ürüne özel bir aydınlatma metni yayınlar. Bu metin yalnızca cevikpos.com tanıtım sitesini kapsar.

            ## 9. Haklarınız (KVKK m.11)
            Veri sorumlusuna başvurarak kişisel verilerinizin:

            - işlenip işlenmediğini öğrenme, işlenmişse bilgi talep etme,
            - işlenme amacını ve amacına uygun kullanılıp kullanılmadığını öğrenme,
            - yurt içinde veya yurt dışında aktarıldığı üçüncü kişileri bilme,
            - eksik veya yanlış işlenmişse düzeltilmesini, KVKK m.7 şartlarıyla silinmesini veya yok edilmesini ve bu işlemlerin aktarıldığı üçüncü kişilere bildirilmesini isteme,
            - münhasıran otomatik sistemlerle analiz edilmesi sonucu aleyhinize bir sonuç çıkmasına itiraz etme,
            - kanuna aykırı işlenmesi sebebiyle zarara uğramanız hâlinde zararın giderilmesini talep etme haklarına sahipsiniz.

            ## 10. Başvuru
            Taleplerinizi **{eposta}** adresine e-posta ile veya **{adres}** adresine yazılı olarak iletebilirsiniz. Başvurunuz en geç 30 gün içinde ücretsiz sonuçlandırılır.
            """);
    }

    public static string Gizlilik(SiteGorunumu site)
    {
        var i = site.Ayarlar.Iletisim;
        var eposta = Ilk(i.KvkkEposta, i.Eposta, "sitedeki iletişim kanalları");
        return Duzenle($"""
            **{site.MarkaDuz}** olarak gizliliğinize önem veriyoruz. Bu sayfa, cevikpos.com'u ziyaret ederken hangi bilgilerin tutulduğunu ve çerezleri nasıl kullandığımızı açıklar. Kişisel verilerin işlenmesine ilişkin ayrıntılar için [KVKK Aydınlatma Metni](/kvkk)'ni inceleyebilirsiniz.

            ## Reklam ve takip yok
            Sitemizde **reklam, sosyal medya takip pikseli veya analiz (istatistik) çerezi kullanılmaz.** Ziyaretleriniz üçüncü taraf reklam şirketleriyle paylaşılmaz.

            ## Kullandığımız çerezler
            Ziyaretçiler için çerez kullanılmaz. Yalnızca yönetim paneline giriş yapan yöneticiler için, oturumu açık tutan **zorunlu** bir çerez ve form güvenlik çerezi kullanılır.

            ## Formlar ve iletişim
            Sitede ziyaretçi bilgisi toplayan bir form bulunmaz. Bize WhatsApp, telefon veya e-posta ile ulaştığınızda paylaştığınız bilgiler yalnızca size dönüş yapmak için kullanılır.

            ## Güvenlik
            Siteye bağlantılar şifreli (HTTPS) yapılır. Yönetim paneli arama motorlarına kapalıdır; hatalı giriş denemeleri sınırlandırılır.

            ## Dış bağlantılar
            Sitemizde ürünlerimizin sitelerine ve WhatsApp gibi dış hizmetlere bağlantılar bulunur. Bu sitelerin gizlilik uygulamaları kendi politikalarına tabidir.

            ## İletişim
            Gizlilikle ilgili sorularınız için: **{eposta}**
            """);
    }
}
