document.addEventListener("DOMContentLoaded", () => {
    const tables = document.querySelectorAll("table");
    var buttons;
    let maxHeight = 0;

    tables.forEach(table => {
        buttons = table.querySelectorAll("a.btn");
    });
    // Trouve la hauteur max
    buttons.forEach(btn => {
      maxHeight = Math.max(maxHeight, btn.offsetHeight);

    // Applique cette hauteur à tous les boutons de la ligne
    buttons.forEach(btn => {
      btn.style.height = maxHeight + "px";
    });
  });
});
