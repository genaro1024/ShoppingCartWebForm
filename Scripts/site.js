(function () {
    var form = document.querySelector("form");

    if (!form) {
        return;
    }

    function isTrackedField(element) {
        return element && element.matches && element.matches("input[required], textarea[required]");
    }

    function syncAriaInvalid(element) {
        if (!element.checkValidity()) {
            element.setAttribute("aria-invalid", "true");
            return;
        }

        element.removeAttribute("aria-invalid");
    }

    form.addEventListener("blur", function (event) {
        if (isTrackedField(event.target)) {
            syncAriaInvalid(event.target);
        }
    }, true);

    form.addEventListener("input", function (event) {
        if (isTrackedField(event.target) && event.target.checkValidity()) {
            event.target.removeAttribute("aria-invalid");
        }
    });

    form.addEventListener("submit", function () {
        var fields = form.querySelectorAll("input[required], textarea[required]");

        fields.forEach(function (field) {
            syncAriaInvalid(field);
        });
    });
})();
