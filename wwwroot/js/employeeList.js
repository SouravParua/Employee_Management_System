


function openDeleteModal(id) {
    // Set the form action dynamically
    document.getElementById("deleteForm").action = "/EmployeeDetails/Delete/" + id;

    // Open the Bootstrap modal
    var modal = new bootstrap.Modal(document.getElementById('deleteModal'));
    modal.show();
}


document.addEventListener("DOMContentLoaded", () => {

    const searchBox = document.getElementById("searchBox");
    const tableBody = document.getElementById("employeeTableBody");

    //Save default table
    const defaultHtml = tableBody.innerHTML;

    let timer;

    searchBox.addEventListener("input", () => {
        clearTimeout(timer);

        timer = setTimeout(async () => {
            const query = searchBox.value.trim();

            // NORMAL TABLE
            if (query === "") {
                tableBody.innerHTML = defaultHtml;
                return;
            }

            try {
                const response = await fetch(
                    `/EmployeeDetails/Search?query=${encodeURIComponent(query)}`
                );

                tableBody.innerHTML = await response.text();
            }
            catch (err) {
                console.error("Search failed", err);
            }

        }, 300);
    });
});




