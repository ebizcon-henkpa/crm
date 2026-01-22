import { w as ensure_array_like } from "../../../../chunks/index2.js";
import "@sveltejs/kit/internal";
import "../../../../chunks/exports.js";
import "../../../../chunks/utils.js";
import { a as attr } from "../../../../chunks/attributes.js";
import "@sveltejs/kit/internal/server";
import "../../../../chunks/state.svelte.js";
import "../../../../chunks/client.js";
import { e as escape_html } from "../../../../chunks/escaping.js";
function _page($$renderer, $$props) {
  $$renderer.component(($$renderer2) => {
    let companies = [];
    let isLoading = false;
    let formData = {
      title: "",
      description: "",
      companyId: "",
      location: "",
      remoteAllowed: false,
      salaryMin: void 0,
      salaryMax: void 0,
      requirements: "",
      benefits: "",
      startDate: void 0,
      deadline: void 0,
      positionsCount: 1,
      notes: ""
    };
    $$renderer2.push(`<div class="new-jobrequest-page svelte-yvdnsn"><header class="page-header"><h1 class="page-title">Neue Anfrage anlegen</h1></header> <form class="card"><div class="card-body">`);
    {
      $$renderer2.push("<!--[!-->");
    }
    $$renderer2.push(`<!--]--> <div class="form-section svelte-yvdnsn"><h2 class="form-section-title svelte-yvdnsn">Grunddaten</h2> <div class="form-group"><label class="form-label" for="title">Titel *</label> <input type="text" id="title" class="form-input"${attr("value", formData.title)} required placeholder="z.B. Senior Java Developer"/></div> <div class="form-group"><label class="form-label" for="company">Firma *</label> `);
    $$renderer2.select(
      {
        id: "company",
        class: "form-select",
        value: formData.companyId,
        required: true
      },
      ($$renderer3) => {
        $$renderer3.option({ value: "" }, ($$renderer4) => {
          $$renderer4.push(`Firma auswählen`);
        });
        $$renderer3.push(`<!--[-->`);
        const each_array = ensure_array_like(companies);
        for (let $$index = 0, $$length = each_array.length; $$index < $$length; $$index++) {
          let company = each_array[$$index];
          $$renderer3.option({ value: company.id }, ($$renderer4) => {
            $$renderer4.push(`${escape_html(company.name)}`);
          });
        }
        $$renderer3.push(`<!--]-->`);
      }
    );
    $$renderer2.push(`</div> <div class="form-group"><label class="form-label" for="description">Beschreibung</label> <textarea id="description" class="form-textarea" rows="4">`);
    const $$body = escape_html(formData.description);
    if ($$body) {
      $$renderer2.push(`${$$body}`);
    }
    $$renderer2.push(`</textarea></div></div> <div class="form-section svelte-yvdnsn"><h2 class="form-section-title svelte-yvdnsn">Standort &amp; Remote</h2> <div class="form-row svelte-yvdnsn"><div class="form-group"><label class="form-label" for="location">Standort</label> <input type="text" id="location" class="form-input"${attr("value", formData.location)} placeholder="z.B. München"/></div> <div class="form-group"><label class="form-label" for="remote">Remote möglich</label> <div class="checkbox-wrapper svelte-yvdnsn"><input type="checkbox" id="remote"${attr("checked", formData.remoteAllowed, true)} class="svelte-yvdnsn"/> <label for="remote">Ja, Remote-Arbeit ist möglich</label></div></div></div></div> <div class="form-section svelte-yvdnsn"><h2 class="form-section-title svelte-yvdnsn">Gehalt &amp; Positionen</h2> <div class="form-row svelte-yvdnsn"><div class="form-group"><label class="form-label" for="salaryMin">Gehalt von (EUR)</label> <input type="number" id="salaryMin" class="form-input"${attr("value", formData.salaryMin)} min="0" step="1000"/></div> <div class="form-group"><label class="form-label" for="salaryMax">Gehalt bis (EUR)</label> <input type="number" id="salaryMax" class="form-input"${attr("value", formData.salaryMax)} min="0" step="1000"/></div> <div class="form-group"><label class="form-label" for="positions">Anzahl Positionen</label> <input type="number" id="positions" class="form-input"${attr("value", formData.positionsCount)} min="1"/></div></div></div> <div class="form-section svelte-yvdnsn"><h2 class="form-section-title svelte-yvdnsn">Termine</h2> <div class="form-row svelte-yvdnsn"><div class="form-group"><label class="form-label" for="startDate">Startdatum</label> <input type="date" id="startDate" class="form-input"${attr("value", formData.startDate)}/></div> <div class="form-group"><label class="form-label" for="deadline">Deadline</label> <input type="date" id="deadline" class="form-input"${attr("value", formData.deadline)}/></div></div></div> <div class="form-section svelte-yvdnsn"><h2 class="form-section-title svelte-yvdnsn">Anforderungen &amp; Benefits</h2> <div class="form-group"><label class="form-label" for="requirements">Anforderungen</label> <textarea id="requirements" class="form-textarea" rows="4" placeholder="z.B. 5+ Jahre Java-Erfahrung, Spring Boot, Microservices...">`);
    const $$body_1 = escape_html(formData.requirements);
    if ($$body_1) {
      $$renderer2.push(`${$$body_1}`);
    }
    $$renderer2.push(`</textarea></div> <div class="form-group"><label class="form-label" for="benefits">Benefits</label> <textarea id="benefits" class="form-textarea" rows="4" placeholder="z.B. Flexible Arbeitszeiten, Home Office, Weiterbildung...">`);
    const $$body_2 = escape_html(formData.benefits);
    if ($$body_2) {
      $$renderer2.push(`${$$body_2}`);
    }
    $$renderer2.push(`</textarea></div></div> <div class="form-section svelte-yvdnsn"><h2 class="form-section-title svelte-yvdnsn">Notizen</h2> <div class="form-group"><textarea id="notes" class="form-textarea" rows="3">`);
    const $$body_3 = escape_html(formData.notes);
    if ($$body_3) {
      $$renderer2.push(`${$$body_3}`);
    }
    $$renderer2.push(`</textarea></div></div> <div class="form-actions svelte-yvdnsn"><a href="/jobrequests" class="btn btn-secondary">Abbrechen</a> <button type="submit" class="btn btn-primary"${attr("disabled", isLoading, true)}>`);
    {
      $$renderer2.push("<!--[!-->");
      $$renderer2.push(`Anfrage anlegen`);
    }
    $$renderer2.push(`<!--]--></button></div></div></form></div>`);
  });
}
export {
  _page as default
};
