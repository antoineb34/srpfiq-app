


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