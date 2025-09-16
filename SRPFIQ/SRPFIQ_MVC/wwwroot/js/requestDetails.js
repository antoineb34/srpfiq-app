const closeRequestForm = document.getElementById("CloseRequestForm");
const closeRequestButton = document.getElementById("CloseRequestButton");

closeRequestButton.addEventListener("click", function () {
    const userConfirmed = confirm("Souhaitez-vous clôturer cette demande ?");
    if (userConfirmed) {
        closeRequestForm.submit();
    }
});