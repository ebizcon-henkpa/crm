import { a as attr } from "../../../chunks/attributes.js";
import "@sveltejs/kit/internal";
import "../../../chunks/exports.js";
import "../../../chunks/utils.js";
import "@sveltejs/kit/internal/server";
import "../../../chunks/state.svelte.js";
import "../../../chunks/auth.js";
function _page($$renderer, $$props) {
  $$renderer.component(($$renderer2) => {
    let email = "";
    let password = "";
    let isLoading = false;
    $$renderer2.push(`<div class="login-page svelte-1x05zx6"><div class="login-card svelte-1x05zx6"><div class="login-header svelte-1x05zx6"><h1 class="login-title svelte-1x05zx6">CRM</h1> <p class="login-subtitle svelte-1x05zx6">Personaldienstleister</p></div> <form class="login-form svelte-1x05zx6">`);
    {
      $$renderer2.push("<!--[!-->");
    }
    $$renderer2.push(`<!--]--> <div class="form-group"><label class="form-label" for="email">E-Mail</label> <input type="email" id="email" class="form-input"${attr("value", email)} placeholder="name@firma.de" required${attr("disabled", isLoading, true)}/></div> <div class="form-group"><label class="form-label" for="password">Passwort</label> <input type="password" id="password" class="form-input"${attr("value", password)} placeholder="Passwort eingeben" required${attr("disabled", isLoading, true)}/></div> <button type="submit" class="btn btn-primary btn-lg w-full"${attr("disabled", isLoading, true)}>`);
    {
      $$renderer2.push("<!--[!-->");
      $$renderer2.push(`Anmelden`);
    }
    $$renderer2.push(`<!--]--></button></form> <div class="login-footer svelte-1x05zx6"><p class="text-sm text-muted">Demo-Zugangsdaten: admin@crm.local / admin123</p></div></div></div>`);
  });
}
export {
  _page as default
};
