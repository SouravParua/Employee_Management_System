document.addEventListener("DOMContentLoaded", function () {

    // ===== Letters only fields =====
    const lettersOnlyFields = ["ProductName", "ProductMainCatagory", "ProductSubCatagory", "ProductType"];
    lettersOnlyFields.forEach(id => {
        const input = document.getElementById(id);
        if (input) {
            input.addEventListener("keypress", function (e) {
                const char = String.fromCharCode(e.which);
                if (!/[a-zA-Z\s]/.test(char)) e.preventDefault();
            });
        }
    });

    // ===== Numbers only fields =====
    const numbersOnlyFields = ["ProductPrice", "ProductQuantity"];
    numbersOnlyFields.forEach(id => {
        const input = document.getElementById(id);
        if (input) {
            input.addEventListener("keypress", function (e) {
                const char = String.fromCharCode(e.which);
                if (!/[0-9.]/.test(char)) e.preventDefault();
            });

            // Clean pasted input
            input.addEventListener("input", function () {
                let value = this.value;
                value = value.replace(/[^0-9.]/g, ""); // remove invalid chars
                const parts = value.split(".");
                if (parts.length > 2) { // allow only one decimal
                    value = parts[0] + "." + parts.slice(1).join("");
                }
                this.value = value;
            });
        }
    });

});
function previewProductImage(event) {
    const img = document.getElementById("productImagePreview");

    if (event.target.files && event.target.files[0]) {
        img.src = URL.createObjectURL(event.target.files[0]);
        img.style.display = "block";   // show box
    }
    
   
}
