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
      email: "",
      firstName: "",
      lastName: "",
      phone: "",
      mobile: "",
      position: "",
      type: "Kandidat",
      companyId: void 0,
      notes: "",
      linkedInUrl: "",
      xingUrl: ""
    };
    let tagsInput = "";
    $$renderer2.push(`<div class="new-person-page svelte-1y2xhyw"><header class="page-header"><h1 class="page-title">Neue Person anlegen</h1></header> <form class="card"><div class="card-body">`);
    {
      $$renderer2.push("<!--[!-->");
    }
    $$renderer2.push(`<!--]--> <div class="form-section svelte-1y2xhyw"><h2 class="form-section-title svelte-1y2xhyw">Grunddaten</h2> <div class="form-row svelte-1y2xhyw"><div class="form-group"><label class="form-label" for="type">Typ *</label> `);
    $$renderer2.select(
      {
        id: "type",
        class: "form-select",
        value: formData.type,
        required: true
      },
      ($$renderer3) => {
        $$renderer3.option({ value: "Kandidat" }, ($$renderer4) => {
          $$renderer4.push(`Kandidat`);
        });
        $$renderer3.option({ value: "Ansprechpartner" }, ($$renderer4) => {
          $$renderer4.push(`Ansprechpartner`);
        });
      }
    );
    $$renderer2.push(`</div> <div class="form-group"><label class="form-label" for="company">Firma</label> `);
    $$renderer2.select(
      {
        id: "company",
        class: "form-select",
        value: formData.companyId
      },
      ($$renderer3) => {
        $$renderer3.option({ value: "" }, ($$renderer4) => {
          $$renderer4.push(`Keine Firma`);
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
    $$renderer2.push(`</div></div> <div class="form-row svelte-1y2xhyw"><div class="form-group"><label class="form-label" for="firstName">Vorname *</label> <input type="text" id="firstName" class="form-input"${attr("value", formData.firstName)} required/></div> <div class="form-group"><label class="form-label" for="lastName">Nachname *</label> <input type="text" id="lastName" class="form-input"${attr("value", formData.lastName)} required/></div></div> <div class="form-group"><label class="form-label" for="position">Position</label> <input type="text" id="position" class="form-input"${attr("value", formData.position)}/></div></div> <div class="form-section svelte-1y2xhyw"><h2 class="form-section-title svelte-1y2xhyw">Kontaktdaten</h2> <div class="form-group"><label class="form-label" for="email">E-Mail *</label> <input type="email" id="email" class="form-input"${attr("value", formData.email)} required/></div> <div class="form-row svelte-1y2xhyw"><div class="form-group"><label class="form-label" for="phone">Telefon</label> <input type="tel" id="phone" class="form-input"${attr("value", formData.phone)}/></div> <div class="form-group"><label class="form-label" for="mobile">Mobil</label> <input type="tel" id="mobile" class="form-input"${attr("value", formData.mobile)}/></div></div></div> <div class="form-section svelte-1y2xhyw"><h2 class="form-section-title svelte-1y2xhyw">Social Media</h2> <div class="form-row svelte-1y2xhyw"><div class="form-group"><label class="form-label" for="linkedIn">LinkedIn URL</label> <input type="url" id="linkedIn" class="form-input"${attr("value", formData.linkedInUrl)} placeholder="https://linkedin.com/in/..."/></div> <div class="form-group"><label class="form-label" for="xing">XING URL</label> <input type="url" id="xing" class="form-input"${attr("value", formData.xingUrl)} placeholder="https://xing.com/profile/..."/></div></div></div> <div class="form-section svelte-1y2xhyw"><h2 class="form-section-title svelte-1y2xhyw">Zusätzliche Informationen</h2> <div class="form-group"><label class="form-label" for="tags">Tags (kommagetrennt)</label> <input type="text" id="tags" class="form-input"${attr("value", tagsInput)} placeholder="z.B. Java, Senior, Remote"/></div> <div class="form-group"><label class="form-label" for="notes">Notizen</label> <textarea id="notes" class="form-textarea" rows="4">`);
    const $$body = escape_html(formData.notes);
    if ($$body) {
      $$renderer2.push(`${$$body}`);
    }
    $$renderer2.push(`</textarea></div></div> <div class="form-actions svelte-1y2xhyw"><a href="/persons" class="btn btn-secondary">Abbrechen</a> <button type="submit" class="btn btn-primary"${attr("disabled", isLoading, true)}>`);
    {
      $$renderer2.push("<!--[!-->");
      $$renderer2.push(`Person anlegen`);
    }
    $$renderer2.push(`<!--]--></button></div></div></form></div>`);
  });
}
export {
  _page as default
};
