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

    /* Rangkaian per line: pilih line, ukuran formasi, dan gerbong */
    var consist = document.getElementById('clConsist');
    if (consist) {
        var consistTabs = Array.prototype.slice.call(consist.querySelectorAll('[data-consist-target]'));
        var consistPanels = Array.prototype.slice.call(consist.querySelectorAll('[data-consist-panel]'));

        var selectLine = function (lineId) {
            consistTabs.forEach(function (tab) {
                tab.setAttribute('aria-pressed', tab.getAttribute('data-consist-target') === lineId ? 'true' : 'false');
            });
            consistPanels.forEach(function (panel) {
                var active = panel.getAttribute('data-consist-panel') === lineId;
                if (active) {
                    panel.removeAttribute('hidden');
                } else {
                    panel.setAttribute('hidden', '');
                }
            });
        };

        var renderCars = function (panel) {
            var track = panel.querySelector('[data-consist-track]');
            var readout = panel.querySelector('[data-consist-readout]');
            var sizeButton = panel.querySelector('.cl-consist-size[aria-pressed="true"]');
            if (!track || !sizeButton) {
                return;
            }

            var total = parseInt(sizeButton.getAttribute('data-consist-size'), 10);
            var lineName = track.getAttribute('data-line-name') || 'line ini';
            track.innerHTML = '';

            for (var i = 1; i <= total; i++) {
                var isWomen = i === 1 || i === total;
                var item = document.createElement('li');
                item.className = 'cl-consist-car' + (isWomen ? ' is-women' : '');

                var button = document.createElement('button');
                button.type = 'button';
                button.className = 'cl-consist-car-btn';
                button.setAttribute('data-car-number', String(i));
                button.setAttribute('aria-pressed', 'false');
                button.setAttribute('aria-label', 'Gerbong ' + i + ' dari ' + total + (isWomen ? ', khusus wanita' : ', umum'));

                var number = document.createElement('span');
                number.className = 'cl-consist-car-num';
                number.textContent = String(i);

                var tag = document.createElement('span');
                tag.className = 'cl-consist-car-tag';
                tag.textContent = isWomen ? 'Wanita' : 'Umum';

                button.appendChild(number);
                button.appendChild(tag);
                item.appendChild(button);
                track.appendChild(item);
            }

            if (readout) {
                readout.textContent = 'Formasi SF' + total + ' di ' + lineName + ': ' + total + ' gerbong. Gerbong 1 dan ' + total + ' ditandai khusus wanita, klik gerbong untuk detail posisi.';
            }
        };

        consistTabs.forEach(function (tab) {
            tab.addEventListener('click', function () {
                selectLine(tab.getAttribute('data-consist-target'));
            });
        });

        consist.addEventListener('click', function (event) {
            var target = event.target.closest ? event.target.closest('button') : null;
            if (!target || !consist.contains(target)) {
                return;
            }

            var panel = target.closest('[data-consist-panel]');
            if (!panel) {
                return;
            }

            if (target.classList.contains('cl-consist-size')) {
                Array.prototype.forEach.call(panel.querySelectorAll('.cl-consist-size'), function (button) {
                    button.setAttribute('aria-pressed', button === target ? 'true' : 'false');
                });
                renderCars(panel);
                var track = panel.querySelector('[data-consist-track]');
                if (track) {
                    track.scrollLeft = 0;
                }
                return;
            }

            if (!target.classList.contains('cl-consist-car-btn')) {
                return;
            }

            var carButtons = Array.prototype.slice.call(panel.querySelectorAll('.cl-consist-car-btn'));
            carButtons.forEach(function (button) {
                button.setAttribute('aria-pressed', button === target ? 'true' : 'false');
            });

            var total = carButtons.length;
            var carNumber = parseInt(target.getAttribute('data-car-number'), 10);
            var isWomen = target.parentElement.classList.contains('is-women');
            var position = 'tengah rangkaian';
            if (carNumber === 1) {
                position = 'paling depan';
            } else if (carNumber === total) {
                position = 'paling belakang';
            } else if (carNumber <= Math.ceil(total / 2)) {
                position = 'separuh depan';
            } else {
                position = 'separuh belakang';
            }

            var readout = panel.querySelector('[data-consist-readout]');
            if (readout) {
                readout.textContent = 'Gerbong ' + carNumber + ' dari ' + total + ', posisi ' + position + '. ' +
                    (isWomen
                        ? 'Gerbong khusus wanita, berlaku pada jam yang ditetapkan KAI Commuter.'
                        : 'Gerbong umum untuk semua penumpang.');
            }
        });

        document.addEventListener('click', function (event) {
            var jump = event.target.closest ? event.target.closest('[data-consist-jump]') : null;
            if (!jump) {
                return;
            }

            var lineId = jump.getAttribute('data-consist-jump');
            var tab = consistTabs.filter(function (button) {
                return button.getAttribute('data-consist-target') === lineId;
            })[0];
            if (!tab) {
                return;
            }

            selectLine(lineId);
            var section = document.getElementById('rangkaian');
            if (section) {
                section.scrollIntoView({ behavior: reduceMotion ? 'auto' : 'smooth', block: 'start' });
            }
            tab.focus({ preventScroll: true });
        });

        var initialTab = consistTabs.filter(function (tab) {
            return tab.getAttribute('aria-pressed') === 'true';
        })[0] || consistTabs[0];

        if (initialTab) {
            selectLine(initialTab.getAttribute('data-consist-target'));
        }

        consistPanels.forEach(renderCars);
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
