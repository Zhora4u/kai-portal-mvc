(function () {
    'use strict';

    var STORAGE_KEY = 'kai.commuter.alarms.v2';
    var triggerMinutes = 2;
    var listEl = document.getElementById('clAlarmList');
    var countdownEl = document.getElementById('lastTrainCountdown');
    var statusEl = document.getElementById('lastTrainStatus');
    var toastEl = document.getElementById('clToast');
    var audioContext = null;
    var alarms = load();

    function load() {
        try {
            var raw = localStorage.getItem(STORAGE_KEY);
            if (!raw) return [];
            var parsed = JSON.parse(raw);
            return Array.isArray(parsed) ? parsed : [];
        } catch (error) {
            return [];
        }
    }

    function save() {
        try {
            localStorage.setItem(STORAGE_KEY, JSON.stringify(alarms));
        } catch (error) {
            showToast('Penyimpanan browser penuh. Alarm hanya aktif sampai halaman ditutup.');
        }
    }

    function parseClock(value) {
        var match = /^(\d{2}):(\d{2})$/.exec(String(value || ''));
        if (!match) return null;
        var hours = parseInt(match[1], 10);
        var minutes = parseInt(match[2], 10);
        if (hours < 0 || hours > 23 || minutes < 0 || minutes > 59) return null;
        return (hours * 60) + minutes;
    }

    function getJourneyDate(departure, arrival) {
        var dep = parseClock(departure);
        var arr = parseClock(arrival);
        if (dep === null || arr === null) return null;
        var now = new Date();
        var today = new Date(now.getFullYear(), now.getMonth(), now.getDate());
        var depDate = new Date(today.getTime() + (dep * 60000));
        var arrDate = new Date(today.getTime() + (arr * 60000));
        if (arr < dep) {
            arrDate.setDate(arrDate.getDate() + 1);
        }
        if (now > arrDate) {
            depDate.setDate(depDate.getDate() + 1);
            arrDate.setDate(arrDate.getDate() + 1);
        }
        return { departure: depDate, arrival: arrDate };
    }

    function getAlarmAt(alarm) {
        var journey = getJourneyDate(alarm.departure, alarm.arrival);
        if (!journey) return null;
        var at = new Date(journey.arrival.getTime() - (triggerMinutes * 60000));
        return at;
    }

    function formatRemaining(ms) {
        if (ms <= 0) return 'Waktu tiba';
        var totalSeconds = Math.floor(ms / 1000);
        var days = Math.floor(totalSeconds / 86400);
        var hours = Math.floor((totalSeconds % 86400) / 3600);
        var minutes = Math.floor((totalSeconds % 3600) / 60);
        var seconds = totalSeconds % 60;
        if (days > 0) return days + ' hari ' + hours + ' j';
        if (hours > 0) return hours + ' j ' + minutes + ' mnt';
        if (minutes > 0) return minutes + ' mnt ' + seconds + ' dtk';
        return seconds + ' dtk';
    }

    function showToast(message) {
        if (!toastEl) return;
        toastEl.textContent = message;
        toastEl.hidden = false;
        window.setTimeout(function () {
            toastEl.hidden = true;
        }, 4200);
    }

    function escapeHtml(value) {
        return String(value || '').replace(/[&<>'"]/g, function (character) {
            return { '&': '&amp;', '<': '&lt;', '>': '&gt;', "'": '&#39;', '"': '&quot;' }[character];
        });
    }

    function renderAlarms() {
        if (!listEl) return;
        var active = alarms.filter(function (alarm) {
            return !alarm.firedAt;
        });

        if (active.length === 0) {
            listEl.innerHTML = '<p class="cl-empty">Belum ada alarm. Pilih perjalanan di atas, lalu tekan Pasang alarm turun.</p>';
            return;
        }

        listEl.innerHTML = active.map(function (alarm) {
            var at = getAlarmAt(alarm);
            var iso = at ? at.toISOString() : '';
            return '' +
                '<article class="cl-alarm-item" data-alarm-id="' + escapeHtml(alarm.id) + '">' +
                '<div class="cl-alarm-item-main">' +
                '<p class="cl-alarm-item-kicker">KA ' + escapeHtml(alarm.train) + ' · ' + escapeHtml(alarm.line || '') + '</p>' +
                '<h3>' + escapeHtml(alarm.origin) + ' ke ' + escapeHtml(alarm.destination) + '</h3>' +
                '<p class="cl-alarm-item-meta">Turun ' + escapeHtml(alarm.previousStation) + ' pukul ' + escapeHtml(alarm.previousTime) + ', alarm ' + escapeHtml(alarm.arrival) + ' dikurangi ' + triggerMinutes + ' menit.</p>' +
                '<p class="cl-alarm-countdown" data-alarm-countdown="' + escapeHtml(alarm.id) + '" data-alarm-iso="' + escapeHtml(iso) + '">Menghitung...</p>' +
                '</div>' +
                '<div class="cl-alarm-item-actions">' +
                '<button type="button" class="cl-btn cl-btn-ghost cl-btn-small cl-alarm-remove" data-alarm-id="' + escapeHtml(alarm.id) + '">Hapus</button>' +
                '</div>' +
                '</article>';
        }).join('');
    }

    function ensureAudio() {
        if (audioContext) return audioContext;
        var AudioCtx = window.AudioContext || window.webkitAudioContext;
        if (!AudioCtx) return null;
        audioContext = new AudioCtx();
        return audioContext;
    }

    function playBeep() {
        var ctx = ensureAudio();
        if (!ctx) return;
        if (ctx.state === 'suspended') {
            ctx.resume().catch(function () {});
        }
        var start = ctx.currentTime;
        [0, 0.28, 0.56].forEach(function (offset) {
            var oscillator = ctx.createOscillator();
            var gain = ctx.createGain();
            oscillator.type = 'sine';
            oscillator.frequency.value = 880;
            gain.gain.setValueAtTime(0.0001, start + offset);
            gain.gain.exponentialRampToValueAtTime(0.16, start + offset + 0.02);
            gain.gain.exponentialRampToValueAtTime(0.0001, start + offset + 0.2);
            oscillator.connect(gain);
            gain.connect(ctx.destination);
            oscillator.start(start + offset);
            oscillator.stop(start + offset + 0.22);
        });
    }

    function notify(title, message) {
        if ('Notification' in window && Notification.permission === 'granted') {
            try {
                new Notification(title, { body: message });
            } catch (error) {
                showToast(message);
            }
        } else {
            showToast(message);
        }
        if ('vibrate' in navigator) {
            navigator.vibrate([220, 90, 220, 90, 420]);
        }
        playBeep();
    }

    function requestNotificationPermission() {
        if ('Notification' in window && Notification.permission === 'default') {
            Notification.requestPermission().catch(function () {});
        }
    }

    function addAlarm(button) {
        ensureAudio();
        requestNotificationPermission();

        var train = button.dataset.train || '';
        var tripKey = button.dataset.tripKey || '';
        var duplicate = alarms.some(function (alarm) {
            return alarm.tripKey === tripKey && !alarm.firedAt;
        });
        if (duplicate) {
            showToast('Alarm untuk KA ' + train + ' sudah aktif.');
            return;
        }

        alarms.push({
            id: String(Date.now()) + '-' + Math.random().toString(36).slice(2, 8),
            tripKey: tripKey,
            train: train,
            line: button.dataset.line || '',
            origin: button.dataset.origin || '',
            destination: button.dataset.destination || '',
            arrival: button.dataset.arrival || '',
            previousStation: button.dataset.previousStation || 'stasiun sebelum tujuan',
            previousTime: button.dataset.previousTime || '-',
            createdAt: new Date().toISOString(),
            firedAt: null
        });

        save();
        renderAlarms();
        showToast('Alarm KA ' + train + ' tersimpan di browser ini.');
        button.textContent = 'Alarm terpasang';
        button.disabled = true;
    }

    function removeAlarm(id) {
        alarms = alarms.filter(function (alarm) {
            return alarm.id !== id;
        });
        save();
        renderAlarms();
        showToast('Alarm dihapus.');
    }

    function fireAlarm(alarm) {
        alarm.firedAt = new Date().toISOString();
        save();
        renderAlarms();
        notify('Alarm turun stasiun', 'Siap turun di ' + alarm.destination + '. KA ' + alarm.train + ' akan tiba pukul ' + alarm.arrival + '.');
    }

    function updateAlarms() {
        var now = Date.now();
        alarms.forEach(function (alarm) {
            if (alarm.firedAt) return;
            var at = getAlarmAt(alarm);
            if (!at) return;
            if (now >= at.getTime()) {
                fireAlarm(alarm);
            }
        });

        document.querySelectorAll('[data-alarm-countdown]').forEach(function (el) {
            var alarm = alarms.find(function (item) {
                return item.id === el.dataset.alarmId || item.id === el.dataset.alarmCountdown;
            });
            if (!alarm) return;
            var at = getAlarmAt(alarm);
            if (!at) {
                el.textContent = 'Waktu tidak tersedia';
                return;
            }
            el.textContent = 'Alarm dalam ' + formatRemaining(at.getTime() - now);
        });
    }

    function updateLastTrain() {
        if (!countdownEl) return;
        var card = document.getElementById('lastTrainCard');
        if (!card) {
            countdownEl.textContent = 'Tidak ada jadwal';
            return;
        }

        var iso = card.dataset.deadlineIso;
        if (!iso) {
            countdownEl.textContent = 'Waktu tidak tersedia';
            return;
        }

        var at = new Date(iso).getTime();
        var remaining = at - Date.now();
        countdownEl.textContent = formatRemaining(remaining);
        if (statusEl) {
            if (remaining > 0) {
                statusEl.textContent = 'Tiba di peron sebelum batas tersebut.';
            } else if (remaining > -60 * 60000) {
                statusEl.textContent = 'Batas peron sudah terlewat. Cek jadwal terbaru.';
                countdownEl.textContent = 'Terlewat';
            } else {
                statusEl.textContent = 'Pilih jadwal berikutnya atau segarkan halaman.';
                countdownEl.textContent = 'Terakhir malam ini selesai';
            }
        }
    }

    document.addEventListener('click', function (event) {
        var alarmButton = event.target.closest('.cl-alarm-set');
        if (alarmButton) {
            addAlarm(alarmButton);
            return;
        }

        var removeButton = event.target.closest('.cl-alarm-remove');
        if (removeButton) {
            removeAlarm(removeButton.dataset.alarmId);
            return;
        }

        if (event.target.closest('#clTestAlarm')) {
            ensureAudio();
            notify('Uji alarm', 'Suara, notifikasi, dan getar sudah diuji.');
            return;
        }

        if (event.target.closest('#clClearAlarms')) {
            alarms = [];
            save();
            renderAlarms();
            showToast('Semua alarm dihapus.');
        }
    });

    renderAlarms();
    updateAlarms();
    updateLastTrain();
    window.setInterval(function () {
        updateAlarms();
        updateLastTrain();
    }, 1000);
})();
