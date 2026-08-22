document.addEventListener('click', function (event) {
    const toggle = event.target.closest('.navbar-toggler');
    if (!toggle) return;

    const target = document.querySelector(toggle.getAttribute('data-bs-target'));
    if (!target) return;

    target.classList.toggle('show');
    toggle.setAttribute('aria-expanded', target.classList.contains('show'));
});

document.addEventListener('click', function (event) {
    const nav = document.querySelector('#mainNav.show');
    if (!nav || event.target.closest('.navbar-toggler') || event.target.closest('#mainNav')) return;
    nav.classList.remove('show');
    document.querySelector('.navbar-toggler')?.setAttribute('aria-expanded', 'false');
});

// Close the expanded mobile menu after a nav link is chosen. The links live
// inside #mainNav, so the outside-click handler above intentionally skips them.
document.addEventListener('click', function (event) {
    if (!event.target.closest('#mainNav a.nav-link')) return;
    const nav = document.querySelector('#mainNav.show');
    if (!nav) return;
    nav.classList.remove('show');
    document.querySelector('.navbar-toggler')?.setAttribute('aria-expanded', 'false');
});
