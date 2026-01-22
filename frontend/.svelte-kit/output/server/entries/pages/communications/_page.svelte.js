import { w as ensure_array_like, x as attr_class, y as stringify } from "../../../chunks/index2.js";
import { a as api } from "../../../chunks/client.js";
import { e as escape_html } from "../../../chunks/escaping.js";
function _page($$renderer, $$props) {
  $$renderer.component(($$renderer2) => {
    let communications = [];
    let isLoading = true;
    let typeFilter = "";
    async function loadCommunications() {
      isLoading = true;
      try {
        let url = "/api/communications?pageSize=50";
        if (typeFilter) ;
        communications = await api.get(url);
      } catch (error) {
        console.error("Failed to load communications:", error);
      } finally {
        isLoading = false;
      }
    }
    function formatDate(dateString) {
      return new Date(dateString).toLocaleDateString("de-DE", {
        day: "2-digit",
        month: "2-digit",
        year: "numeric",
        hour: "2-digit",
        minute: "2-digit"
      });
    }
    function getTypeBadgeClass(type) {
      switch (type) {
        case "Email":
          return "badge-info";
        case "Phone":
          return "badge-success";
        case "Meeting":
          return "badge-warning";
        case "Note":
          return "badge-secondary";
        default:
          return "badge-secondary";
      }
    }
    function getTypeLabel(type) {
      switch (type) {
        case "Email":
          return "E-Mail";
        case "Phone":
          return "Telefon";
        case "Meeting":
          return "Meeting";
        case "Note":
          return "Notiz";
        default:
          return type;
      }
    }
    function getDirectionIcon(direction) {
      return direction === "Inbound" ? "←" : "→";
    }
    $$renderer2.push(`<div class="communications-page svelte-b03cf6"><header class="page-header"><h1 class="page-title">Kommunikation</h1> <a href="/communications/new" class="btn btn-primary"><svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"></path><path d="M12 5v14"></path></svg> Neue Kommunikation</a></header> <div class="filters card svelte-b03cf6"><div class="filters-row svelte-b03cf6">`);
    $$renderer2.select(
      {
        class: "form-select",
        value: typeFilter,
        onchange: loadCommunications
      },
      ($$renderer3) => {
        $$renderer3.option({ value: "" }, ($$renderer4) => {
          $$renderer4.push(`Alle Typen`);
        });
        $$renderer3.option({ value: "Email" }, ($$renderer4) => {
          $$renderer4.push(`E-Mail`);
        });
        $$renderer3.option({ value: "Phone" }, ($$renderer4) => {
          $$renderer4.push(`Telefon`);
        });
        $$renderer3.option({ value: "Meeting" }, ($$renderer4) => {
          $$renderer4.push(`Meeting`);
        });
        $$renderer3.option({ value: "Note" }, ($$renderer4) => {
          $$renderer4.push(`Notiz`);
        });
      },
      "svelte-b03cf6"
    );
    $$renderer2.push(`</div></div> <div class="card">`);
    if (isLoading) {
      $$renderer2.push("<!--[-->");
      $$renderer2.push(`<div class="loading svelte-b03cf6">Laden...</div>`);
    } else {
      $$renderer2.push("<!--[!-->");
      if (communications.length === 0) {
        $$renderer2.push("<!--[-->");
        $$renderer2.push(`<div class="empty-state"><div class="empty-state-icon"><svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z"></path><polyline points="22,6 12,13 2,6"></polyline></svg></div> <p>Keine Kommunikation gefunden</p> <a href="/communications/new" class="btn btn-primary mt-4">Erste Kommunikation anlegen</a></div>`);
      } else {
        $$renderer2.push("<!--[!-->");
        $$renderer2.push(`<table class="table"><thead><tr><th>Typ</th><th>Richtung</th><th>Betreff</th><th>Person</th><th>Firma</th><th>Datum</th></tr></thead><tbody><!--[-->`);
        const each_array = ensure_array_like(communications);
        for (let $$index = 0, $$length = each_array.length; $$index < $$length; $$index++) {
          let comm = each_array[$$index];
          $$renderer2.push(`<tr><td><span${attr_class(`badge ${stringify(getTypeBadgeClass(comm.type))}`, "svelte-b03cf6")}>${escape_html(getTypeLabel(comm.type))}</span></td><td><span class="direction-icon svelte-b03cf6">${escape_html(getDirectionIcon(comm.direction))}</span> ${escape_html(comm.direction === "Inbound" ? "Eingehend" : "Ausgehend")}</td><td><span class="font-medium">${escape_html(comm.subject)}</span></td><td>${escape_html(comm.personName || "-")}</td><td>${escape_html(comm.companyName || "-")}</td><td class="text-muted">${escape_html(formatDate(comm.communicationDate))}</td></tr>`);
        }
        $$renderer2.push(`<!--]--></tbody></table>`);
      }
      $$renderer2.push(`<!--]-->`);
    }
    $$renderer2.push(`<!--]--></div></div>`);
  });
}
export {
  _page as default
};
