/* AgriChain shared UI behaviour: theme, shell, popovers, search, charts, dialogs. */
(function () {
    "use strict";

    const $ = (s, r) => (r || document).querySelector(s);
    const $$ = (s, r) => Array.prototype.slice.call((r || document).querySelectorAll(s));
    const THEME_KEY = "agrichain-mvc:theme";
    const PALETTE = ["#087A25", "#4c9a12", "#d98e04", "#2c6bd1", "#0f766e", "#b8860b", "#7c3aed", "#be185d"];
    const CROP_COLORS = {
        wheat: "#087A25",
        rice: "#4c9a12",
        corn: "#d98e04",
        tomato: "#2c6bd1",
        potato: "#0f766e",
        onion: "#b8860b",
        cotton: "#7c3aed",
        beans: "#be185d"
    };

    function colorForLabel(label, index) {
        const key = String(label || "").trim().toLowerCase();
        return CROP_COLORS[key] || PALETTE[index % PALETTE.length];
    }

    function esc(v) {
        return String(v == null ? "" : v)
            .replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;").replace(/'/g, "&#39;");
    }

    /* ---------------- Theme ---------------- */
    function applyTheme(theme, persist) {
        const dark = theme === "dark";
        document.documentElement.dataset.theme = dark ? "dark" : "light";
        document.documentElement.style.colorScheme = dark ? "dark" : "light";
        const meta = $('meta[name="theme-color"]');
        if (meta) meta.content = dark ? "#09130d" : "#06451B";
        $$(".theme-toggle").forEach(function (btn) {
            const label = dark ? "Switch to light mode" : "Switch to dark mode";
            btn.setAttribute("aria-label", label);
            btn.title = label;
            btn.setAttribute("aria-pressed", String(dark));
        });
        if (persist) {
            try { localStorage.setItem(THEME_KEY, dark ? "dark" : "light"); } catch (e) { }
        }
    }

    function initTheme() {
        let saved = null;
        try { saved = localStorage.getItem(THEME_KEY); } catch (e) { }
        const theme = saved === "dark" || saved === "light"
            ? saved
            : (window.matchMedia && window.matchMedia("(prefers-color-scheme: dark)").matches ? "dark" : "light");
        applyTheme(theme, false);
        $$(".theme-toggle").forEach(function (btn) {
            btn.addEventListener("click", function () {
                applyTheme(document.documentElement.dataset.theme === "dark" ? "light" : "dark", true);
            });
        });
    }

    /* ---------------- Toast ---------------- */
    let toastTimer = null;
    window.showToast = function (message, type) {
        const toast = $("#toast");
        if (!toast) return;
        const text = $("#toastText");
        if (text) text.textContent = message;
        toast.classList.toggle("error", type === "error");
        toast.classList.add("show");
        clearTimeout(toastTimer);
        toastTimer = setTimeout(function () { toast.classList.remove("show"); }, 4000);
    };

    /* ---------------- Shell ---------------- */
    function initShell() {
        const app = $("#app");
        if (!app) return;
        try { if (localStorage.getItem("agrichain:collapsed")) app.classList.add("collapsed"); } catch (e) { }

        const collapse = $("#collapseBtn");
        if (collapse) {
            collapse.addEventListener("click", function () {
                app.classList.toggle("collapsed");
                try { localStorage.setItem("agrichain:collapsed", app.classList.contains("collapsed") ? "1" : ""); } catch (e) { }
            });
        }
        const menu = $("#menuBtn");
        if (menu) menu.addEventListener("click", function () { app.classList.toggle("nav-open"); });
        const main = $(".main");
        if (main) {
            main.addEventListener("click", function (e) {
                if (app.classList.contains("nav-open") && !e.target.closest("#menuBtn")) app.classList.remove("nav-open");
            });
        }
        document.addEventListener("keydown", function (e) {
            if (e.key === "Escape") app.classList.remove("nav-open");
        });
    }

    /* ---------------- Popovers ---------------- */
    function closePopovers(except) {
        $$(".pop").forEach(function (p) { if (p !== except) p.hidden = true; });
        const results = $("#gresults");
        if (results) results.hidden = true;
    }

    function initPopovers() {
        $$("[data-pop]").forEach(function (btn) {
            btn.addEventListener("click", function (e) {
                e.stopPropagation();
                const pop = document.getElementById(btn.dataset.pop);
                if (!pop) return;
                const willOpen = pop.hidden;
                closePopovers(pop);
                pop.hidden = !willOpen;
            });
        });
        document.addEventListener("click", function (e) {
            if (e.target.closest(".pop")) return;
            closePopovers();
        });
        document.addEventListener("keydown", function (e) { if (e.key === "Escape") closePopovers(); });
    }

    /* ---------------- Global search ---------------- */
    function initSearch() {
        const input = $("#gsearch");
        const box = $("#gresults");
        if (!input || !box) return;
        let seq = 0;
        let timer = null;

        function render(items, term) {
            if (!items.length) {
                box.innerHTML = '<div class="gr-empty">No results for &ldquo;' + esc(term) + '&rdquo;</div>';
                box.hidden = false;
                return;
            }
            box.innerHTML = items.map(function (item) {
                return '<a class="gr-item" href="' + esc(item.url) + '">' +
                    '<img src="' + esc(item.image) + '" alt="">' +
                    '<span><b>' + esc(item.title) + '</b><small>' + esc(item.type) + ' &middot; ' + esc(item.subtitle) + '</small></span>' +
                    '</a>';
            }).join("");
            box.hidden = false;
        }

        function run() {
            const term = input.value.trim();
            if (term.length < 2) { box.hidden = true; return; }
            const mine = ++seq;
            fetch("/Search/Quick?q=" + encodeURIComponent(term), { headers: { "Accept": "application/json" } })
                .then(function (r) { return r.ok ? r.json() : []; })
                .then(function (items) { if (mine === seq) render(items || [], term); })
                .catch(function () { if (mine === seq) { box.innerHTML = '<div class="gr-empty">Search is unavailable right now.</div>'; box.hidden = false; } });
        }

        input.addEventListener("input", function () {
            clearTimeout(timer);
            timer = setTimeout(run, 220);
        });
        input.addEventListener("focus", function () { if (input.value.trim().length >= 2 && box.innerHTML) box.hidden = false; });
        input.addEventListener("keydown", function (e) {
            if (e.key === "Escape") { box.hidden = true; input.blur(); }
            if (e.key === "Enter") {
                const first = box.querySelector("a.gr-item");
                if (first) { e.preventDefault(); window.location.href = first.getAttribute("href"); }
            }
        });
        box.addEventListener("click", function (e) { e.stopPropagation(); });
        document.addEventListener("keydown", function (e) {
            if (e.key === "/" && !/input|textarea|select/i.test(document.activeElement.tagName)) {
                e.preventDefault(); input.focus();
            }
        });
    }

    /* ---------------- Confirm dialogs ---------------- */
    function modalRoot() {
        let root = $("#modalRoot");
        if (!root) {
            root = document.createElement("div");
            root.id = "modalRoot";
            document.body.appendChild(root);
        }
        return root;
    }

    function openConfirm(title, text, okLabel, onOk, onCancel) {
        const root = modalRoot();
        if (root.querySelector(".modal-back")) return;
        root.innerHTML =
            '<div class="modal-back" role="dialog" aria-modal="true">' +
            '<div class="modal sm">' +
            '<div class="modal-head"><h3><span>' + (window.acIcon ? window.acIcon("alert") : "") + '</span>' + esc(title) + '</h3>' +
            '<button type="button" class="icon-btn modal-close-button" data-close aria-label="Close">&times;</button></div>' +
            '<div class="modal-body"><div class="confirm"><div class="c-ic">' + (window.acIcon ? window.acIcon("alert") : "") + '</div>' +
            '<h4>Are you sure?</h4><p>' + esc(text) + '</p></div></div>' +
            '<div class="modal-foot"><button type="button" class="btn btn-light" data-close>Cancel</button>' +
            '<button type="button" class="btn btn-danger" id="confirmOk">' +
            (window.acIcon ? window.acIcon("trash") : "") + esc(okLabel || "Confirm") + '</button></div>' +
            '</div></div>';

        function close() {
            root.innerHTML = "";
            document.removeEventListener("keydown", onKey);
        }
        $$("[data-close]", root).forEach(function (b) {
            b.addEventListener("click", function () {
                close();
                if (onCancel) onCancel();
            });
        });
        $(".modal-back", root).addEventListener("click", function (e) {
            if (e.target.classList.contains("modal-back")) {
                close();
                if (onCancel) onCancel();
            }
        });
        $("#confirmOk", root).addEventListener("click", function () { close(); onOk(); });
        function onKey(e) {
            if (e.key === "Escape") {
                close();
                if (onCancel) onCancel();
            }
        }
        document.addEventListener("keydown", onKey);
    }

    function initConfirm() {
        document.addEventListener("submit", function (e) {
            const form = e.target;
            if (!form.matches("form[data-confirm]") || form.dataset.confirmed === "1") return;
            e.preventDefault();
            if (form.dataset.confirmPending === "1" || modalRoot().querySelector(".modal-back")) return;
            form.dataset.confirmPending = "1";
            openConfirm(form.dataset.confirmTitle || "Confirm action", form.dataset.confirm, form.dataset.confirmOk || "Delete", function () {
                form.dataset.confirmed = "1";
                form.dataset.confirmPending = "0";
                form.requestSubmit();
            }, function () {
                form.dataset.confirmPending = "0";
            });
        });
        document.addEventListener("click", function (e) {
            const link = e.target.closest("a[data-confirm]");
            if (!link) return;
            e.preventDefault();
            openConfirm(link.dataset.confirmTitle || "Confirm action", link.dataset.confirm, link.dataset.confirmOk || "Continue", function () {
                window.location.href = link.getAttribute("href");
            });
        });
    }

    /* ---------------- Page modals (view / edit / delete in place) ---------------- */
    let pageModalCleanup = null;

    function pageModalRoot() {
        let root = document.getElementById("acModalRoot");
        if (!root) {
            root = document.createElement("div");
            root.id = "acModalRoot";
            document.body.appendChild(root);
        }
        return root;
    }

    function closePageModal() {
        const root = pageModalRoot();
        root.innerHTML = "";
        document.body.classList.remove("modal-open");
        if (pageModalCleanup) { pageModalCleanup(); pageModalCleanup = null; }
    }

    function skeleton(title, icon) {
        return '<div class="modal-back" role="dialog" aria-modal="true">' +
            '<div class="modal lg">' +
            '<div class="modal-head"><h3><span>' + (window.acIcon ? window.acIcon(icon || "eye") : "") + '</span>' +
            '<span class="m-title" data-modal-title>' + esc(title || "") + '</span></h3>' +
            '<button type="button" class="icon-btn modal-close-button" data-pclose aria-label="Close">' + (window.acIcon ? window.acIcon("x") : "&times;") + '</button></div>' +
            '<div class="modal-body modal-scroll"><div class="m-load">Loading&hellip;</div></div>' +
            '</div></div>';
    }

    function wirePageModal(root) {
        root.querySelectorAll("[data-pclose]").forEach(function (b) { b.addEventListener("click", closePageModal); });
        const back = root.querySelector(".modal-back");
        if (back) back.addEventListener("click", function (e) { if (e.target === back) closePageModal(); });
        pageModalCleanup = function () { document.removeEventListener("keydown", onKey); };
        function onKey(e) { if (e.key === "Escape") closePageModal(); }
        document.addEventListener("keydown", onKey);
        document.body.classList.add("modal-open");
    }

    function renderPageInto(root, doc, fallbackTitle) {
        const page = doc.querySelector(".page") || doc.body;
        const head = page.querySelector(".page-head");
        const isFormPage = !!page.querySelector("form.form-card");
        const titleEl = head ? head.querySelector(".page-title") : null;
        const docTitle = (doc.title || "").replace(/\s*[-–|]\s*AgriChain\s*$/i, "").trim();
        const title = docTitle || (titleEl ? titleEl.textContent.trim() : "") || fallbackTitle || "Details";
        const iconEl = head ? head.querySelector(".pt-ic [data-ic]") : null;

        const titleSlot = root.querySelector("[data-modal-title]");
        if (titleSlot) titleSlot.textContent = title;
        const iconSlot = root.querySelector(".modal-head h3 > span");
        if (iconSlot && iconEl && window.acIcon) iconSlot.innerHTML = window.acIcon(iconEl.dataset.ic);

        const actions = [];
        const modalSize = head ? head.getAttribute("data-modal-size") : null;
        if (head) {
            if (!isFormPage) {
                head.querySelectorAll(".head-actions a, .head-actions button").forEach(function (a) {
                    const label = (a.textContent || a.getAttribute("aria-label") || a.getAttribute("title") || "").trim();
                    const href = a.getAttribute("href") || "";
                    if (/back/i.test(label) || /Index$/i.test(href)) return;
                    const danger = /delete/i.test(href) || /delete/i.test(label);
                    const edit = /edit/i.test(href) || /edit/i.test(label);
                    if (!danger && !edit) return;
                    actions.push({
                        node: a.cloneNode(true),
                        danger: danger,
                        edit: edit
                    });
                });
            }
            head.remove();
        }

        const body = root.querySelector(".modal-body");
        body.innerHTML = '<div class="page-inline">' + page.innerHTML + "</div>";
        if (window.acHydrateIcons) window.acHydrateIcons(body);
        initPaletteDots();
        initImagePickers(body);
        if (window.initMapPickers) window.initMapPickers(body);

        const back = root.querySelector(".modal-back");
        const modal = root.querySelector(".modal");
        if (modal && modalSize) {
            modal.classList.remove("lg");
            modal.classList.add(modalSize);
        }
        const oldFoot = modal.querySelector(".modal-foot");
        if (oldFoot) oldFoot.remove();
        if (actions.length) {
            const foot = document.createElement("div");
            foot.className = "modal-foot modal-foot-actions";
            const dangerActions = [];
            const otherActions = [];
            actions.forEach(function (a) {
                a.node.classList.remove("act", "v", "e", "d", "btn-sm", "btn-primary", "btn-light", "btn-danger");
                a.node.classList.add("btn", a.danger ? "btn-danger" : a.edit ? "btn-primary" : "btn-light");
                const label = (a.node.textContent || a.node.getAttribute("aria-label") || a.node.getAttribute("title") || "")
                    .trim() || (a.danger ? "Delete" : "Edit");
                const icon = a.danger ? "trash" : a.edit ? "edit" : null;
                if (icon && window.acIcon) {
                    a.node.innerHTML = window.acIcon(icon) + "<span>" + esc(label) + "</span>";
                }
                (a.danger ? dangerActions : otherActions).push(a.node);
            });
            const closeBtn = document.createElement("button");
            closeBtn.type = "button";
            closeBtn.className = "btn modal-close-button";
            closeBtn.textContent = "Close";
            closeBtn.addEventListener("click", closePageModal);
            const left = document.createElement("div");
            left.className = "m-foot-left";
            const right = document.createElement("div");
            right.className = "m-foot-right";
            dangerActions.forEach(function (button) { left.appendChild(button); });
            right.appendChild(closeBtn);
            otherActions.forEach(function (button) { right.appendChild(button); });
            foot.appendChild(left);
            foot.appendChild(right);
            modal.appendChild(foot);
        }

        body.querySelectorAll("form").forEach(function (form) {
            form.addEventListener("submit", function (e) {
                if (form.dataset.confirm && form.dataset.confirmed !== "1") return;
                e.preventDefault();
                const action = form.getAttribute("action") || window.location.href;
                const method = (form.getAttribute("method") || "post").toUpperCase();
                fetch(action, { method: method, body: new FormData(form), credentials: "same-origin" })
                    .then(function (res) {
                        if (res.redirected) { window.location.href = res.url; return null; }
                        return res.text();
                    })
                    .then(function (html) {
                        if (!html) return;
                        renderPageInto(root, new DOMParser().parseFromString(html, "text/html"), title);
                    })
                    .catch(function () { form.submit(); });
            });
        });
    }

    function openPageModal(url, fallbackTitle) {
        const root = pageModalRoot();
        if (pageModalCleanup) { pageModalCleanup(); pageModalCleanup = null; }
        $$(".pop").forEach(function (p) { p.hidden = true; });
        root.innerHTML = skeleton(fallbackTitle, "eye");
        wirePageModal(root);
        fetch(url, { credentials: "same-origin", headers: { "X-Requested-With": "modal" } })
            .then(function (res) {
                if (!res.ok) throw new Error("request failed");
                return res.text();
            })
            .then(function (html) { renderPageInto(root, new DOMParser().parseFromString(html, "text/html"), fallbackTitle); })
            .catch(function () { window.location.href = url; });
    }

    function initPageModals() {
        document.addEventListener("click", function (e) {
            const closer = e.target.closest("[data-pclose]");
            if (closer && document.getElementById("acModalRoot")?.contains(closer)) {
                e.preventDefault();
                closePageModal();
                return;
            }
            const link = e.target.closest("a[data-modal]");
            if (!link) return;
            if (link.target === "_blank" || e.ctrlKey || e.metaKey || e.shiftKey) return;
            e.preventDefault();
            openPageModal(link.getAttribute("href"), link.dataset.modalTitle || link.getAttribute("title") || "");
        });
    }

    /* ---------------- Saved record image pickers ---------------- */
    function initImagePickers(root) {
        (root || document).querySelectorAll("[data-pick-group]").forEach(function (group) {
            if (group.dataset.pickReady === "1") return;
            group.dataset.pickReady = "1";
            const id = group.dataset.pickGroup;
            const field = group.closest(".fg") || group.parentElement;
            const preview = field.querySelector('[data-pick-preview="' + id + '"]');
            const previewImg = preview ? preview.querySelector("img") : null;
            const previewLabel = preview ? preview.querySelector("[data-pick-label]") : null;
            const valueInput = field.querySelector('[data-pick-value="' + id + '"]');

            group.querySelectorAll("[data-pick-src]").forEach(function (option) {
                option.addEventListener("click", function () {
                    if (previewImg) previewImg.src = option.dataset.pickSrc;
                    if (previewLabel) previewLabel.textContent = option.dataset.pickName;
                    if (valueInput) valueInput.value = option.dataset.pickFile;
                    group.querySelectorAll("[data-pick-src]").forEach(function (other) {
                        other.classList.remove("sel");
                        other.setAttribute("aria-pressed", "false");
                    });
                    option.classList.add("sel");
                    option.setAttribute("aria-pressed", "true");
                });
            });

        });
    }

    /* ---------------- Image previews (front-end only) ---------------- */
    function initImagePreviews() {
        $$("input[data-image-preview]").forEach(function (input) {
            input.addEventListener("change", function () {
                const img = document.getElementById(input.dataset.imagePreview);
                if (!img || !input.files || !input.files[0]) return;
                const url = URL.createObjectURL(input.files[0]);
                img.onload = function () { URL.revokeObjectURL(url); };
                img.src = url;
            });
        });
    }

    /* ---------------- Toolbar auto-submit ---------------- */
    function initAutoSubmit() {
        $$("[data-autosubmit]").forEach(function (el) {
            el.addEventListener("change", function () {
                const form = el.form;
                if (form) form.submit();
            });
        });
        $$("[data-print]").forEach(function (b) {
            b.addEventListener("click", function () { window.print(); });
        });
    }

    /* ---------------- Palette dots (crop/category rows) ---------------- */
    function initPaletteDots() {
        $$("[data-crop-dot]").forEach(function (el) {
            const label = el.dataset.cropDot;
            const index = Number(label) || 0;
            el.style.background = colorForLabel(label, index);
        });
    }

    /* ---------------- Charts (dependency-free SVG) ---------------- */
    function parseNumbers(text) {
        return (text || "").split(",").map(function (x) { return Number(x.trim()) || 0; });
    }

    function chartSvg(type, labels, values, unit, values2, center) {
        const W = 620, H = 320, pt = 22, pr = 14, pb = 42, pl = 46;
        const iw = W - pl - pr, ih = H - pt - pb;
        const extra = Array.isArray(values2) && values2.length ? values2 : null;
        const max = Math.max.apply(null, values.concat(extra || []).concat([1]));
        const niceMax = Math.ceil(max / 10) * 10 || 1;
        let out = '<svg class="chart" viewBox="0 0 ' + W + ' ' + H + '" role="img" aria-label="Chart">';

        if (type === "donut" || type === "donutlist" || type === "donutsplit") {
            const isList = type === "donutlist";
            const isSplit = type === "donutsplit";
            const total = values.reduce(function (a, b) { return a + b; }, 0) || 1;
            const radius = isList ? 82 : 70;
            const stroke = isList ? 30 : 26;
            const C = 2 * Math.PI * radius;
            let off = 0, cx = isSplit ? 140 : isList ? 280 : 160, cy = isList ? 155 : 140;
            const totalText = (Math.round(total * 10) / 10).toFixed(1);
            const arcs = '<circle cx="' + cx + '" cy="' + cy + '" r="' + radius + '" fill="none" stroke="currentColor" stroke-opacity=".09" stroke-width="' + stroke + '"/>' +
                values.map(function (v, i) {
                    const len = C * v / total;
                    const color = colorForLabel(labels[i], i);
                    const arc = '<circle cx="' + cx + '" cy="' + cy + '" r="' + radius + '" fill="none" stroke="' + color +
                        '" stroke-width="' + stroke + '" stroke-dasharray="' + len + ' ' + (C - len) + '" stroke-dashoffset="' + (-off) + '" transform="rotate(-90 ' + cx + ' ' + cy + ')"><title>' +
                        esc(labels[i]) + ": " + v + (unit || "") + '</title></circle>';
                    off += len;
                    return arc;
                }).join("") +
                '<text x="' + cx + '" y="' + (cy - 4) + '" text-anchor="middle" font-size="27" font-weight="700" fill="currentColor">' + totalText + '</text>' +
                '<text x="' + cx + '" y="' + (cy + 17) + '" text-anchor="middle" font-size="11.5" fill="currentColor" opacity=".65">' + esc(center || "total records") + '</text>';

            let rows = "";
            if (isList || isSplit) {
                rows = '<div class="donut-rows">';
                labels.forEach(function (l, i) {
                    const pct = total ? Math.round(values[i] / total * 100) : 0;
                    rows += '<div class="donut-row"><span class="dr-dot" style="background:' + colorForLabel(l, i) + '"></span><span class="dr-name">' + esc(l) + '</span><b>' + pct + '%</b></div>';
                });
                rows += '</div>';
            }

            if (isSplit) {
                return '<div class="donut-split"><svg class="chart" viewBox="0 0 280 280" role="img" aria-label="Chart">' + arcs + '</svg>' + rows + '</div>';
            }

            out = '<svg class="chart" viewBox="0 0 560 ' + (isList ? 310 : 280) + '" role="img" aria-label="Chart">' + arcs;
            if (!isList) {
                labels.forEach(function (l, i) {
                    const y = 52 + i * 26;
                    if (y > 250) return;
                    out += '<rect x="300" y="' + (y - 10) + '" width="11" height="11" rx="3" fill="' + colorForLabel(l, i) + '"/>';
                    out += '<text x="320" y="' + y + '" font-size="12.5" fill="currentColor">' + esc(l) + " — " + values[i] + (unit || "") + '</text>';
                });
            }
            out += '</svg>';
            return out + rows;
        }

        const tickLabel = function (v) {
            if (niceMax <= 20) return v === 0 ? "0" : (Math.round(v * 10) / 10).toFixed(1);
            return String(Math.round(v));
        };
        for (let g = 0; g <= 4; g++) {
            const y = pt + (ih * g / 4);
            const val = niceMax * (4 - g) / 4;
            out += '<line class="gl" x1="' + pl + '" y1="' + y + '" x2="' + (W - pr) + '" y2="' + y + '" stroke-width="1"/>';
            out += '<text class="ax" x="' + (pl - 8) + '" y="' + (y + 4) + '" text-anchor="end">' + tickLabel(val) + '</text>';
        }

        const n = Math.max(values.length, 1);
        if (type === "line") {
            const pts = values.map(function (v, i) {
                const x = pl + (n === 1 ? iw / 2 : iw * i / (n - 1));
                const y = pt + ih - (ih * v / niceMax);
                return [x, y];
            });
            const path = pts.map(function (p, i) { return (i ? "L" : "M") + p[0].toFixed(1) + " " + p[1].toFixed(1); }).join(" ");
            out += '<defs><linearGradient id="areaGrad" x1="0" x2="0" y1="0" y2="1"><stop offset="0" stop-color="#087A25" stop-opacity=".28"/><stop offset="1" stop-color="#087A25" stop-opacity="0"/></linearGradient></defs>';
            out += '<path d="' + path + ' L ' + pts[pts.length - 1][0] + ' ' + (pt + ih) + ' L ' + pts[0][0] + ' ' + (pt + ih) + ' Z" fill="url(#areaGrad)"/>';
            out += '<path d="' + path + '" fill="none" stroke="#087A25" stroke-width="2.5" stroke-linejoin="round"/>';
            pts.forEach(function (p, i) {
                out += '<circle class="pt" cx="' + p[0] + '" cy="' + p[1] + '" r="4" fill="#fff" stroke="#087A25" stroke-width="2.5"><title>' + esc(labels[i]) + ": " + values[i] + (unit || "") + '</title></circle>';
            });

            if (extra) {
                const pts2 = extra.map(function (v, i) {
                    const x = pl + (n === 1 ? iw / 2 : iw * i / (n - 1));
                    const y = pt + ih - (ih * v / niceMax);
                    return [x, y];
                });
                const path2 = pts2.map(function (p, i) { return (i ? "L" : "M") + p[0].toFixed(1) + " " + p[1].toFixed(1); }).join(" ");
                out += '<defs><linearGradient id="areaGrad2" x1="0" x2="0" y1="0" y2="1"><stop offset="0" stop-color="#E5A400" stop-opacity=".22"/><stop offset="1" stop-color="#E5A400" stop-opacity="0"/></linearGradient></defs>';
                out += '<path d="' + path2 + ' L ' + pts2[pts2.length - 1][0] + ' ' + (pt + ih) + ' L ' + pts2[0][0] + ' ' + (pt + ih) + ' Z" fill="url(#areaGrad2)"/>';
                out += '<path d="' + path2 + '" fill="none" stroke="#E5A400" stroke-width="2.5" stroke-linejoin="round"/>';
                pts2.forEach(function (p, i) {
                    out += '<circle class="pt" cx="' + p[0] + '" cy="' + p[1] + '" r="4" fill="#fff" stroke="#E5A400" stroke-width="2.5"><title>' + esc(labels[i]) + ": " + extra[i] + (unit || "") + '</title></circle>';
                });
            }
        } else {
            const slot = iw / n;
            if (extra) {
                const bw = Math.max(4, Math.min(22, slot * 0.32));
                values.forEach(function (v, i) {
                    const h = ih * v / niceMax;
                    const x = pl + slot * i + (slot - bw * 2 - 3) / 2;
                    out += '<rect class="bar" x="' + x.toFixed(1) + '" y="' + (pt + ih - h).toFixed(1) + '" width="' + bw.toFixed(1) + '" height="' + Math.max(1, h).toFixed(1) + '" rx="4" fill="#087A25"><title>' +
                        esc(labels[i]) + ": " + v + (unit || "") + '</title></rect>';
                    const v2 = extra[i] || 0;
                    const h2 = ih * v2 / niceMax;
                    const x2 = x + bw + 3;
                    out += '<rect class="bar" x="' + x2.toFixed(1) + '" y="' + (pt + ih - h2).toFixed(1) + '" width="' + bw.toFixed(1) + '" height="' + Math.max(1, h2).toFixed(1) + '" rx="4" fill="#8CC63F"><title>' +
                        esc(labels[i]) + ": " + v2 + (unit || "") + '</title></rect>';
                });
            } else {
                const bw = Math.max(6, Math.min(46, slot * 0.56));
                values.forEach(function (v, i) {
                    const h = ih * v / niceMax;
                    const x = pl + slot * i + (slot - bw) / 2;
                    out += '<rect class="bar" x="' + x.toFixed(1) + '" y="' + (pt + ih - h).toFixed(1) + '" width="' + bw.toFixed(1) + '" height="' + Math.max(1, h).toFixed(1) + '" rx="6" fill="#087A25"><title>' +
                        esc(labels[i]) + ": " + v + (unit || "") + '</title></rect>';
                });
            }
        }

        labels.forEach(function (l, i) {
            const step = Math.ceil(n / 10);
            if (type !== "line" && n > 10 && i % step !== 0 && i !== n - 1) return;
            const x = type === "line"
                ? pl + (n === 1 ? iw / 2 : iw * i / (n - 1))
                : pl + iw * (i + 0.5) / n;
            out += '<text class="ax" x="' + x.toFixed(1) + '" y="' + (H - 14) + '" text-anchor="middle">' + esc(l) + '</text>';
        });
        out += '</svg>';
        return out;
    }

    function initCharts() {
        $$("[data-chart]").forEach(function (el) {
            const labels = (el.dataset.labels || "").split("|").filter(function (s) { return s.length; });
            const values = parseNumbers(el.dataset.values);
            const values2 = el.dataset.values2 ? parseNumbers(el.dataset.values2) : null;
            if (!labels.length || !values.length) {
                el.innerHTML = '<div class="empty"><b>No data yet</b><span>Charts appear once records exist.</span></div>';
                return;
            }
            el.innerHTML = chartSvg(el.dataset.chart || "bar", labels, values, el.dataset.unit || "", values2, el.dataset.center || "total records");
        });
    }

    /* ---------------- Misc ---------------- */
    function initMisc() {
        $$(".eye").forEach(function (btn) {
            btn.addEventListener("click", function () {
                const input = document.getElementById(btn.dataset.toggle);
                if (!input) return;
                const show = input.type === "password";
                input.type = show ? "text" : "password";
                btn.classList.toggle("on", show);
                btn.setAttribute("aria-pressed", show);
            });
        });
    }

    document.addEventListener("DOMContentLoaded", function () {
        initTheme();
        initShell();
        initPopovers();
        initSearch();
        initConfirm();
        initPageModals();
        initImagePickers();
        initImagePreviews();
        initAutoSubmit();
        initMisc();
        initCharts();
        initPaletteDots();
        if (window.__toast) { window.showToast(window.__toast.message, window.__toast.type); window.__toast = null; }
    });
})();
