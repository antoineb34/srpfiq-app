


window.addEventListener("DOMContentLoaded", () => {
    const selectLieuAccouchement = document.getElementById("lieuAccouchement");
    const checkedTransfert = document.getElementById("transfert");

    const allaitementNaissance = document.getElementById("allaitementNaissance");
    const allaitementSixSemaines = document.getElementById("allaitementSixSemaines");
    const noteAllaitement = document.getElementById("noteAllaitement");

    const boutonAjoutPreNatal = document.getElementById("boutonAjoutPreNatal");
    const boutonAjoutPostNatal = document.getElementById("boutonAjoutPostNatal");
    // Appel manuel avec un faux event
    gererLieuAccouchement({ target: selectLieuAccouchement });
    gererTransfert({ target: checkedTransfert });
    gererAllaitement({ target: allaitementNaissance });
    gererAllaitement({ target: allaitementSixSemaines });

    // Ajout de l'écouteur pour les changements
    selectLieuAccouchement.addEventListener("change", gererLieuAccouchement);
    transfert.addEventListener("click", gererTransfert);
    allaitementNaissance.addEventListener("click", gererAllaitement);
    allaitementSixSemaines.addEventListener("click", gererAllaitement);

    if (allaitementNaissance.checked || allaitementSixSemaines.checked) {
        const noteAllaitement = document.getElementById("noteAllaitement").classList.add("hidden");
    }
    boutonAjoutPreNatal.addEventListener("click", gererThemesAbordes);
    boutonAjoutPostNatal.addEventListener("click", gererThemesAbordes);

    const rawData = document.getElementById("themesData").dataset.themes;
    const themes = JSON.parse(rawData);

    themes.forEach(theme => {
        const isPrenatal = theme.isPrenatal;
        const select = document.getElementById(isPrenatal ? "selectPreNatal" : "selectPostNatal");
        const container = document.getElementById(isPrenatal ? "donneesPreNatal" : "donneesPostNatal");

        ajouterTheme(theme.id, theme.name, isPrenatal, select, container);

        const optionToRemove = Array.from(select.options).find(opt => opt.value === String(theme.id));
        if (optionToRemove) {
            select.remove(optionToRemove.index);
        }

    });
});

function gererLieuAccouchement(e)
{
    const idLieuAccouchement = e.target.value;
    const precisionLieuAccouchement = document.getElementById("precisionLieuAccouchement");

    if (idLieuAccouchement == 7)
    {
        precisionLieuAccouchement.classList.remove("hidden");
    }
    else
    {
        precisionLieuAccouchement.classList.add("hidden");
    }
}

function gererTransfert() {
    const raisonTranfert = document.getElementById("raisonTranfert");

    if (transfert.checked) {
        raisonTranfert.classList.remove("hidden");
    }
    else {
        raisonTranfert.classList.add("hidden");
    }
}

function gererAllaitement(e)
{
    const typeAllaitement = e.target;
    if (typeAllaitement == allaitementNaissance && typeAllaitement.checked)
    {
        noteAllaitement.classList.add("hidden");
        allaitementSixSemaines.checked=false;
    }
    else if (typeAllaitement == allaitementSixSemaines && typeAllaitement.checked)
    {
        noteAllaitement.classList.add("hidden");
        allaitementNaissance.checked=false;
    }
    else {
        noteAllaitement.classList.remove("hidden");
    }
}
function gererThemesAbordes(e) {
    const boutonClique = e.currentTarget.id;
    const isPrenatal = boutonClique === "boutonAjoutPreNatal";

    const select = document.getElementById(isPrenatal ? "selectPreNatal" : "selectPostNatal");
    const container = document.getElementById(isPrenatal ? "donneesPreNatal" : "donneesPostNatal");

    const selectedOption = select.options[select.selectedIndex];
    if (!selectedOption || !selectedOption.value || selectedOption.text.startsWith("--")) return;

    const themeID = selectedOption.value;
    const themeName = selectedOption.text;

    ajouterTheme(themeID, themeName, isPrenatal, select, container);

    boutonAjoutPreNatal.addEventListener("click", gererThemesAbordes);
    boutonAjoutPostNatal.addEventListener("click", gererThemesAbordes);

}

function ajouterTheme(themeID, themeName, isPrenatal, select, container) {
    console.log("ajoutertheme");

    const div = document.createElement("div");
    div.classList.add("row");

    const label = document.createElement("label");
    label.classList.add("col-10", "mb-2", "col-form-label");
    label.textContent = themeName;

    const input = document.createElement("input");
    input.type = "hidden";
    input.name = isPrenatal ? "SelectedPreNatalThemeIDs[]" : "SelectedPostNatalThemeIDs[]";
    input.value = themeID;

    const btnSupprimer = creerBoutonSuppression(themeID, themeName, select, container, div);

    div.appendChild(label);
    div.appendChild(btnSupprimer);
    div.appendChild(input);

    container.appendChild(div);
    select.remove(select.selectedIndex);
}

function creerBoutonSuppression(themeID, themeName, select, container, div) {
    console.log("creerBoutonSuppression");

    const btn = document.createElement("button");
    btn.type = "button";
    btn.classList.add("btn", "btn-outline-danger", "col-2", "mb-2");

    const icon = document.createElement("span");
    icon.classList.add("bi", "bi-trash");
    btn.appendChild(icon);

    btn.addEventListener("click", () => {
        container.removeChild(div);

        const newOption = document.createElement("option");
        newOption.value = themeID;
        newOption.text = themeName;
        select.appendChild(newOption);

        trierOptions(select);
    });

    return btn;
}

function trierOptions(select) {
    console.log("trierOptions");
    const options = Array.from(select.options);
    options.sort((a, b) => a.text.localeCompare(b.text, 'fr', { sensitivity: 'base' }));
    select.innerHTML = "";
    options.forEach(option => select.appendChild(option));
}

//function gererThemesAbordes(e) {

//    const selectPreNatal = document.getElementById("selectPreNatal");
//    const selectPostNatal = document.getElementById("selectPostNatal");
//    const donneesPreNatal = document.getElementById("donneesPreNatal");
//    const donneesPostNatal = document.getElementById("donneesPostNatal");

//    const boutonClique = e.currentTarget.id;
//    const label = document.createElement("label");
//    label.classList.add("col-10", "mb-2", "col-form-label")

//    const input = document.createElement("input");
//    input.type = "hidden";

//    const div = document.createElement("div");
//    div.classList.add("row")

//    const btnSupprimer = document.createElement("button");
//    btnSupprimer.type = "button";
//    const span = document.createElement("span");
//    span.classList.add("bi", "bi-trash");

//    div.appendChild(label);
//    div.appendChild(btnSupprimer);
//    btnSupprimer.appendChild(span);
//    btnSupprimer.classList.add("btn", "btn-outline-danger", "col-2", "mb-2");

//    if (boutonClique === "boutonAjoutPreNatal") {
//        const selectedOption = selectPreNatal.options[selectPreNatal.selectedIndex];


//        if (selectedOption && selectedOption.value) {
//            const themeID = selectedOption.value;
//            const themeName = selectedOption.text;
//            if (themeName.startsWith("--"))
//                return;

//            label.textContent = themeName;

//            input.name = "SelectedPreNatalThemeIDs[]";
//            input.value = themeID;

//            donneesPreNatal.appendChild(div);
//            donneesPreNatal.appendChild(input);
//            selectPreNatal.remove(selectPreNatal.selectedIndex);
//            btnSupprimer.addEventListener("click", function () {
//                // Supprimer le bloc
//                donneesPreNatal.removeChild(div);

//                // Réinsérer l'option dans le select
//                const newOption = document.createElement("option");
//                newOption.value = themeID;
//                newOption.text = themeName;
//                selectPreNatal.appendChild(newOption);

//                // Trier toutes les options du select
//                const options = Array.from(selectPreNatal.options);

//                options.sort((a, b) => a.text.localeCompare(b.text, 'fr', { sensitivity: 'base' }));

//                // Réinsérer les options triées
//                selectPreNatal.innerHTML = ""; // Vider le select
//                options.forEach(option => selectPreNatal.appendChild(option));
//            });
//        }
//    } else if (boutonClique === "boutonAjoutPostNatal") {
//        const selectedOption = selectPostNatal.options[selectPostNatal.selectedIndex];
//        if (selectedOption && selectedOption.value) {
//            const themeID = selectedOption.value;
//            const themeName = selectedOption.text;
//            if (themeName.startsWith("--"))
//                return;

//            label.textContent = themeName;

//            input.name = "SelectedPostNatalThemeIDs[]";
//            input.value = themeID;

//            donneesPostNatal.appendChild(div);
//            donneesPostNatal.appendChild(input);
//            selectPostNatal.remove(selectPostNatal.selectedIndex);
//            btnSupprimer.addEventListener("click", function () {
//                // Supprimer le bloc
//                donneesPostNatal.removeChild(div);

//                // Réinsérer l'option dans le select
//                const newOption = document.createElement("option");
//                newOption.value = themeID;
//                newOption.text = themeName;
//                selectPostNatal.appendChild(newOption);

//                // Trier toutes les options du select
//                const options = Array.from(selectPostNatal.options);

//                options.sort((a, b) => a.text.localeCompare(b.text, 'fr', { sensitivity: 'base' }));

//                // Réinsérer les options triées
//                selectPostNatal.innerHTML = ""; // Vider le select
//                options.forEach(option => selectPostNatal.appendChild(option));

//            });
//        }
//    }

//}