function showToast(message, type = "info", duration = 3000) {

    const container = document.getElementById("toast-container");
    if (!container) return;

    const toast = document.createElement("div");
    toast.className = "toast toast-" + type;
    toast.innerText = message;

    container.appendChild(toast);

    setTimeout(() => {
        toast.classList.add("toast-show");
    }, 100);

    setTimeout(() => {
        toast.classList.remove("toast-show");

        setTimeout(() => {
            toast.remove();
        }, 300);

    }, duration);
}

document.addEventListener("DOMContentLoaded", function () {

    const successElement = document.getElementById("toastSuccess");
    const errorElement = document.getElementById("toastError");

    if (successElement) {
        const message = successElement.getAttribute("data-message");
        showToast(message, "success");
    }

    if (errorElement) {
        const message = errorElement.getAttribute("data-message");
        showToast(message, "error");
    }

});