import { a as attr } from "../../../../chunks/attributes.js";
import { e as escape_html } from "../../../../chunks/escaping.js";
import "@sveltejs/kit/internal";
import "../../../../chunks/exports.js";
import "../../../../chunks/utils.js";
import "@sveltejs/kit/internal/server";
import "../../../../chunks/state.svelte.js";
import "../../../../chunks/client.js";
function _page($$renderer, $$props) {
  $$renderer.component(($$renderer2) => {
    let isLoading = false;
    let formData = {
      name: "",
      type: "Interessent",
      street: "",
      city: "",
      postalCode: "",
      country: "Deutschland",
      phone: "",
      email: "",
      website: "",
      industry: "",
      employeeCount: void 0,
      sharePointFolderUrl: "",
      notes: ""
    };
    $$renderer2.push(`<div class="new-company-page svelte-1ggdpnh"><header class="page-header"><h1 class="page-title">Neue Firma anlegen</h1></header> <form class="card"><div class="card-body">`);
    {
      $$renderer2.push("<!--[!-->");
    }
    $$renderer2.push(`<!--]--> <div class="form-section svelte-1ggdpnh"><h2 class="form-section-title svelte-1ggdpnh">Grunddaten</h2> <div class="form-row svelte-1ggdpnh"><div class="form-group"><label class="form-label" for="name">Firmenname *</label> <input type="text" id="name" class="form-input"${attr("value", formData.name)} required/></div> <div class="form-group"><label class="form-label" for="type">Typ *</label> `);
    $$renderer2.select(
      {
        id: "type",
        class: "form-select",
        value: formData.type,
        required: true
      },
      ($$renderer3) => {
        $$renderer3.option({ value: "Interessent" }, ($$renderer4) => {
          $$renderer4.push(`Interessent`);
        });
        $$renderer3.option({ value: "Kunde" }, ($$renderer4) => {
          $$renderer4.push(`Kunde`);
        });
      }
    );
    $$renderer2.push(`</div></div> <div class="form-row svelte-1ggdpnh"><div class="form-group"><label class="form-label" for="industry">Branche</label> <input type="text" id="industry" class="form-input"${attr("value", formData.industry)} placeholder="z.B. IT, Automotive, Finanzen"/></div> <div class="form-group"><label class="form-label" for="employeeCount">Mitarbeiteranzahl</label> <input type="number" id="employeeCount" class="form-input"${attr("value", formData.employeeCount)} min="1"/></div></div></div> <div class="form-section svelte-1ggdpnh"><h2 class="form-section-title svelte-1ggdpnh">Adresse</h2> <div class="form-group"><label class="form-label" for="street">Straße</label> <input type="text" id="street" class="form-input"${attr("value", formData.street)}/></div> <div class="form-row svelte-1ggdpnh"><div class="form-group"><label class="form-label" for="postalCode">PLZ</label> <input type="text" id="postalCode" class="form-input"${attr("value", formData.postalCode)}/></div> <div class="form-group"><label class="form-label" for="city">Ort</label> <input type="text" id="city" class="form-input"${attr("value", formData.city)}/></div> <div class="form-group"><label class="form-label" for="country">Land</label> <input type="text" id="country" class="form-input"${attr("value", formData.country)}/></div></div></div> <div class="form-section svelte-1ggdpnh"><h2 class="form-section-title svelte-1ggdpnh">Kontaktdaten</h2> <div class="form-row svelte-1ggdpnh"><div class="form-group"><label class="form-label" for="phone">Telefon</label> <input type="tel" id="phone" class="form-input"${attr("value", formData.phone)}/></div> <div class="form-group"><label class="form-label" for="email">E-Mail</label> <input type="email" id="email" class="form-input"${attr("value", formData.email)}/></div></div> <div class="form-group"><label class="form-label" for="website">Website</label> <input type="url" id="website" class="form-input"${attr("value", formData.website)} placeholder="https://..."/></div></div> <div class="form-section svelte-1ggdpnh"><h2 class="form-section-title svelte-1ggdpnh">SharePoint</h2> <div class="form-group"><label class="form-label" for="sharePoint">SharePoint Ordner URL</label> <input type="url" id="sharePoint" class="form-input"${attr("value", formData.sharePointFolderUrl)} placeholder="https://..."/></div></div> <div class="form-section svelte-1ggdpnh"><h2 class="form-section-title svelte-1ggdpnh">Notizen</h2> <div class="form-group"><textarea id="notes" class="form-textarea" rows="4">`);
    const $$body = escape_html(formData.notes);
    if ($$body) {
      $$renderer2.push(`${$$body}`);
    }
    $$renderer2.push(`</textarea></div></div> <div class="form-actions svelte-1ggdpnh"><a href="/companies" class="btn btn-secondary">Abbrechen</a> <button type="submit" class="btn btn-primary"${attr("disabled", isLoading, true)}>`);
    {
      $$renderer2.push("<!--[!-->");
      $$renderer2.push(`Firma anlegen`);
    }
    $$renderer2.push(`<!--]--></button></div></div></form></div>`);
  });
}
export {
  _page as default
};
