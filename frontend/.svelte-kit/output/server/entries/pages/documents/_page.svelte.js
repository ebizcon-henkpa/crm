import { w as ensure_array_like, x as attr_class, y as stringify } from "../../../chunks/index2.js";
import { a as api } from "../../../chunks/client.js";
import { e as escape_html } from "../../../chunks/escaping.js";
import { a as attr } from "../../../chunks/attributes.js";
function _page($$renderer, $$props) {
  $$renderer.component(($$renderer2) => {
    let documents = [];
    let isLoading = true;
    let typeFilter = "";
    async function loadDocuments() {
      isLoading = true;
      try {
        let url = "/api/documents?pageSize=50";
        if (typeFilter) ;
        documents = await api.get(url);
      } catch (error) {
        console.error("Failed to load documents:", error);
      } finally {
        isLoading = false;
      }
    }
    function formatDate(dateString) {
      return new Date(dateString).toLocaleDateString("de-DE");
    }
    function getTypeBadgeClass(type) {
      switch (type) {
        case "Vertrag":
          return "badge-info";
        case "Angebot":
          return "badge-warning";
        case "Rechnung":
          return "badge-success";
        case "Lebenslauf":
          return "badge-primary";
        case "Zeugnis":
          return "badge-secondary";
        default:
          return "badge-secondary";
      }
    }
    $$renderer2.push(`<div class="documents-page svelte-220hbx"><header class="page-header"><h1 class="page-title">Dokumente</h1> <a href="/documents/new" class="btn btn-primary"><svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"></path><path d="M12 5v14"></path></svg> Neues Dokument</a></header> <div class="filters card svelte-220hbx"><div class="filters-row svelte-220hbx">`);
    $$renderer2.select(
      {
        class: "form-select",
        value: typeFilter,
        onchange: loadDocuments
      },
      ($$renderer3) => {
        $$renderer3.option({ value: "" }, ($$renderer4) => {
          $$renderer4.push(`Alle Typen`);
        });
        $$renderer3.option({ value: "Vertrag" }, ($$renderer4) => {
          $$renderer4.push(`Vertrag`);
        });
        $$renderer3.option({ value: "Angebot" }, ($$renderer4) => {
          $$renderer4.push(`Angebot`);
        });
        $$renderer3.option({ value: "Rechnung" }, ($$renderer4) => {
          $$renderer4.push(`Rechnung`);
        });
        $$renderer3.option({ value: "Lebenslauf" }, ($$renderer4) => {
          $$renderer4.push(`Lebenslauf`);
        });
        $$renderer3.option({ value: "Zeugnis" }, ($$renderer4) => {
          $$renderer4.push(`Zeugnis`);
        });
        $$renderer3.option({ value: "Sonstiges" }, ($$renderer4) => {
          $$renderer4.push(`Sonstiges`);
        });
      },
      "svelte-220hbx"
    );
    $$renderer2.push(`</div></div> <div class="card">`);
    if (isLoading) {
      $$renderer2.push("<!--[-->");
      $$renderer2.push(`<div class="loading svelte-220hbx">Laden...</div>`);
    } else {
      $$renderer2.push("<!--[!-->");
      if (documents.length === 0) {
        $$renderer2.push("<!--[-->");
        $$renderer2.push(`<div class="empty-state"><div class="empty-state-icon"><svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"></path><polyline points="14 2 14 8 20 8"></polyline><line x1="16" y1="13" x2="8" y2="13"></line><line x1="16" y1="17" x2="8" y2="17"></line><polyline points="10 9 9 9 8 9"></polyline></svg></div> <p>Keine Dokumente gefunden</p> <a href="/documents/new" class="btn btn-primary mt-4">Erstes Dokument anlegen</a></div>`);
      } else {
        $$renderer2.push("<!--[!-->");
        $$renderer2.push(`<table class="table"><thead><tr><th>Name</th><th>Typ</th><th>Firma</th><th>Person</th><th>SharePoint</th><th>Erstellt</th></tr></thead><tbody><!--[-->`);
        const each_array = ensure_array_like(documents);
        for (let $$index = 0, $$length = each_array.length; $$index < $$length; $$index++) {
          let doc = each_array[$$index];
          $$renderer2.push(`<tr><td><span class="font-medium">${escape_html(doc.name)}</span></td><td><span${attr_class(`badge ${stringify(getTypeBadgeClass(doc.type))}`, "svelte-220hbx")}>${escape_html(doc.type)}</span></td><td>${escape_html(doc.companyName || "-")}</td><td>${escape_html(doc.personName || "-")}</td><td>`);
          if (doc.sharePointUrl) {
            $$renderer2.push("<!--[-->");
            $$renderer2.push(`<a${attr("href", doc.sharePointUrl)} target="_blank" rel="noopener noreferrer" class="link svelte-220hbx"><svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M18 13v6a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h6"></path><polyline points="15 3 21 3 21 9"></polyline><line x1="10" y1="14" x2="21" y2="3"></line></svg> Öffnen</a>`);
          } else {
            $$renderer2.push("<!--[!-->");
            $$renderer2.push(`-`);
          }
          $$renderer2.push(`<!--]--></td><td class="text-muted">${escape_html(formatDate(doc.createdAt))}</td></tr>`);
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
