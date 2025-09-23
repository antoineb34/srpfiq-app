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

const inputReinitialisation = document.getElementById("inputReinitialisation");
const form = inputReinitialisation.closest("form"); // récupère le formulaire parent

inputReinitialisation.addEventListener("click", function (event) {
    const userConfirmed = confirm("Souhaitez-vous réinitialiser les données du formulaire ?");
    if (!userConfirmed) {
        event.preventDefault(); // empêche l'envoi si l'utilisateur annule
    }
    // sinon, le submit continue normalement
});
