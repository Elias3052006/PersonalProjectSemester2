// Product photos that fail to load fall back to the "No photo" placeholder.
// Image errors do not bubble, so listen in the capture phase.
document.addEventListener("error", function (event) {
    var img = event.target;
    if (img instanceof HTMLImageElement && img.closest(".part-photo")) {
        img.closest(".part-photo").classList.add("is-missing");
    }
}, true);

// Images that already failed before this script ran (the error event was missed).
document.querySelectorAll(".part-photo img").forEach(function (img) {
    if (img.complete && img.naturalWidth === 0) {
        img.closest(".part-photo").classList.add("is-missing");
    }
});

// Elements with data-autosubmit submit their form when changed (e.g. "Per page").
document.addEventListener("change", function (event) {
    var el = event.target;
    if (el instanceof HTMLElement && el.hasAttribute("data-autosubmit") && el.form) {
        el.form.requestSubmit();
    }
});

// Live photo preview on the "Place advertisement" page.
(function () {
    var input = document.querySelector("[data-photo-source]");
    var preview = document.querySelector("[data-photo-preview]");
    var hint = document.querySelector("[data-photo-hint]");
    if (!input || !preview) return;

    function update() {
        var url = input.value.trim();
        if (!url) {
            preview.hidden = true;
            if (hint) { hint.hidden = false; hint.textContent = "Enter a photo URL below to see a preview."; }
            return;
        }
        preview.src = url;
    }

    preview.addEventListener("load", function () {
        preview.hidden = false;
        if (hint) hint.hidden = true;
    });
    preview.addEventListener("error", function () {
        preview.hidden = true;
        if (hint) { hint.hidden = false; hint.textContent = "This URL does not show a photo."; }
    });

    input.addEventListener("input", update);
    input.addEventListener("change", update);
    update();
})();
