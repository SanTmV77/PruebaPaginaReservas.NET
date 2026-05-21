document.addEventListener('DOMContentLoaded', () => {
    const camposPassword = document.querySelectorAll('input[type="password"]');

    camposPassword.forEach((campo) => {
        if (campo.dataset.tieneBotonPassword === 'true') {
            return;
        }

        const contenedor = document.createElement('div');
        contenedor.className = 'input-group password-contenedor';

        const boton = document.createElement('button');
        boton.type = 'button';
        boton.className = 'btn btn-outline-secondary password-toggle';
        boton.setAttribute('aria-label', 'Mostrar clave');
        boton.innerHTML = iconoOjo();

        campo.parentNode.insertBefore(contenedor, campo);
        contenedor.appendChild(campo);
        contenedor.appendChild(boton);
        campo.dataset.tieneBotonPassword = 'true';

        boton.addEventListener('click', () => {
            const mostrar = campo.type === 'password';

            campo.type = mostrar ? 'text' : 'password';
            boton.setAttribute('aria-label', mostrar ? 'Ocultar clave' : 'Mostrar clave');
            boton.innerHTML = mostrar ? iconoOjoCerrado() : iconoOjo();
            campo.focus();
        });
    });
});

function iconoOjo() {
    return `
        <svg class="password-toggle-icon" viewBox="0 0 24 24" aria-hidden="true">
            <path d="M2 12s3.6-6 10-6 10 6 10 6-3.6 6-10 6S2 12 2 12Z"></path>
            <circle cx="12" cy="12" r="3"></circle>
        </svg>`;
}

function iconoOjoCerrado() {
    return `
        <svg class="password-toggle-icon" viewBox="0 0 24 24" aria-hidden="true">
            <path d="M3 3l18 18"></path>
            <path d="M10.6 10.6A3 3 0 0 0 12 15a3 3 0 0 0 2.4-4.8"></path>
            <path d="M9.9 5.3A10.6 10.6 0 0 1 12 5c6.4 0 10 7 10 7a16 16 0 0 1-3 3.7"></path>
            <path d="M6.6 6.7A16.2 16.2 0 0 0 2 12s3.6 7 10 7a9.8 9.8 0 0 0 4.1-.9"></path>
        </svg>`;
}
