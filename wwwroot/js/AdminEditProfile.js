document.addEventListener("DOMContentLoaded", function () {

    // ===== Letters-only fields =====
    const lettersOnlyFields = ["FullName", "DesignationName"];
    lettersOnlyFields.forEach(id => {
        const input = document.getElementById(id);
        if (input) {
            input.addEventListener("keypress", function (e) {
                const char = String.fromCharCode(e.which);
                if (!/[a-zA-Z\s]/.test(char)) e.preventDefault();
            });
        }
    });

    // ===== Phone number: digits only, 10 digits =====
    const phoneInput = document.getElementById("PhoneNumber");
    if (phoneInput) {
        phoneInput.addEventListener("keypress", function (e) {
            const char = String.fromCharCode(e.which);
            if (!/[0-9]/.test(char)) e.preventDefault();
        });

        phoneInput.addEventListener("input", function () {
            this.value = this.value.replace(/[^0-9]/g, ""); // remove non-digits
            if (this.value.length > 10) this.value = this.value.slice(0, 10); // limit to 10
        });
    }

});
function previewImage(event) {
    const img = document.getElementById("imagePreview");
    img.src = URL.createObjectURL(event.target.files[0]);
}