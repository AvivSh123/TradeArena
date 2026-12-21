const form = document.querySelector("[data-authentication-preview]");

form?.addEventListener("submit", (event) => {
    event.preventDefault();
    form.querySelector(".preview-message").hidden = false;
});
