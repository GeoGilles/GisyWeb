// Gisybot 2026-11-22 — Panneau de navigation : ouvrir/fermer les rangées + glisser-déposer.
window.gwPanneau = (function () {
    const fenetres = {}; // section -> [références window.open]

    function ouvrirTout(section, urls) {
        fenetres[section] = fenetres[section] || [];
        for (const u of urls) {
            const w = window.open(u, "_blank");
            if (w) fenetres[section].push(w);
        }
        // Chrome bloque les pop-ups au premier essai : l'usager doit « Toujours autoriser ».
    }

    function fermerTout(section) {
        let fermees = 0, refusees = 0;
        for (const w of (fenetres[section] || [])) {
            try { if (w && !w.closed) { w.close(); if (w.closed) fermees++; else refusees++; } }
            catch { refusees++; }
        }
        fenetres[section] = [];
        return { fermees, refusees }; // refusées = politique COOP du site (Chrome l'interdit)
    }

    // Glisser-déposer : ordre renvoyé au serveur (suit Gilles sur toutes ses machines).
    // Le DOM est reconstruit par Blazor à chaque rendu : cette fonction est RAPPELÉE
    // après chaque rendu et ne câble que ce qui n'est pas déjà câblé (dataset.gwpWired).
    function activerDrag(dotnetRef) {
        document.querySelectorAll(".gwp-grille").forEach(grille => {
            grille.querySelectorAll(".gwp-btn[data-id]").forEach(btn => {
                if (btn.dataset.gwpWired) return;
                btn.dataset.gwpWired = "1";
                btn.draggable = true;
                btn.addEventListener("dragstart", e => {
                    e.dataTransfer.setData("text/plain", btn.dataset.id);
                    btn.classList.add("gwp-dragging");
                });
                btn.addEventListener("dragend", () => btn.classList.remove("gwp-dragging"));
            });
            if (grille.dataset.gwpWired) return;
            grille.dataset.gwpWired = "1";
            grille.addEventListener("dragover", e => {
                e.preventDefault();
                const dragging = document.querySelector(".gwp-dragging");
                if (!dragging) return;
                // Stable : on ne se positionne que par rapport au bouton SOUS le curseur
                const el = e.target.closest ? e.target.closest(".gwp-btn[data-id]") : null;
                if (el && el !== dragging && el.parentElement === grille) {
                    const r = el.getBoundingClientRect();
                    const apres = e.clientX > r.left + r.width / 2;
                    grille.insertBefore(dragging, apres ? el.nextElementSibling : el);
                } else if (e.target === grille && dragging.parentElement !== grille) {
                    grille.appendChild(dragging);
                }
            });
            grille.addEventListener("drop", e => {
                e.preventDefault();
                const ids = [...grille.querySelectorAll(".gwp-btn[data-id]")].map(b => parseInt(b.dataset.id));
                dotnetRef.invokeMethodAsync("SauverOrdre", grille.dataset.rangee, ids);
            });
        });
    }

    return { ouvrirTout, fermerTout, activerDrag };
})();
