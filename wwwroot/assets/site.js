/* ÇevikPos — ana sayfa davranışı: mobil menü ve kaydırınca belirme. İçerik sunucuda üretilir. */
(function () {
    'use strict';

    /* Mobil menü */
    var ust = document.getElementById('ust');
    var dugme = ust && ust.querySelector('.menu-dugme');
    if (dugme) {
        var kapat = function () {
            ust.classList.remove('menu-acik');
            dugme.setAttribute('aria-expanded', 'false');
            dugme.setAttribute('aria-label', 'Menüyü aç');
        };
        dugme.addEventListener('click', function () {
            var acik = ust.classList.toggle('menu-acik');
            dugme.setAttribute('aria-expanded', acik ? 'true' : 'false');
            dugme.setAttribute('aria-label', acik ? 'Menüyü kapat' : 'Menüyü aç');
        });
        ust.querySelectorAll('.menu a').forEach(function (a) { a.addEventListener('click', kapat); });
        document.addEventListener('keydown', function (e) { if (e.key === 'Escape') kapat(); });
        window.addEventListener('resize', function () { if (window.innerWidth >= 900) kapat(); });
    }

    /* Kaydırınca beliren öğeler */
    var ogeler = document.querySelectorAll('[data-gorun]');
    if (!('IntersectionObserver' in window)) {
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
        o.style.setProperty('--gecikme', (i % 4) * 80 + 'ms');
        gozcu.observe(o);
    });
})();
