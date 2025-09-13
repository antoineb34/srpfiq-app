const selectType = document.getElementById("selectType");
const labelAmount = document.getElementById("labelAmount");

selectType.addEventListener("change", function (e) {
    labelAmount.textContent = e.target.value == 2 ? "Nombre (texto)" : "Durée (min)";
});

window.onload = function () {
    labelAmount.textContent = selectType.value == 2 ? "Nombre (texto)" : "Durée (min)";
}