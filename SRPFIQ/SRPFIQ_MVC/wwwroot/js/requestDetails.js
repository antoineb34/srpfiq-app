const ChangeStatusRequestForm = document.getElementById("ChangeStatusRequestForm");
const ChangeStatusRequestButton = document.getElementById("ChangeStatusRequestButton");

function ouvrirConfirm() {
    return new Promise((resolve) => {
        const modalEl = document.getElementById('confirmModal');
        const modal = new bootstrap.Modal(modalEl);

        // Si l'utilisateur clique sur "Confirmer"
        const confirmBtn = document.getElementById('confirmBtn');
        const onConfirm = () => {
            resolve(true);
            modal.hide();
            cleanup();
        };

        // Si l'utilisateur ferme ou annule
        const onCancel = () => {
            resolve(false);
            cleanup();
        };

        function cleanup() {
            confirmBtn.removeEventListener('click', onConfirm);
            modalEl.removeEventListener('hidden.bs.modal', onCancel);
        }

        confirmBtn.addEventListener('click', onConfirm);
        modalEl.addEventListener('hidden.bs.modal', onCancel);

        modal.show();
    });
}

document.addEventListener("DOMContentLoaded", () => {
    const buttonChangeRequest = document.getElementById("ChangeStatusRequestButton");

    buttonChangeRequest.addEventListener("click", async () => {
        const confirme = await ouvrirConfirm();
        if (confirme) {
            document.getElementById("ChangeStatusRequestForm").submit();
        }
    });
});