// Espera a que el DOM esté cargado
window.addEventListener('DOMContentLoaded', () => {
    const btn = document.getElementById('toggle-theme');

    if (!btn) return;

    // Aplica el tema guardado en localStorage
    if (localStorage.getItem('theme') === 'dark') {
        document.body.classList.add('dark-mode');
    }

    // Alterna modo oscuro
    btn.addEventListener('click', () => {
        document.body.classList.toggle('dark-mode');
        const isDark = document.body.classList.contains('dark-mode');
        localStorage.setItem('theme', isDark ? 'dark' : 'light');
    });

    console.log('Theme.js cargado correctamente');
});


