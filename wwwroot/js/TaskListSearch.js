document.addEventListener("DOMContentLoaded", function () {
    const searchInput = document.getElementById("taskSearchInput");
    const tableRows = document.querySelectorAll("table tbody tr");

    searchInput.addEventListener("input", function () {
        const filter = searchInput.value.toLowerCase().trim();

        tableRows.forEach(row => {
            const cells = row.querySelectorAll("td");
            let matched = false;

            // check all columns except last one (Action)
            for (let i = 0; i < cells.length - 1; i++) {
                if (cells[i].innerText.toLowerCase().includes(filter)) {
                    matched = true;
                    break;
                }
            }

            // show row if matched or if search box is empty
            row.style.display = matched || filter === "" ? "" : "none";
        });
    });
});