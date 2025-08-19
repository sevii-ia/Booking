document.querySelectorAll(".toggle-password-icon").forEach(icon => {
    icon.addEventListener("click", () => {
        const targetId = icon.getAttribute("data-target");
        const input = document.getElementById(targetId);

        if (input.type === "password") {
            input.type = "text";
            icon.src = "/images/ui/icons/open-eye.svg";
        } else {
            input.type = "password";
            icon.src = "/images/ui/icons/close-eye.svg";
        }
    });
});
