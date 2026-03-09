function previewImage(event) {
    const img = document.getElementById("imagePreview");
    img.src = URL.createObjectURL(event.target.files[0]);
}
document.addEventListener("DOMContentLoaded", function () {

    const salaryInput = document.getElementById("Salary");

    if (salaryInput) {
        // Allow only digits and one decimal point
        salaryInput.addEventListener("keypress", function (e) {
            const char = String.fromCharCode(e.which);

            // Allow digits
            if (/[0-9]/.test(char)) return;

            // Allow one decimal point if not already present
            if (char === "." && !this.value.includes(".")) return;

            // Block anything else
            e.preventDefault();
        });

        // Optional: remove invalid chars if pasted
        salaryInput.addEventListener("input", function () {
            // Keep only digits and max one decimal
            let value = this.value;
            value = value.replace(/[^0-9.]/g, ""); // remove invalid chars
            const parts = value.split(".");
            if (parts.length > 2) { // more than one decimal
                value = parts[0] + "." + parts.slice(1).join("");
            }
            this.value = value;
        });
    }

});