import { writable } from 'svelte/store';
import type { User } from '$lib/api/types';
import { api } from '$lib/api/client';

interface AuthState {
	user: User | null;
	isAuthenticated: boolean;
	isLoading: boolean;
}

function createAuthStore() {
	const { subscribe, set, update } = writable<AuthState>({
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
					const user = await api.get<User>('/api/users/me');
					set({ user, isAuthenticated: true, isLoading: false });
				} catch {
					api.setToken(null);
					set({ user: null, isAuthenticated: false, isLoading: false });
				}
			} else {
				set({ user: null, isAuthenticated: false, isLoading: false });
			}
		},

		async login(email: string, password: string) {
			const response = await api.post<{ token: string; user: User }>('/api/auth/login', {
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

		setUser(user: User) {
			update(state => ({ ...state, user }));
		}
	};
}

export const auth = createAuthStore();
