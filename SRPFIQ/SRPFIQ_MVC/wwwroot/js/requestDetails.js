const ChangeStatusRequestForm = document.getElementById("ChangeStatusRequestForm");
const ChangeStatusRequestButton = document.getElementById("ChangeStatusRequestButton");

ChangeStatusRequestButton.addEventListener("click", function () {
    const userConfirmed = ChangeStatusRequestButton.value == "close"
        ? confirm("Souhaitez-vous clôturer cette demande ?")
        : confirm("Souhaitez-vous réouvrir cette demande ?");
    if (userConfirmed) {
        ChangeStatusRequestForm.submit();
    }
});