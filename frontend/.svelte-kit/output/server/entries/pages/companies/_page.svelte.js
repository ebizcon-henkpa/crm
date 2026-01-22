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
    let companies = [];
    let isLoading = true;
    let search = "";
    let typeFilter = "";
    async function loadCompanies() {
      isLoading = true;
      try {
        let url = "/api/companies?pageSize=50";
        if (typeFilter) ;
        if (search) ;
        companies = await api.get(url);
      } catch (error) {
        console.error("Failed to load companies:", error);
      } finally {
        isLoading = false;
      }
    }
    function formatDate(dateString) {
      return new Date(dateString).toLocaleDateString("de-DE");
    }
    function getTypeBadgeClass(type) {
      return type === "Kunde" ? "badge-success" : "badge-info";
    }
    $$renderer2.push(`<div class="companies-page svelte-1n5mo3k"><header class="page-header"><h1 class="page-title">Firmen</h1> <a href="/companies/new" class="btn btn-primary"><svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"></path><path d="M12 5v14"></path></svg> Neue Firma</a></header> <div class="filters card svelte-1n5mo3k"><div class="filters-row svelte-1n5mo3k"><div class="search-input svelte-1n5mo3k"><svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="svelte-1n5mo3k"><circle cx="11" cy="11" r="8"></circle><path d="m21 21-4.3-4.3"></path></svg> <input type="text" class="form-input svelte-1n5mo3k" placeholder="Suchen nach Name, Ort, Branche..."${attr("value", search)}/></div> `);
    $$renderer2.select(
      {
        class: "form-select",
        value: typeFilter,
        onchange: loadCompanies
      },
      ($$renderer3) => {
        $$renderer3.option({ value: "" }, ($$renderer4) => {
          $$renderer4.push(`Alle Typen`);
        });
        $$renderer3.option({ value: "Kunde" }, ($$renderer4) => {
          $$renderer4.push(`Kunden`);
        });
        $$renderer3.option({ value: "Interessent" }, ($$renderer4) => {
          $$renderer4.push(`Interessenten`);
        });
      },
      "svelte-1n5mo3k"
    );
    $$renderer2.push(` <button class="btn btn-secondary">Suchen</button></div></div> <div class="card">`);
    if (isLoading) {
      $$renderer2.push("<!--[-->");
      $$renderer2.push(`<div class="loading svelte-1n5mo3k">Laden...</div>`);
    } else {
      $$renderer2.push("<!--[!-->");
      if (companies.length === 0) {
        $$renderer2.push("<!--[-->");
        $$renderer2.push(`<div class="empty-state"><div class="empty-state-icon"><svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="16" height="20" x="4" y="2" rx="2" ry="2"></rect><path d="M9 22v-4h6v4"></path><path d="M8 6h.01"></path><path d="M16 6h.01"></path><path d="M12 6h.01"></path><path d="M12 10h.01"></path><path d="M12 14h.01"></path><path d="M16 10h.01"></path><path d="M16 14h.01"></path><path d="M8 10h.01"></path><path d="M8 14h.01"></path></svg></div> <p>Keine Firmen gefunden</p> <a href="/companies/new" class="btn btn-primary mt-4">Erste Firma anlegen</a></div>`);
      } else {
        $$renderer2.push("<!--[!-->");
        $$renderer2.push(`<table class="table"><thead><tr><th>Name</th><th>Ort</th><th>Branche</th><th>Typ</th><th>Kontakte</th><th>Offene Anfragen</th><th>Erstellt</th></tr></thead><tbody><!--[-->`);
        const each_array = ensure_array_like(companies);
        for (let $$index = 0, $$length = each_array.length; $$index < $$length; $$index++) {
          let company = each_array[$$index];
          $$renderer2.push(`<tr><td><span class="font-medium">${escape_html(company.name)}</span></td><td>${escape_html(company.city || "-")}</td><td>${escape_html(company.industry || "-")}</td><td><span${attr_class(`badge ${stringify(getTypeBadgeClass(company.type))}`, "svelte-1n5mo3k")}>${escape_html(company.type)}</span></td><td>${escape_html(company.contactCount)}</td><td>${escape_html(company.openJobRequestCount)}</td><td class="text-muted">${escape_html(formatDate(company.createdAt))}</td></tr>`);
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
