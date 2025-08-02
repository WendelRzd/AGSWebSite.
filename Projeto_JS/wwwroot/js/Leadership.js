document.addEventListener("DOMContentLoaded", function () {
    console.log("Leadership.js carregado");

    document.addEventListener("click", function (event) {
        const target = event.target;

        if (target.matches('button[data-prev], button[data-next]')) {
            console.log("Botão clicado!", target);

            const currentModalId = target.getAttribute('data-current');
            const prevModalId = target.getAttribute('data-prev');
            const nextModalId = target.getAttribute('data-next');

            const currentModalEl = document.querySelector(currentModalId);
            const currentModal = bootstrap.Modal.getInstance(currentModalEl);

            if (currentModal) {
                currentModal.hide();
            } else {
                console.error("Modal atual não encontrado:", currentModalId);
                return;
            }

            setTimeout(() => {
                let targetModalId = prevModalId || nextModalId;
                const targetModalEl = document.querySelector(targetModalId);

                if (targetModalEl) {
                    const targetModal = bootstrap.Modal.getOrCreateInstance(targetModalEl);
                    targetModal.show();
                } else {
                    console.error("Modal de destino não encontrado:", targetModalId);
                }
            }, 300);
        }
    });
});
