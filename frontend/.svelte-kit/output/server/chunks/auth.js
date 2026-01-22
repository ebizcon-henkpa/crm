import { w as writable } from "./index.js";
import { a as api } from "./client.js";
function createAuthStore() {
  const { subscribe, set, update } = writable({
    user: null,
    isAuthenticated: false,
    isLoading: true
  });
  return {
    subscribe,
    async init() {
      const token = api.getToken();
      if (token) {
        try {
          const user = await api.get("/api/users/me");
          set({ user, isAuthenticated: true, isLoading: false });
        } catch {
          api.setToken(null);
          set({ user: null, isAuthenticated: false, isLoading: false });
        }
      } else {
        set({ user: null, isAuthenticated: false, isLoading: false });
      }
    },
    async login(email, password) {
      const response = await api.post("/api/auth/login", {
        email,
        password
      });
      api.setToken(response.token);
      set({ user: response.user, isAuthenticated: true, isLoading: false });
      return response.user;
    },
    logout() {
      api.setToken(null);
      set({ user: null, isAuthenticated: false, isLoading: false });
    },
    setUser(user) {
      update((state) => ({ ...state, user }));
    }
  };
}
createAuthStore();
