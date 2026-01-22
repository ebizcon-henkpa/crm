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
    let persons = [];
    let isLoading = true;
    let search = "";
    let typeFilter = "";
    let consentFilter = "";
    async function loadPersons() {
      isLoading = true;
      try {
        let url = "/api/persons?pageSize=50";
        if (typeFilter) ;
        if (consentFilter) ;
        if (search) ;
        persons = await api.get(url);
      } catch (error) {
        console.error("Failed to load persons:", error);
      } finally {
        isLoading = false;
      }
    }
    function formatDate(dateString) {
      return new Date(dateString).toLocaleDateString("de-DE");
    }
    function getConsentBadgeClass(status) {
      switch (status) {
        case "Granted":
          return "badge-success";
        case "Pending":
          return "badge-warning";
        case "Denied":
          return "badge-danger";
        default:
          return "badge-secondary";
      }
    }
    function getTypeBadgeClass(type) {
      return type === "Kandidat" ? "badge-info" : "badge-secondary";
    }
    function getConsentLabel(status) {
      switch (status) {
        case "Granted":
          return "Erteilt";
        case "Pending":
          return "Ausstehend";
        case "Denied":
          return "Abgelehnt";
        case "Expired":
          return "Abgelaufen";
        default:
          return status;
      }
    }
    $$renderer2.push(`<div class="persons-page svelte-1aro8zh"><header class="page-header"><h1 class="page-title">Personen</h1> <a href="/persons/new" class="btn btn-primary"><svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"></path><path d="M12 5v14"></path></svg> Neue Person</a></header> <div class="filters card svelte-1aro8zh"><div class="filters-row svelte-1aro8zh"><div class="search-input svelte-1aro8zh"><svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="svelte-1aro8zh"><circle cx="11" cy="11" r="8"></circle><path d="m21 21-4.3-4.3"></path></svg> <input type="text" class="form-input svelte-1aro8zh" placeholder="Suchen nach Name, E-Mail, Firma..."${attr("value", search)}/></div> `);
    $$renderer2.select(
      {
        class: "form-select",
        value: typeFilter,
        onchange: loadPersons
      },
      ($$renderer3) => {
        $$renderer3.option({ value: "" }, ($$renderer4) => {
          $$renderer4.push(`Alle Typen`);
        });
        $$renderer3.option({ value: "Kandidat" }, ($$renderer4) => {
          $$renderer4.push(`Kandidaten`);
        });
        $$renderer3.option({ value: "Ansprechpartner" }, ($$renderer4) => {
          $$renderer4.push(`Ansprechpartner`);
        });
      },
      "svelte-1aro8zh"
    );
    $$renderer2.push(` `);
    $$renderer2.select(
      {
        class: "form-select",
        value: consentFilter,
        onchange: loadPersons
      },
      ($$renderer3) => {
        $$renderer3.option({ value: "" }, ($$renderer4) => {
          $$renderer4.push(`Alle Einwilligungen`);
        });
        $$renderer3.option({ value: "Granted" }, ($$renderer4) => {
          $$renderer4.push(`Erteilt`);
        });
        $$renderer3.option({ value: "Pending" }, ($$renderer4) => {
          $$renderer4.push(`Ausstehend`);
        });
        $$renderer3.option({ value: "Denied" }, ($$renderer4) => {
          $$renderer4.push(`Abgelehnt`);
        });
      },
      "svelte-1aro8zh"
    );
    $$renderer2.push(` <button class="btn btn-secondary">Suchen</button></div></div> <div class="card">`);
    if (isLoading) {
      $$renderer2.push("<!--[-->");
      $$renderer2.push(`<div class="loading svelte-1aro8zh">Laden...</div>`);
    } else {
      $$renderer2.push("<!--[!-->");
      if (persons.length === 0) {
        $$renderer2.push("<!--[-->");
        $$renderer2.push(`<div class="empty-state"><div class="empty-state-icon"><svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"></path><circle cx="9" cy="7" r="4"></circle><path d="M22 21v-2a4 4 0 0 0-3-3.87"></path><path d="M16 3.13a4 4 0 0 1 0 7.75"></path></svg></div> <p>Keine Personen gefunden</p> <a href="/persons/new" class="btn btn-primary mt-4">Erste Person anlegen</a></div>`);
      } else {
        $$renderer2.push("<!--[!-->");
        $$renderer2.push(`<table class="table"><thead><tr><th>Name</th><th>E-Mail</th><th>Firma</th><th>Typ</th><th>Einwilligung</th><th>Erstellt</th></tr></thead><tbody><!--[-->`);
        const each_array = ensure_array_like(persons);
        for (let $$index = 0, $$length = each_array.length; $$index < $$length; $$index++) {
          let person = each_array[$$index];
          $$renderer2.push(`<tr><td><span class="font-medium">${escape_html(person.fullName)}</span> `);
          if (person.position) {
            $$renderer2.push("<!--[-->");
            $$renderer2.push(`<br/><span class="text-xs text-muted">${escape_html(person.position)}</span>`);
          } else {
            $$renderer2.push("<!--[!-->");
          }
          $$renderer2.push(`<!--]--></td><td>${escape_html(person.email)}</td><td>${escape_html(person.companyName || "-")}</td><td><span${attr_class(`badge ${stringify(getTypeBadgeClass(person.type))}`, "svelte-1aro8zh")}>${escape_html(person.type)}</span></td><td><span${attr_class(`badge ${stringify(getConsentBadgeClass(person.consentStatus))}`, "svelte-1aro8zh")}>${escape_html(getConsentLabel(person.consentStatus))}</span></td><td class="text-muted">${escape_html(formatDate(person.createdAt))}</td></tr>`);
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
