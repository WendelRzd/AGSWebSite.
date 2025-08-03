// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

const texto = "Bem-vindo ao Meu Site!";
const titulo = document.getElementById("titulo");

let index = 0;
function digitar() {
    if (index < texto.length) {
        titulo.textContent += texto.charAt(index);
        index++;
        setTimeout(digitar, 100);
    }
}

digitar();
