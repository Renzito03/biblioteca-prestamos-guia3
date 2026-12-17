// Plazos máximos (días) según tipo de lector
const LIMITES = { "Estudiante": 7, "Docente": 15, "Externo": 3 };

const tipo = document.getElementById("TipoLector");
const prestamo = document.getElementById("FechaPrestamo");
const devolucion = document.getElementById("FechaDevolucion");
const ayuda = document.getElementById("ayudaDevolucion");

function iso(d) {
    const z = n => String(n).padStart(2, "0");
    return d.getFullYear() + "-" + z(d.getMonth() + 1) + "-" + z(d.getDate());
}
function sumarDias(texto, dias) {
    const [a, m, d] = texto.split("-").map(Number);
    return new Date(a, m - 1, d + dias);
}

// Propone la fecha de devolución y fija el máximo permitido en el calendario
function proponer() {
    const dias = LIMITES[tipo.value];
    if (!dias || !prestamo.value) { devolucion.removeAttribute("max"); return; }
    const max = iso(sumarDias(prestamo.value, dias));
    devolucion.value = max;
    devolucion.max = max;
    devolucion.min = iso(sumarDias(prestamo.value, 1));
    ayuda.textContent = tipo.value + ": máximo " + dias + " días (hasta el " + max.split("-").reverse().join("/") + ").";
}
tipo.addEventListener("change", proponer);
prestamo.addEventListener("change", proponer);
if (tipo.value && !devolucion.value) proponer();

// Validación de fechas en el navegador (el servidor las valida de nuevo)
document.getElementById("formPrestamo").addEventListener("submit", function (e) {
    const err = document.getElementById("errDevolucion");
    let msg = "";
    const dias = LIMITES[tipo.value];
    if (prestamo.value && devolucion.value) {
        const diff = (new Date(devolucion.value) - new Date(prestamo.value)) / 86400000;
        if (diff <= 0) msg = "La devolución debe ser posterior a la fecha de préstamo.";
        else if (dias && diff > dias) msg = "Un " + tipo.value.toLowerCase() + " puede llevarse el libro máximo " + dias + " días.";
    }
    if (msg) { e.preventDefault(); err.textContent = msg; devolucion.focus(); }
});
