/* ÇevikPos — ana sayfa davranışı. İçerik sunucuda üretilir; bu dosya yalnızca süsler.
   JS kapalıysa ya da "hareketi azalt" açıksa sayfa olduğu gibi, eksiksiz görünür. */
(function () {
    'use strict';

    var azHareket = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    var ust = document.getElementById('ust');

    /* Mobil menü */
    var dugme = ust && ust.querySelector('.menu-dugme');
    if (dugme) {
        var kapat = function () {
            ust.classList.remove('menu-acik');
            dugme.setAttribute('aria-expanded', 'false');
            dugme.setAttribute('aria-label', 'Menüyü aç');
        };
        var konum = function () { return Math.max(0, window.scrollY || window.pageYOffset); };
        var acilis = 0;
        dugme.addEventListener('click', function () {
            acilis = konum();
            var acik = ust.classList.toggle('menu-acik');
            dugme.setAttribute('aria-expanded', acik ? 'true' : 'false');
            dugme.setAttribute('aria-label', acik ? 'Menüyü kapat' : 'Menüyü aç');
        });
        ust.querySelectorAll('.menu a').forEach(function (a) { a.addEventListener('click', kapat); });
        document.addEventListener('keydown', function (e) { if (e.key === 'Escape') kapat(); });
        // Sayfa kaydırılınca ya da menünün dışına dokununca kapanır (parmak titremesi sayılmaz)
        window.addEventListener('scroll', function () {
            if (ust.classList.contains('menu-acik') && Math.abs(konum() - acilis) > 24) kapat();
        }, { passive: true });
        var disDokunus = false;
        document.addEventListener('pointerdown', function (e) {
            disDokunus = ust.classList.contains('menu-acik') && !ust.contains(e.target);
            if (disDokunus) kapat();
        });
        // Menüyü kapatan dokunuş alttaki bağlantıyı açmasın
        document.addEventListener('click', function (e) {
            if (disDokunus && !ust.contains(e.target)) { e.preventDefault(); e.stopPropagation(); }
            disDokunus = false;
        }, true);
        window.addEventListener('resize', function () { if (window.innerWidth >= 960) kapat(); });
    }

    /* Üst çubuk arka planı ve kaydırma ilerlemesi */
    var ilerleme = document.querySelector('.ilerleme');
    var bekliyor = false;
    var kaydirma = function () {
        bekliyor = false;
        var y = window.scrollY || window.pageYOffset;
        if (ust) ust.classList.toggle('kaydi', y > 12);
        if (ilerleme) {
            var boy = document.documentElement.scrollHeight - window.innerHeight;
            ilerleme.style.setProperty('--ilerleme', boy > 0 ? Math.min(1, y / boy).toFixed(4) : '0');
        }
    };
    window.addEventListener('scroll', function () {
        if (!bekliyor) { bekliyor = true; window.requestAnimationFrame(kaydirma); }
    }, { passive: true });
    kaydirma();

    /* Fareyi izleyen ışık: kartlar ve giriş bölümü */
    if (!azHareket && window.matchMedia('(hover: hover)').matches) {
        var isikla = function (el, hedef) {
            el.addEventListener('pointermove', function (e) {
                var r = el.getBoundingClientRect();
                (hedef || el).style.setProperty('--mx', (e.clientX - r.left) + 'px');
                (hedef || el).style.setProperty('--my', (e.clientY - r.top) + 'px');
            });
        };
        document.querySelectorAll('.isik').forEach(function (el) { isikla(el); });
        var alan = document.querySelector('[data-isik-alani]');
        var takip = alan && alan.querySelector('.isik-takip');
        if (alan && takip) isikla(alan, takip);
    }

    /* Terminal: komutları yazıyormuş gibi göster */
    var terminal = document.querySelector('[data-terminal]');
    if (terminal && !azHareket) {
        var satirlar = Array.prototype.slice.call(terminal.querySelectorAll('.t-satir'));
        var bekle = function (ms) { return new Promise(function (r) { setTimeout(r, ms); }); };
        var yaz = function (el) {
            var metin = el.textContent;
            el.textContent = '';
            var i = 0;
            return new Promise(function (bitti) {
                (function adim() {
                    i++;
                    el.textContent = metin.slice(0, i);
                    if (i < metin.length) setTimeout(adim, 28 + Math.random() * 45);
                    else bitti();
                })();
            });
        };
        var oynat = async function () {
            terminal.classList.add('oynuyor');
            await bekle(350);
            for (var k = 0; k < satirlar.length; k++) {
                var satir = satirlar[k];
                var yazilacak = satir.querySelector('[data-yaz]');
                satir.classList.add('acik');
                if (yazilacak) {
                    await yaz(yazilacak);
                    await bekle(380);
                } else {
                    await bekle(k === satirlar.length - 1 ? 250 : 110);
                }
            }
            terminal.classList.remove('oynuyor');
        };
        if ('IntersectionObserver' in window) {
            var izle = new IntersectionObserver(function (g) {
                if (g[0].isIntersecting) { izle.disconnect(); oynat(); }
            }, { threshold: 0.3 });
            izle.observe(terminal);
        } else {
            oynat();
        }
    }

    /* Kaydırınca beliren öğeler */
    var ogeler = document.querySelectorAll('[data-gorun]');
    if (azHareket || !('IntersectionObserver' in window)) {
        ogeler.forEach(function (o) { o.classList.add('gorundu'); });
        return;
    }
    var gozcu = new IntersectionObserver(function (girdiler) {
        girdiler.forEach(function (g) {
            if (g.isIntersecting) {
                g.target.classList.add('gorundu');
                gozcu.unobserve(g.target);
            }
        });
    }, { rootMargin: '0px 0px -8% 0px', threshold: 0.08 });
    ogeler.forEach(function (o, i) {
        o.style.setProperty('--gecikme', (i % 4) * 90 + 'ms');
        gozcu.observe(o);
    });
})();
