document.querySelector("form").addEventListener("submit", function (e) {

    const roleSelected = document.querySelector("input[name='Role']:checked");

    if (!roleSelected) {
        e.preventDefault();
        alert("Please select Admin or Employee role");
    }
});
