/* Live notifications (SignalR): toast + bell counter + admin dashboard refresh */
(function () {
    if (typeof signalR === "undefined") return;

    var connection = new signalR.HubConnectionBuilder()
        .withUrl("/hubs/notifications")
        .withAutomaticReconnect()
        .build();

    function bumpBell() {
        var btn = document.querySelector('[data-pop="notifPop"]');
        if (!btn) return;
        var dot = btn.querySelector(".dot");
        if (!dot) {
            dot = document.createElement("span");
            dot.className = "dot";
            dot.textContent = "0";
            btn.appendChild(dot);
        }
        var text = dot.textContent.trim();
        if (text === "9+") return;
        var count = parseInt(text, 10);
        count = isNaN(count) ? 1 : count + 1;
        dot.textContent = count > 9 ? "9+" : String(count);
    }

    connection.on("ReceiveNotification", function (n) {
        var text = (n.title ? n.title + ": " : "") + n.message;
        if (window.showToast) window.showToast(text, "success");
        bumpBell();
    });

    var refreshTimer = null;
    connection.on("dashboardUpdated", function () {
        if (location.pathname.toLowerCase().indexOf("/admin/dashboard") !== 0) return;
        clearTimeout(refreshTimer);
        refreshTimer = setTimeout(function () { location.reload(); }, 1500);
    });

    connection.start().catch(function (err) {
        console.warn("Notifications hub not connected:", err && err.message);
    });
})();
