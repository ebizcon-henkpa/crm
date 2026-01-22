const API_BASE_URL = "http://localhost:5000";
class ApiClient {
  baseUrl;
  token = null;
  constructor(baseUrl) {
    this.baseUrl = baseUrl;
    if (typeof window !== "undefined") {
      this.token = localStorage.getItem("token");
    }
  }
  setToken(token) {
    this.token = token;
    if (typeof window !== "undefined") {
      if (token) {
        localStorage.setItem("token", token);
      } else {
        localStorage.removeItem("token");
      }
    }
  }
  getToken() {
    return this.token;
  }
  async request(endpoint, options = {}) {
    const { method = "GET", body, headers = {} } = options;
    const requestHeaders = {
      "Content-Type": "application/json",
      ...headers
    };
    if (this.token) {
      requestHeaders["Authorization"] = `Bearer ${this.token}`;
    }
    const response = await fetch(`${this.baseUrl}${endpoint}`, {
      method,
      headers: requestHeaders,
      body: body ? JSON.stringify(body) : void 0
    });
    if (response.status === 401) {
      this.setToken(null);
      if (typeof window !== "undefined") {
        window.location.href = "/login";
      }
      throw new Error("Unauthorized");
    }
    if (!response.ok) {
      const error = await response.json().catch(() => ({ message: "Ein Fehler ist aufgetreten" }));
      throw new Error(error.message || `HTTP ${response.status}`);
    }
    if (response.status === 204) {
      return void 0;
    }
    return response.json();
  }
  get(endpoint) {
    return this.request(endpoint);
  }
  post(endpoint, body) {
    return this.request(endpoint, { method: "POST", body });
  }
  put(endpoint, body) {
    return this.request(endpoint, { method: "PUT", body });
  }
  delete(endpoint) {
    return this.request(endpoint, { method: "DELETE" });
  }
}
const api = new ApiClient(API_BASE_URL);
export {
  api as a
};
