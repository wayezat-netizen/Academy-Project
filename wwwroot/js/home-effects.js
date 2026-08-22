window.smoothScrollToId = function (id) {
    try {
        const run = () => {
            const el = document.getElementById(id);
            if (el) el.scrollIntoView({ behavior: 'smooth', block: 'start' });
        };
        // let Blazor finish rendering the target first
        setTimeout(run, 80);
    } catch (e) { console.error(e); }
};

window.startCounters = function () {
    try {
        document.querySelectorAll('.stat-num').forEach(el => {
            const target = parseInt(el.dataset.target || '0', 10) || 0;
            const suffix = el.dataset.suffix || '';
            const duration = 2000, startTime = performance.now();
            function tick(now) {
                const progress = Math.min((now - startTime) / duration, 1);
                el.textContent = Math.floor(progress * target).toLocaleString() + suffix;
                if (progress < 1) requestAnimationFrame(tick);
            }
            requestAnimationFrame(tick);
        });
    } catch (e) { console.error(e); }
};

window.initFadeObserver = function () {
    try {
        const obs = new IntersectionObserver(entries => {
            entries.forEach(e => { if (e.isIntersecting) e.target.classList.add('visible'); });
        }, { threshold: 0.1 });
        document.querySelectorAll('.fade-in').forEach(el => obs.observe(el));
    } catch (e) { console.error(e); }
};

window.initNetwork = function () {
    try {
        const canvas = document.getElementById('networkCanvas');
        if (!canvas) return;
        const ctx = canvas.getContext('2d');
        let W, H;
        function resize() {
            W = canvas.parentElement.offsetWidth;
            H = canvas.parentElement.offsetHeight;
            canvas.width = W; canvas.height = H;
        }
        resize();
        window.addEventListener('resize', resize);

        const NODES = 60;
        const CONNECT_DIST = 150;
        const nodes = [];
        for (let i = 0; i < NODES; i++) {
            nodes.push({
                x: Math.random() * W,
                y: Math.random() * H,
                vx: (Math.random() - 0.5) * 0.4,
                vy: (Math.random() - 0.5) * 0.4,
                r: Math.random() * 2 + 1,
                pulse: Math.random() * Math.PI * 2
            });
        }

        function draw(time) {
            ctx.clearRect(0, 0, W, H);

            for (const n of nodes) {
                n.x += n.vx;
                n.y += n.vy;
                if (n.x < 0 || n.x > W) n.vx *= -1;
                if (n.y < 0 || n.y > H) n.vy *= -1;
                n.pulse += 0.02;
            }

            for (let i = 0; i < nodes.length; i++) {
                for (let j = i + 1; j < nodes.length; j++) {
                    const dx = nodes[i].x - nodes[j].x;
                    const dy = nodes[i].y - nodes[j].y;
                    const dist = Math.sqrt(dx * dx + dy * dy);
                    if (dist < CONNECT_DIST) {
                        const alpha = (1 - dist / CONNECT_DIST) * 0.15;
                        ctx.beginPath();
                        ctx.moveTo(nodes[i].x, nodes[i].y);
                        ctx.lineTo(nodes[j].x, nodes[j].y);
                        ctx.strokeStyle = `rgba(125,211,252,${alpha * 1.9})`;
                        ctx.lineWidth = 0.6;
                        ctx.stroke();
                    }
                }
            }

            for (const n of nodes) {
                const glow = 0.3 + 0.3 * Math.sin(n.pulse);
                ctx.beginPath();
                ctx.arc(n.x, n.y, n.r, 0, Math.PI * 2);
                ctx.fillStyle = `rgba(255,255,255,${glow * 0.9})`;
                ctx.fill();

                ctx.beginPath();
                ctx.arc(n.x, n.y, n.r * 3, 0, Math.PI * 2);
                const g = ctx.createRadialGradient(n.x, n.y, 0, n.x, n.y, n.r * 3);
                g.addColorStop(0, `rgba(0,184,204,${glow * 0.24})`);
                g.addColorStop(1, 'transparent');
                ctx.fillStyle = g;
                ctx.fill();
            }

            requestAnimationFrame(draw);
        }
        requestAnimationFrame(draw);
    } catch (e) { console.error(e); }
};

/* ================================================================
   Home presentation enhancements
   - Scroll-reveal (fade/slide-up as sections enter viewport)
   - Nav scroll state (transparent over hero -> solid on scroll)
   - JS-driven testimonial marquee (seamless loop, hover pause,
     pointer/touch drag override) — no external dependency
   ================================================================ */
(function () {
    var reduceMotion = window.matchMedia
        ? window.matchMedia('(prefers-reduced-motion: reduce)').matches
        : false;

    // Mark that JS is active so reveal-hiding only applies when we can un-hide.
    document.documentElement.classList.add('zz-js');

    /* ---- Scroll reveal ----
       Scroll-position based (not IntersectionObserver): reveals every
       element scrolled into view, with no threshold edge-cases that could
       leave tall sections stuck invisible. */
    function revealInView() {
        var els = document.querySelectorAll('.reveal:not(.is-revealed)');
        if (!els.length) return;
        if (reduceMotion) {
            els.forEach(function (el) { el.classList.add('is-revealed'); });
            return;
        }
        var trigger = window.innerHeight * 0.92;
        els.forEach(function (el) {
            if (el.getBoundingClientRect().top < trigger) {
                el.classList.add('is-revealed');
            }
        });
    }

    /* ---- Nav scroll state ---- */
    function updateNav() {
        var nav = document.querySelector('.site-nav');
        if (!nav) return;
        nav.classList.toggle('is-scrolled', window.scrollY > 60);
    }

    /* ---- Marquee ---- */
    function wireMarquees() {
        document.querySelectorAll('[data-marquee]:not([data-marquee-ready])').forEach(setupMarquee);
    }
    function setupMarquee(root) {
        var track = root.querySelector('.zz-marquee-track');
        if (!track) return;
        root.dataset.marqueeReady = 'true';

        var speed = parseFloat(root.dataset.speed) || 0.45; // px per frame
        var offset = 0, half = 0;
        var paused = false, dragging = false, lastX = 0, moved = 0;

        function measure() { half = track.scrollWidth / 2; }
        measure();
        window.addEventListener('resize', measure);

        function normalize() {
            if (half <= 0) return;
            if (-offset >= half) offset += half;
            else if (offset > 0) offset -= half;
        }

        function frame() {
            if (!paused && !dragging && !reduceMotion) {
                offset -= speed;
                normalize();
                track.style.transform = 'translateX(' + offset + 'px)';
            }
            requestAnimationFrame(frame);
        }
        requestAnimationFrame(frame);

        root.addEventListener('mouseenter', function () { paused = true; });
        root.addEventListener('mouseleave', function () { if (!dragging) paused = false; });

        root.addEventListener('pointerdown', function (e) {
            dragging = true; lastX = e.clientX; moved = 0;
            root.classList.add('is-grabbing');
        });
        window.addEventListener('pointermove', function (e) {
            if (!dragging) return;
            var dx = e.clientX - lastX;
            lastX = e.clientX;
            moved += Math.abs(dx);
            offset += dx;
            normalize();
            track.style.transform = 'translateX(' + offset + 'px)';
        });
        window.addEventListener('pointerup', function () {
            if (!dragging) return;
            dragging = false;
            paused = false;
            root.classList.remove('is-grabbing');
        });
    }

    function boot() {
        revealInView();
        wireMarquees();
        updateNav();
    }

    function onScroll() {
        updateNav();
        revealInView();
    }
    window.addEventListener('scroll', onScroll, { passive: true });
    window.addEventListener('resize', revealInView, { passive: true });
    window.addEventListener('load', boot);

    // This script is loaded in <head>, so document.body may not exist yet.
    // Defer the MutationObserver (which re-wires content Blazor renders
    // asynchronously over the circuit) until the body is available.
    function startObserving() {
        if (!document.body) return;
        if ('MutationObserver' in window) {
            new MutationObserver(boot).observe(document.body, { childList: true, subtree: true });
        }
        boot();
        // A few retries cover the gap before the interactive circuit renders.
        setTimeout(boot, 300);
        setTimeout(boot, 1000);
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', startObserving);
    } else {
        startObserving();
    }
})();

window.initGlobe = function () {
    try {
        const canvas = document.getElementById('globeCanvas');
        if (!canvas) return;
        const ctx = canvas.getContext('2d');
        const W = canvas.width, H = canvas.height;
        const cx = W / 2, cy = H / 2, R = W * 0.46;
        let rotation = 0;

        function genRegion(latC, lonC, latS, lonS, count) {
            const pts = [];
            for (let i = 0; i < count; i++)
                pts.push({ lat: (latC + (Math.random() - 0.5) * latS) * Math.PI / 180, lon: (lonC + (Math.random() - 0.5) * lonS) * Math.PI / 180 });
            return pts;
        }

        const dots = [
            ...genRegion(45, -100, 28, 55, 180), ...genRegion(52, 15, 14, 20, 80),
            ...genRegion(45, 90, 30, 60, 300), ...genRegion(5, 22, 30, 35, 200),
            ...genRegion(-15, -58, 28, 30, 120), ...genRegion(-25, 135, 14, 14, 60),
        ];

        const cities = [
            { lat: 51.5, lon: -0.1 }, { lat: 40.7, lon: -74 }, { lat: 25.2, lon: 55.3 },
            { lat: 1.3, lon: 103.8 }, { lat: 35.7, lon: 139.7 }, { lat: -33.9, lon: 18.4 },
            { lat: 48.9, lon: 2.3 }, { lat: 55.75, lon: 37.6 }, { lat: 30, lon: 31.2 },
        ];

        function project(lat, lon, rot) {
            const alon = lon + rot;
            const x = R * Math.cos(lat) * Math.sin(alon);
            const y = R * Math.sin(lat);
            const z = R * Math.cos(lat) * Math.cos(alon);
            return { x: cx + x, y: cy - y, z, vis: z > 0 };
        }

        const FORM = 1400; let t0 = null;
        function easeOut(t) { return 1 - Math.pow(1 - t, 3); }
        function easeBack(t) { const c = 2.70158; return 1 + (c + 1) * Math.pow(t - 1, 3) + c * Math.pow(t - 1, 2); }

        function draw(ts) {
            if (!t0) t0 = ts;
            const el = ts - t0, t = Math.min(el / FORM, 1);
            const scale = t < 1 ? 0.4 + 0.6 * easeBack(t) : 1;
            const alpha = t < 1 ? easeOut(Math.min(t * 1.5, 1)) : 1;
            const speed = 0.07 * (1 - easeOut(t)) + 0.004 * easeOut(t);
            rotation += speed;

            ctx.clearRect(0, 0, W, H);
            ctx.save();
            ctx.globalAlpha = alpha;
            ctx.translate(cx, cy); ctx.scale(scale, scale); ctx.translate(-cx, -cy);

            const grad = ctx.createRadialGradient(cx - R * 0.3, cy - R * 0.3, R * 0.05, cx, cy, R);
            grad.addColorStop(0, '#20D7EE'); grad.addColorStop(0.46, '#1060FF'); grad.addColorStop(1, '#07152C');
            ctx.beginPath(); ctx.arc(cx, cy, R, 0, Math.PI * 2); ctx.fillStyle = grad; ctx.fill();

            ctx.strokeStyle = 'rgba(255,255,255,0.08)'; ctx.lineWidth = 0.6;
            for (let lat = -75; lat <= 75; lat += 30) {
                const lr = lat * Math.PI / 180, yr = R * Math.sin(lr), xr = R * Math.cos(lr);
                ctx.beginPath(); ctx.ellipse(cx, cy - yr, xr, xr * 0.18, 0, 0, Math.PI * 2); ctx.stroke();
            }
            for (let lon = 0; lon < 360; lon += 30) {
                const lr = (lon + rotation * 180 / Math.PI) * Math.PI / 180;
                ctx.beginPath(); let first = true;
                for (let lat = -90; lat <= 90; lat += 5) {
                    const la = lat * Math.PI / 180;
                    const x3 = R * Math.cos(la) * Math.sin(lr), y3 = R * Math.sin(la), z3 = R * Math.cos(la) * Math.cos(lr);
                    if (z3 > 0) { if (first) { ctx.moveTo(cx + x3, cy - y3); first = false; } else ctx.lineTo(cx + x3, cy - y3); } else first = true;
                }
                ctx.stroke();
            }

            const da = Math.min(1, Math.max(0, (alpha - 0.3) / 0.7));
            for (const pt of dots) {
                const p = project(pt.lat, pt.lon, rotation);
                if (!p.vis) continue;
                const b = (0.5 + 0.5 * (p.z / R)) * da;
                ctx.beginPath(); ctx.arc(p.x, p.y, 1.5 + (p.z / R) * 1.2, 0, Math.PI * 2);
                ctx.fillStyle = `rgba(220,245,255,${b})`; ctx.fill();
            }
            for (const c of cities) {
                const p = project(c.lat * Math.PI / 180, c.lon * Math.PI / 180, rotation);
                if (!p.vis || p.z < R * 0.1) continue;
                const i = (p.z / R) * da;
                ctx.beginPath(); ctx.arc(p.x, p.y, 3 * i + 1, 0, Math.PI * 2);
                ctx.fillStyle = `rgba(255,255,255,${0.55 * i + 0.25})`; ctx.fill();
                const g2 = ctx.createRadialGradient(p.x, p.y, 0, p.x, p.y, 9);
                g2.addColorStop(0, `rgba(255,209,0,${0.32 * i})`); g2.addColorStop(1, 'transparent');
                ctx.beginPath(); ctx.arc(p.x, p.y, 9, 0, Math.PI * 2); ctx.fillStyle = g2; ctx.fill();
            }

            const spec = ctx.createRadialGradient(cx - R * 0.35, cy - R * 0.35, R * 0.02, cx - R * 0.25, cy - R * 0.25, R * 0.55);
            spec.addColorStop(0, 'rgba(255,255,255,0.18)'); spec.addColorStop(0.4, 'rgba(255,255,255,0.06)'); spec.addColorStop(1, 'transparent');
            ctx.beginPath(); ctx.arc(cx, cy, R, 0, Math.PI * 2); ctx.fillStyle = spec; ctx.fill();

            const rim = ctx.createRadialGradient(cx, cy, R * 0.88, cx, cy, R * 1.04);
            rim.addColorStop(0, 'transparent'); rim.addColorStop(0.5, 'rgba(0,184,204,0.16)'); rim.addColorStop(1, 'rgba(255,209,0,0.2)');
            ctx.beginPath(); ctx.arc(cx, cy, R * 1.04, 0, Math.PI * 2); ctx.fillStyle = rim; ctx.fill();

            ctx.restore();
            requestAnimationFrame(draw);
        }
        requestAnimationFrame(draw);
    } catch (e) { console.error(e); }
};
