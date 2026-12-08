(function () {
    'use strict';

    var reduceMotion = window.matchMedia
        ? window.matchMedia('(prefers-reduced-motion: reduce)').matches
        : false;

    /* Scroll reveal */
    var revealItems = Array.prototype.slice.call(document.querySelectorAll('.cl-reveal'));
    if (revealItems.length) {
        if (reduceMotion || !('IntersectionObserver' in window)) {
            revealItems.forEach(function (el) {
                el.classList.add('is-in');
            });
        } else {
            document.body.classList.add('cl-reveal-ready');
            revealItems.forEach(function (el) {
                var rect = el.getBoundingClientRect();
                if (rect.top < window.innerHeight * 0.95) {
                    el.classList.add('is-in');
                }
            });
            var observer = new IntersectionObserver(function (entries) {
                entries.forEach(function (entry) {
                    if (entry.isIntersecting) {
                        entry.target.classList.add('is-in');
                        observer.unobserve(entry.target);
                    }
                });
            }, { threshold: 0.12, rootMargin: '0px 0px -40px 0px' });
            revealItems.forEach(function (el) {
                if (!el.classList.contains('is-in')) {
                    observer.observe(el);
                }
            });
        }
    }

    /* Pause and resume the hero animation */
    var hero = document.querySelector('.cl-hero');
    var pauseBtn = document.getElementById('clPause');
    if (hero && pauseBtn) {
        var setPaused = function (paused) {
            hero.classList.toggle('is-paused', paused);
            pauseBtn.classList.toggle('is-paused', paused);
            pauseBtn.setAttribute('aria-pressed', paused ? 'true' : 'false');
            var label = pauseBtn.querySelector('.cl-pause-text');
            if (label) {
                label.textContent = paused ? 'Putar animasi' : 'Jeda animasi';
            }
        };
        pauseBtn.addEventListener('click', function () {
            setPaused(!hero.classList.contains('is-paused'));
        });
        if (reduceMotion) {
            setPaused(true);
            pauseBtn.disabled = true;
        }
    }

    /* Schedule filter with loading, empty, and error states */
    var list = document.getElementById('clList');
    if (!list) {
        return;
    }

    var rows = Array.prototype.slice.call(list.querySelectorAll('.cl-trip'));
    var tabs = Array.prototype.slice.call(document.querySelectorAll('.cl-tab'));
    var input = document.getElementById('clSearch');
    var countEl = document.getElementById('clCount');
    var loadingEl = document.getElementById('clLoading');
    var emptyEl = document.getElementById('clEmpty');
    var errorEl = document.getElementById('clError');

    var activeBlock = 'semua';
    var searchTerm = '';
    var loadingTimer = null;

    function normalise(value) {
        return (value || '').toString().toLowerCase();
    }

    function setVisible(el, visible) {
        if (!el) {
            return;
        }
        if (visible) {
            el.removeAttribute('hidden');
        } else {
            el.setAttribute('hidden', '');
        }
    }

    function applyFilter() {
        try {
            var shown = 0;
            rows.forEach(function (row) {
                var matchBlock = activeBlock === 'semua' || row.getAttribute('data-blok') === activeBlock;
                var matchSearch = !searchTerm || normalise(row.getAttribute('data-nomor')).indexOf(searchTerm) !== -1;
                if (matchBlock && matchSearch) {
                    row.removeAttribute('hidden');
                    shown++;
                } else {
                    row.setAttribute('hidden', '');
                }
            });
            if (countEl) {
                countEl.textContent = 'Menampilkan ' + shown + ' keberangkatan';
            }
            setVisible(emptyEl, shown === 0);
            setVisible(errorEl, false);
            setVisible(loadingEl, false);
            setVisible(list, true);
        } catch (err) {
            setVisible(loadingEl, false);
            setVisible(list, false);
            setVisible(emptyEl, false);
            setVisible(errorEl, true);
        }
    }

    function filterWithLoading() {
        if (loadingTimer) {
            window.clearTimeout(loadingTimer);
        }
        setVisible(errorEl, false);
        setVisible(emptyEl, false);
        setVisible(list, false);
        setVisible(loadingEl, true);
        loadingTimer = window.setTimeout(applyFilter, 180);
    }

    tabs.forEach(function (tab) {
        tab.addEventListener('click', function () {
            if (tab.classList.contains('is-active')) {
                return;
            }
            tabs.forEach(function (other) {
                other.classList.remove('is-active');
                other.setAttribute('aria-pressed', 'false');
            });
            tab.classList.add('is-active');
            tab.setAttribute('aria-pressed', 'true');
            activeBlock = tab.getAttribute('data-blok') || 'semua';
            filterWithLoading();
        });
    });

    if (input) {
        var debounce = null;
        input.addEventListener('input', function () {
            searchTerm = normalise(input.value).trim();
            if (debounce) {
                window.clearTimeout(debounce);
            }
            debounce = window.setTimeout(applyFilter, 120);
        });
    }

    applyFilter();
})();
