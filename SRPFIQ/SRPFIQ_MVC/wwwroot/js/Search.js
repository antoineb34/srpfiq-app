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