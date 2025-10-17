const userId = document.getElementById("userId");
const userInput = document.getElementById("userInput");

userInput.addEventListener("change", recupererId)

function recupererId(e)
{
    const value = e.target.value;
    const options = document.querySelectorAll("#userList option");

    let selectedId = "";

    options.forEach(option => {
        if (option.value === value) {
            selectedId = option.dataset.id;
        }
    });

    userId.value = selectedId;
}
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
    const buttonReinitialisation = document.getElementById("buttonReinitialisation");

    buttonReinitialisation.addEventListener("click", async () => {
        const confirme = await ouvrirConfirm();
        if (confirme) {
            const url = buttonReinitialisation.dataset.urlReset;

            const form = document.createElement("form");
            form.method = "post";
            form.action = url;

            // Ajoute le token anti-CSRF si nécessaire
            const token = document.querySelector('input[name="__RequestVerificationToken"]');
            if (token) {
                const csrf = document.createElement("input");
                csrf.type = "hidden";
                csrf.name = "__RequestVerificationToken";
                csrf.value = token.value;
                form.appendChild(csrf);
            }

            document.body.appendChild(form);
            form.submit();
        }
    });
});

