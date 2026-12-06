/* ÇevikPos yönetim paneli — küçük yardımcılar */
(function () {
    'use strict';

    // Mobilde yatay menü: açık sayfa görünür alanda olsun
    var aktif = document.querySelector('.yan-menu a.aktif');
    if (aktif && window.innerWidth < 1024) aktif.scrollIntoView({ block: 'nearest', inline: 'center' });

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
            if (hedef) hedef.innerHTML = '<img src="' + adres + '" alt="">';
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
        bul('durum').forEach(function (r) {
            r.addEventListener('change', function () {
                form.querySelector('[data-onizleme-durum]').textContent = r.value === 'canli' ? '● Canlı' : 'Yakında';
            });
        });
        var ikonKutusu = form.querySelector('[data-onizleme-ikon]');
        bul('ikon').forEach(function (r) {
            r.addEventListener('change', function () {
                if (ikonKutusu.querySelector('img')) return; // logo varken ikon görünmez
                ikonKutusu.innerHTML = r.nextElementSibling.innerHTML;
            });
        });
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
