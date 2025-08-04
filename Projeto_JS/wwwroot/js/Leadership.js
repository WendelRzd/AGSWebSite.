document.addEventListener("DOMContentLoaded", function () {
    console.log("Leadership.js carregado");

    // Lógica de navegação entre modais (Próximo / Anterior)
    document.addEventListener("click", function (event) {
        const target = event.target;

        if (target.matches('button[data-prev], button[data-next]')) {
            console.log("Botão clicado!", target);

            const currentModalId = target.getAttribute('data-current');
            const targetModalId = target.getAttribute('data-prev') || target.getAttribute('data-next');

            const currentModalEl = document.querySelector(currentModalId);
            const targetModalEl = document.querySelector(targetModalId);

            const currentModal = bootstrap.Modal.getInstance(currentModalEl);

            if (!currentModal || !targetModalEl) {
                console.error("Modais não encontrados.");
                return;
            }

            currentModal.hide();

            // Espera o fechamento do atual antes de abrir o novo
            currentModalEl.addEventListener('hidden.bs.modal', function openNextModalOnce() {
                // Remove listener após execução (evita múltiplas execuções)
                currentModalEl.removeEventListener('hidden.bs.modal', openNextModalOnce);

                // 🔴 Força remoção de backdrop se ainda estiver presente
                document.querySelectorAll('.modal-backdrop').forEach(b => b.remove());
                document.body.classList.remove('modal-open');
                document.body.style.overflow = 'auto';

                // Agora abre o próximo modal
                const targetModal = bootstrap.Modal.getOrCreateInstance(targetModalEl);
                targetModal.show();
            });
        }
    });

    // Segurança: ao fechar qualquer modal normalmente, limpa backdrop
    document.querySelectorAll('.modal').forEach(modal => {
        modal.addEventListener('hidden.bs.modal', () => {
            document.querySelectorAll('.modal-backdrop').forEach(b => b.remove());
            document.body.classList.remove('modal-open');
            document.body.style.overflow = 'auto';
        });
    });
});
