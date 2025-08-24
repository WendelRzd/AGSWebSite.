// typingEffect.js
function typeWriterEffect(elementId, speed = 350) {
    const textElement = document.getElementById(elementId);
    if (!textElement) return;

    const fullText = textElement.textContent;
    textElement.textContent = "";

    let index = 0;
    function type() {
        if (index < fullText.length) {
            textElement.textContent += fullText.charAt(index);
            index++;
            setTimeout(type, speed);
        }
    }
    type();
}

document.addEventListener("DOMContentLoaded", () => {
    typeWriterEffect('typing-text');
});