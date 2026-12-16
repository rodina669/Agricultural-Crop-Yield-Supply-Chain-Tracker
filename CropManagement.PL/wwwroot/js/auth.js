/* AgriChain auth pages: theme toggle, password reveal, demo account fill. */
(function () {
    "use strict";

    var KEY = "agrichain-mvc:theme";

    function apply(theme, persist) {
        var dark = theme === "dark";
        document.documentElement.dataset.theme = dark ? "dark" : "light";
        document.documentElement.style.colorScheme = dark ? "dark" : "light";
        var meta = document.querySelector('meta[name="theme-color"]');
        if (meta) meta.content = dark ? "#09130d" : "#06451B";
        document.querySelectorAll(".theme-toggle").forEach(function (b) {
            var label = dark ? "Switch to light mode" : "Switch to dark mode";
            b.setAttribute("aria-label", label);
            b.title = label;
        });
        if (persist) { try { localStorage.setItem(KEY, dark ? "dark" : "light"); } catch (e) { } }
    }

    apply(document.documentElement.dataset.theme || "light", false);

    document.querySelectorAll(".theme-toggle").forEach(function (b) {
        b.addEventListener("click", function () {
            apply(document.documentElement.dataset.theme === "dark" ? "light" : "dark", true);
        });
    });

    document.querySelectorAll(".eye").forEach(function (b) {
        b.addEventListener("click", function () {
            var i = document.getElementById(b.dataset.toggle);
            if (!i) return;
            var show = i.type === "password";
            i.type = show ? "text" : "password";
            b.classList.toggle("on", show);
            b.setAttribute("aria-pressed", show);
        });
    });

    document.querySelectorAll("[data-demo-user]").forEach(function (btn) {
        btn.addEventListener("click", function () {
            var admin = btn.dataset.demoUser === "admin";
            var email = document.getElementById("loginEmail");
            var password = document.getElementById("loginPassword");
            if (email) email.value = btn.dataset.email || (admin ? "admin@agrichain.com" : "employee@agrichain.com");
            if (password) password.value = btn.dataset.pass || (admin ? "Admin@1234" : "Employee@1234");
        });
    });
})();
