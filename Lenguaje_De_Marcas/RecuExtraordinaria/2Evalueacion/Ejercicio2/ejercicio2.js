window.onload = function () {
    // Asignar evento al botón "Cambiar"
    document.getElementById("botonTexto").addEventListener("click", cambiaTamanoTexto);

    // Asignar eventos a los botones de color
    document.getElementById("botonColor1").addEventListener("click", color1);
    document.getElementById("botonColor2").addEventListener("click", color2);
    document.getElementById("botonColor3").addEventListener("click", color3);
    document.getElementById("botonColor4").addEventListener("click", color4);
    document.getElementById("botonColor5").addEventListener("click", color5);
    document.getElementById("botonColor6").addEventListener("click", color6);
    document.getElementById("botonColor7").addEventListener("click", color7);
    document.getElementById("botonColor8").addEventListener("click", color8);
    document.getElementById("botonColor9").addEventListener("click", color9);
};

function cambiaTamanoTexto() {
    let tamano = parseInt(document.getElementById("tamanoTexto").value);
    if (isNaN(tamano)) {
        alert("Introduce un número válido.");
        return;
    }
    if (tamano < 6 || tamano > 100) {
        alert("El tamaño debe estar entre 6 y 100 píxeles.");
        return;
    }

    let tabla = document.getElementById("laTabla");
    tabla.style.fontSize = tamano + "px";
}

function colorFila(fila, color) {
    for (let i = 0; i < fila.cells.length; i++) {
        fila.cells[i].style.backgroundColor = color;
    }
}

function color1() {
    let color = window.getComputedStyle(document.getElementById("botonColor1")).backgroundColor;
    aplicarColorEncabezado(color);
}

function color2() {
    let color = window.getComputedStyle(document.getElementById("botonColor2")).backgroundColor;
    aplicarColorEncabezado(color);
}

function color3() {
    let color = window.getComputedStyle(document.getElementById("botonColor3")).backgroundColor;
    aplicarColorEncabezado(color);
}

function color4() {
    let color = window.getComputedStyle(document.getElementById("botonColor4")).backgroundColor;
    aplicarColorEncabezado(color);
}

function color5() {
    let color = window.getComputedStyle(document.getElementById("botonColor5")).backgroundColor;
    aplicarColorEncabezado(color);
}

function color6() {
    let color = window.getComputedStyle(document.getElementById("botonColor6")).backgroundColor;
    aplicarColorEncabezado(color);
}

function color7() {
    let color = window.getComputedStyle(document.getElementById("botonColor7")).backgroundColor;
    aplicarColorEncabezado(color);
}

function color8() {
    let color = window.getComputedStyle(document.getElementById("botonColor8")).backgroundColor;
    aplicarColorEncabezado(color);
}

function color9() {
    let color = window.getComputedStyle(document.getElementById("botonColor9")).backgroundColor;
    aplicarColorEncabezado(color);
}

function aplicarColorEncabezado(color) {
    let encabezado = document.getElementById("laTabla").rows[0]; // primera fila (cabecera)
    colorFila(encabezado, color);
}

