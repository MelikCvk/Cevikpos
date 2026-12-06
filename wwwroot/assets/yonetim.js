/* ÇevikPos yönetim paneli — küçük yardımcılar */
(function () {
    'use strict';

    // Mobilde yatay menü: açık sayfa görünür alanda olsun
    var aktif = document.querySelector('.yan-menu a.aktif');
    if (aktif && window.innerWidth < 1024) aktif.scrollIntoView({ block: 'nearest', inline: 'center' });

    // Kayıt hatalıysa ilk hatalı alanı göster
    var ilkHata = Array.prototype.find.call(document.querySelectorAll('.field-validation-error'), function (h) {
        return h.textContent.trim() !== '';
    });
    if (ilkHata) {
        var hataAlani = ilkHata.closest('.alan') || ilkHata;
        hataAlani.scrollIntoView({ block: 'center' });
        var hataGirdi = hataAlani.querySelector('input, textarea, select');
        if (hataGirdi) hataGirdi.focus({ preventScroll: true });
    }

    // Silme / geri yükleme onayı
    document.querySelectorAll('form[data-onay]').forEach(function (f) {
        f.addEventListener('submit', function (e) {
            if (!window.confirm(f.getAttribute('data-onay'))) e.preventDefault();
        });
    });

    // "Kaydedildi" uyarısı birkaç saniye sonra kaybolur
    document.querySelectorAll('[data-kaybol]').forEach(function (u) {
        setTimeout(function () { u.style.opacity = '0'; }, 4000);
        setTimeout(function () { u.remove(); }, 4500);
    });

    // Karakter sayacı
    document.querySelectorAll('[data-sayac]').forEach(function (g) {
        var s = document.createElement('span');
        s.className = 'sayac';
        g.insertAdjacentElement('afterend', s);
        var yaz = function () { s.textContent = g.value.length + ' / ' + g.getAttribute('maxlength'); };
        g.addEventListener('input', yaz);
        yaz();
    });

    // Görsel seçilince önizleme
    document.querySelectorAll('input[type=file][data-onizleme]').forEach(function (g) {
        g.addEventListener('change', function () {
            var dosya = g.files && g.files[0];
            if (!dosya || !/^image\//.test(dosya.type)) return;
            var adres = URL.createObjectURL(dosya);
            var hedef = document.querySelector('[data-onizleme-hedef]') || document.querySelector('[data-onizleme-ikon]');
            if (hedef) {
                hedef.innerHTML = '<img src="' + adres + '" alt="">';
                if (hedef.classList.contains('onizleme-ikon')) hedef.classList.add('onizleme-ikon-logo');
            }
        });
    });

    // Ürün formu: canlı önizleme kartı
    var form = document.querySelector('[data-urun-formu]');
    if (form) {
        var kart = form.querySelector('[data-onizleme-kart]');
        var bul = function (ad) { return form.querySelectorAll('[data-bagla="' + ad + '"]'); };
        var r1 = bul('renk1')[0], r2 = bul('renk2')[0];
        var renkUygula = function () {
            kart.style.setProperty('--c1', r1.value);
            kart.style.setProperty('--c2', r2.value);
        };
        r1.addEventListener('input', renkUygula);
        r2.addEventListener('input', renkUygula);
        form.querySelectorAll('[data-palet]').forEach(function (p) {
            p.addEventListener('click', function () {
                var r = p.getAttribute('data-palet').split(' ');
                r1.value = r[0]; r2.value = r[1];
                renkUygula();
            });
        });
        var metin = function (ad, hedef, bos) {
            var g = bul(ad)[0], h = form.querySelector(hedef);
            if (!g || !h) return;
            g.addEventListener('input', function () { h.textContent = g.value || bos; });
        };
        metin('ad', '[data-onizleme-ad]', 'Ürün adı');
        metin('kisa', '[data-onizleme-kisa]', '');

        // Durum ve adres: sitede olduğu gibi, yalnızca "Canlı" + geçerli https adresiyle canlı görünür
        var adresGirdi = bul('adres')[0];
        var adresKutu = form.querySelector('[data-onizleme-adres]');
        var durumKutu = form.querySelector('[data-onizleme-durum]');
        var durumGuncelle = function () {
            var secili = form.querySelector('[data-bagla="durum"]:checked');
            var adres = adresGirdi ? adresGirdi.value.trim() : '';
            var alan = '';
            try { var u = new URL(adres); if (u.protocol === 'https:' || u.protocol === 'http:') alan = u.host; } catch (e) { }
            var canli = !!secili && secili.value === 'canli' && alan !== '';
            kart.classList.toggle('onizleme-canli', canli);
            if (adresKutu) adresKutu.textContent = canli ? alan : 'geliştiriliyor…';
            if (durumKutu) durumKutu.textContent = canli ? '● Canlı' : '● Yakında';
        };
        bul('durum').forEach(function (r) { r.addEventListener('change', durumGuncelle); });
        if (adresGirdi) adresGirdi.addEventListener('input', durumGuncelle);
        var ikonKutusu = form.querySelector('[data-onizleme-ikon]');
        var kaldir = form.querySelector('#LogoKaldir');
        var ikonGoster = function () {
            var s = form.querySelector('[data-bagla="ikon"]:checked');
            if (s) ikonKutusu.innerHTML = s.nextElementSibling.innerHTML;
            ikonKutusu.classList.remove('onizleme-ikon-logo');
        };
        bul('ikon').forEach(function (r) {
            r.addEventListener('change', function () {
                if (ikonKutusu.querySelector('img')) return; // logo varken ikon görünmez
                ikonGoster();
            });
        });
        if (kaldir && ikonKutusu.getAttribute('data-logo')) {
            kaldir.addEventListener('change', function () {
                if (kaldir.checked) { ikonGoster(); return; }
                var img = document.createElement('img');
                img.src = ikonKutusu.getAttribute('data-logo'); img.alt = '';
                ikonKutusu.replaceChildren(img);
                ikonKutusu.classList.add('onizleme-ikon-logo');
            });
        }
    }

    // Neden maddeleri: ikon ve renk önizleme
    var sablon = document.getElementById('ikon-sablonlari');
    document.querySelectorAll('[data-madde]').forEach(function (m) {
        var kutu = m.querySelector('[data-madde-ikon]');
        var sec = m.querySelector('[data-madde-ikon-sec]');
        if (sec && sablon) {
            sec.addEventListener('change', function () {
                var k = sablon.content.querySelector('[data-ikon="' + sec.value + '"]');
                if (k) kutu.innerHTML = k.innerHTML;
            });
        }
        m.querySelectorAll('[data-madde-renk]').forEach(function (r) {
            r.addEventListener('input', function () {
                m.style.setProperty('--c' + r.getAttribute('data-madde-renk'), r.value);
            });
        });
    });
})();
