/* Location picker (Leaflet + OpenStreetMap).
   Works on normal pages AND inside the page-modals (ui.js injects HTML, so inline <script> tags would not run).
   Markup: <div data-map-picker> ... .mp-map, .mp-coords, .mp-clear ... </div> next to inputs named Latitude / Longitude. */
(function () {
    function init(root) {
        (root || document).querySelectorAll("[data-map-picker]").forEach(function (box) {
            if (box.dataset.ready === "1") return;
            box.dataset.ready = "1";

            var mapEl = box.querySelector(".mp-map");
            var label = box.querySelector(".mp-coords");
            var form = box.closest("form") || document;
            var latInput = form.querySelector('input[name="Latitude"]');
            var lngInput = form.querySelector('input[name="Longitude"]');

            if (!latInput || !lngInput || typeof L === "undefined") {
                label.textContent = "Map unavailable (check your internet connection).";
                return;
            }

            var startLat = parseFloat(latInput.value);
            var startLng = parseFloat(lngInput.value);
            var hasStart = !isNaN(startLat) && !isNaN(startLng);

            var map = L.map(mapEl).setView(hasStart ? [startLat, startLng] : [30.8, 31.0], hasStart ? 12 : 7);
            L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
                maxZoom: 19,
                attribution: "&copy; OpenStreetMap contributors"
            }).addTo(map);

            var marker = null;
            function setPoint(lat, lng) {
                if (marker) marker.setLatLng([lat, lng]);
                else marker = L.marker([lat, lng]).addTo(map);
                latInput.value = lat.toFixed(6);
                lngInput.value = lng.toFixed(6);
                label.textContent = "Selected: " + lat.toFixed(5) + ", " + lng.toFixed(5);
            }
            if (hasStart) setPoint(startLat, startLng);

            map.on("click", function (e) { setPoint(e.latlng.lat, e.latlng.lng); });

            var clear = box.querySelector(".mp-clear");
            if (clear) clear.addEventListener("click", function () {
                if (marker) { map.removeLayer(marker); marker = null; }
                latInput.value = ""; lngInput.value = "";
                label.textContent = "No location selected";
            });

            // The container may be hidden/animating (modal) when created -> recalc the size
            [100, 400, 900].forEach(function (ms) { setTimeout(function () { map.invalidateSize(); }, ms); });
        });
    }
    // Read-only map: <div data-map-view data-lat=".." data-lng="..">
    function initViews(root) {
        (root || document).querySelectorAll("[data-map-view]").forEach(function (el) {
            if (el.dataset.ready === "1" || typeof L === "undefined") return;
            el.dataset.ready = "1";
            var lat = parseFloat(el.dataset.lat), lng = parseFloat(el.dataset.lng);
            if (isNaN(lat) || isNaN(lng)) return;
            var map = L.map(el, { scrollWheelZoom: false }).setView([lat, lng], 13);
            L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
                maxZoom: 19, attribution: "&copy; OpenStreetMap contributors"
            }).addTo(map);
            L.marker([lat, lng]).addTo(map);
            [100, 400, 900].forEach(function (ms) { setTimeout(function () { map.invalidateSize(); }, ms); });
        });
    }
    var initPickers = init;
    init = function (root) { initPickers(root); initViews(root); };
    window.initMapPickers = init;
    if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", function () { init(document); });
    else init(document);
})();
