const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5134';

interface RequestOptions {
	method?: string;
	body?: unknown;
	headers?: Record<string, string>;
}

class ApiClient {
	private baseUrl: string;
	private token: string | null = null;

	constructor(baseUrl: string) {
		this.baseUrl = baseUrl;
		if (typeof window !== 'undefined') {
			this.token = localStorage.getItem('token');
		}
	}

	setToken(token: string | null) {
		this.token = token;
		if (typeof window !== 'undefined') {
			if (token) {
				localStorage.setItem('token', token);
			} else {
				localStorage.removeItem('token');
			}
		}
	}

	getToken(): string | null {
		return this.token;
	}

	async request<T>(endpoint: string, options: RequestOptions = {}): Promise<T> {
		const { method = 'GET', body, headers = {} } = options;

		const requestHeaders: Record<string, string> = {
			'Content-Type': 'application/json',
			...headers
		};

		if (this.token) {
			requestHeaders['Authorization'] = `Bearer ${this.token}`;
		}

		const response = await fetch(`${this.baseUrl}${endpoint}`, {
			method,
			headers: requestHeaders,
			body: body ? JSON.stringify(body) : undefined
		});

		if (response.status === 401) {
			this.setToken(null);
			if (typeof window !== 'undefined') {
				window.location.href = '/login';
			}
			throw new Error('Unauthorized');
		}

		if (!response.ok) {
			const error = await response.json().catch(() => ({ message: 'Ein Fehler ist aufgetreten' }));
			throw new Error(error.message || `HTTP ${response.status}`);
		}

		if (response.status === 204) {
			return undefined as T;
		}

		return response.json();
	}

	get<T>(endpoint: string): Promise<T> {
		return this.request<T>(endpoint);
	}

	post<T>(endpoint: string, body: unknown): Promise<T> {
		return this.request<T>(endpoint, { method: 'POST', body });
	}

	put<T>(endpoint: string, body: unknown): Promise<T> {
		return this.request<T>(endpoint, { method: 'PUT', body });
	}

	delete<T>(endpoint: string): Promise<T> {
		return this.request<T>(endpoint, { method: 'DELETE' });
	}
}

export const api = new ApiClient(API_BASE_URL);
