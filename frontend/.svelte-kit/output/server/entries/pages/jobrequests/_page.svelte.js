import { w as ensure_array_like, x as attr_class, y as stringify } from "../../../chunks/index2.js";
import "@sveltejs/kit/internal";
import "../../../chunks/exports.js";
import "../../../chunks/utils.js";
import { a as attr } from "../../../chunks/attributes.js";
import "@sveltejs/kit/internal/server";
import "../../../chunks/state.svelte.js";
import { a as api } from "../../../chunks/client.js";
import { e as escape_html } from "../../../chunks/escaping.js";
function _page($$renderer, $$props) {
  $$renderer.component(($$renderer2) => {
    let jobRequests = [];
    let isLoading = true;
    let search = "";
    let statusFilter = "";
    async function loadJobRequests() {
      isLoading = true;
      try {
        let url = "/api/jobrequests?pageSize=50";
        if (statusFilter) ;
        if (search) ;
        jobRequests = await api.get(url);
      } catch (error) {
        console.error("Failed to load job requests:", error);
      } finally {
        isLoading = false;
      }
    }
    function formatDate(dateString) {
      if (!dateString) return "-";
      return new Date(dateString).toLocaleDateString("de-DE");
    }
    function getStatusBadgeClass(status) {
      switch (status) {
        case "Open":
          return "badge-info";
        case "InProgress":
          return "badge-warning";
        case "Filled":
          return "badge-success";
        case "OnHold":
          return "badge-secondary";
        case "Cancelled":
          return "badge-danger";
        default:
          return "badge-secondary";
      }
    }
    function getStatusLabel(status) {
      switch (status) {
        case "Open":
          return "Offen";
        case "InProgress":
          return "In Bearbeitung";
        case "Filled":
          return "Besetzt";
        case "OnHold":
          return "Pausiert";
        case "Cancelled":
          return "Abgebrochen";
        default:
          return status;
      }
    }
    $$renderer2.push(`<div class="jobrequests-page svelte-13p0ury"><header class="page-header"><h1 class="page-title">Anfragen</h1> <a href="/jobrequests/new" class="btn btn-primary"><svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"></path><path d="M12 5v14"></path></svg> Neue Anfrage</a></header> <div class="filters card svelte-13p0ury"><div class="filters-row svelte-13p0ury"><div class="search-input svelte-13p0ury"><svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="svelte-13p0ury"><circle cx="11" cy="11" r="8"></circle><path d="m21 21-4.3-4.3"></path></svg> <input type="text" class="form-input svelte-13p0ury" placeholder="Suchen nach Titel, Firma, Ort..."${attr("value", search)}/></div> `);
    $$renderer2.select(
      {
        class: "form-select",
        value: statusFilter,
        onchange: loadJobRequests
      },
      ($$renderer3) => {
        $$renderer3.option({ value: "" }, ($$renderer4) => {
          $$renderer4.push(`Alle Status`);
        });
        $$renderer3.option({ value: "Open" }, ($$renderer4) => {
          $$renderer4.push(`Offen`);
        });
        $$renderer3.option({ value: "InProgress" }, ($$renderer4) => {
          $$renderer4.push(`In Bearbeitung`);
        });
        $$renderer3.option({ value: "OnHold" }, ($$renderer4) => {
          $$renderer4.push(`Pausiert`);
        });
        $$renderer3.option({ value: "Filled" }, ($$renderer4) => {
          $$renderer4.push(`Besetzt`);
        });
        $$renderer3.option({ value: "Cancelled" }, ($$renderer4) => {
          $$renderer4.push(`Abgebrochen`);
        });
      },
      "svelte-13p0ury"
    );
    $$renderer2.push(` <button class="btn btn-secondary">Suchen</button></div></div> <div class="card">`);
    if (isLoading) {
      $$renderer2.push("<!--[-->");
      $$renderer2.push(`<div class="loading svelte-13p0ury">Laden...</div>`);
    } else {
      $$renderer2.push("<!--[!-->");
      if (jobRequests.length === 0) {
        $$renderer2.push("<!--[-->");
        $$renderer2.push(`<div class="empty-state"><div class="empty-state-icon"><svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="20" height="14" x="2" y="7" rx="2" ry="2"></rect><path d="M16 21V5a2 2 0 0 0-2-2h-4a2 2 0 0 0-2 2v16"></path></svg></div> <p>Keine Anfragen gefunden</p> <a href="/jobrequests/new" class="btn btn-primary mt-4">Erste Anfrage anlegen</a></div>`);
      } else {
        $$renderer2.push("<!--[!-->");
        $$renderer2.push(`<table class="table"><thead><tr><th>Titel</th><th>Firma</th><th>Ort</th><th>Status</th><th>Kandidaten</th><th>Deadline</th><th>Erstellt</th></tr></thead><tbody><!--[-->`);
        const each_array = ensure_array_like(jobRequests);
        for (let $$index = 0, $$length = each_array.length; $$index < $$length; $$index++) {
          let request = each_array[$$index];
          $$renderer2.push(`<tr><td><span class="font-medium">${escape_html(request.title)}</span></td><td>${escape_html(request.companyName || "-")}</td><td>${escape_html(request.location || "-")}</td><td><span${attr_class(`badge ${stringify(getStatusBadgeClass(request.status))}`, "svelte-13p0ury")}>${escape_html(getStatusLabel(request.status))}</span></td><td>${escape_html(request.candidateCount)}</td><td class="text-muted">${escape_html(formatDate(request.deadline))}</td><td class="text-muted">${escape_html(formatDate(request.createdAt))}</td></tr>`);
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
