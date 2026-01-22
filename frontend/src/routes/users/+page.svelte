<script lang="ts">
	import { onMount } from 'svelte';
	import { api } from '$lib/api/client';
	import type { User, UserRole } from '$lib/api/types';
	import { auth } from '$lib/stores/auth';

	let users = $state<User[]>([]);
	let isLoading = $state(true);
	let showCreateModal = $state(false);
	let error = $state('');

	let newUser = $state({
		email: '',
		firstName: '',
		lastName: '',
		password: '',
		role: 'Berater' as UserRole,
		visibility: 'OwnOnly' as 'OwnOnly' | 'Team' | 'All'
	});

	onMount(async () => {
		await loadUsers();
	});

	async function loadUsers() {
		isLoading = true;
		try {
			users = await api.get<User[]>('/api/users');
		} catch (err) {
			console.error('Failed to load users:', err);
		} finally {
			isLoading = false;
		}
	}

	async function createUser(e: Event) {
		e.preventDefault();
		error = '';
		
		try {
			await api.post('/api/auth/register', newUser);
			showCreateModal = false;
			newUser = {
				email: '',
				firstName: '',
				lastName: '',
				password: '',
				role: 'Berater',
				visibility: 'OwnOnly'
			};
			await loadUsers();
		} catch (err) {
			error = err instanceof Error ? err.message : 'Fehler beim Erstellen';
		}
	}

	function formatDate(dateString: string): string {
		return new Date(dateString).toLocaleDateString('de-DE');
	}

	function getRoleBadgeClass(role: string): string {
		switch (role) {
			case 'Administrator': return 'badge-danger';
			case 'Berater': return 'badge-info';
			case 'Assistenz': return 'badge-secondary';
			default: return 'badge-secondary';
		}
	}

	function getVisibilityLabel(visibility: string): string {
		switch (visibility) {
			case 'OwnOnly': return 'Nur eigene';
			case 'Team': return 'Team';
			case 'All': return 'Alle';
			default: return visibility;
		}
	}
</script>

<div class="users-page">
	<header class="page-header">
		<h1 class="page-title">Benutzer</h1>
		<button class="btn btn-primary" onclick={() => showCreateModal = true}>
			<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
			Neuer Benutzer
		</button>
	</header>

	<div class="card">
		{#if isLoading}
			<div class="loading">Laden...</div>
		{:else if users.length === 0}
			<div class="empty-state">
				<div class="empty-state-icon">
					<svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>
				</div>
				<p>Keine Benutzer gefunden</p>
			</div>
		{:else}
			<table class="table">
				<thead>
					<tr>
						<th>Name</th>
						<th>E-Mail</th>
						<th>Rolle</th>
						<th>Sichtbarkeit</th>
						<th>Status</th>
						<th>Erstellt</th>
					</tr>
				</thead>
				<tbody>
					{#each users as user}
						<tr>
							<td>
								<span class="font-medium">{user.firstName} {user.lastName}</span>
							</td>
							<td>{user.email}</td>
							<td>
								<span class="badge {getRoleBadgeClass(user.role)}">{user.role}</span>
							</td>
							<td>{getVisibilityLabel(user.visibility)}</td>
							<td>
								{#if user.isActive}
									<span class="badge badge-success">Aktiv</span>
								{:else}
									<span class="badge badge-secondary">Inaktiv</span>
								{/if}
							</td>
							<td class="text-muted">{formatDate(user.createdAt)}</td>
						</tr>
					{/each}
				</tbody>
			</table>
		{/if}
	</div>
</div>

{#if showCreateModal}
	<div class="modal-overlay" onclick={() => showCreateModal = false}>
		<div class="modal" onclick={(e) => e.stopPropagation()}>
			<div class="modal-header">
				<h2>Neuer Benutzer</h2>
				<button class="modal-close" onclick={() => showCreateModal = false}>&times;</button>
			</div>
			<form onsubmit={createUser}>
				<div class="modal-body">
					{#if error}
						<div class="error-message mb-4">{error}</div>
					{/if}

					<div class="form-row">
						<div class="form-group">
							<label class="form-label" for="firstName">Vorname *</label>
							<input type="text" id="firstName" class="form-input" bind:value={newUser.firstName} required />
						</div>
						<div class="form-group">
							<label class="form-label" for="lastName">Nachname *</label>
							<input type="text" id="lastName" class="form-input" bind:value={newUser.lastName} required />
						</div>
					</div>

					<div class="form-group">
						<label class="form-label" for="email">E-Mail *</label>
						<input type="email" id="email" class="form-input" bind:value={newUser.email} required />
					</div>

					<div class="form-group">
						<label class="form-label" for="password">Passwort *</label>
						<input type="password" id="password" class="form-input" bind:value={newUser.password} required minlength="6" />
					</div>

					<div class="form-row">
						<div class="form-group">
							<label class="form-label" for="role">Rolle *</label>
							<select id="role" class="form-select" bind:value={newUser.role} required>
								<option value="Administrator">Administrator</option>
								<option value="Berater">Berater</option>
								<option value="Assistenz">Assistenz</option>
							</select>
						</div>
						<div class="form-group">
							<label class="form-label" for="visibility">Sichtbarkeit *</label>
							<select id="visibility" class="form-select" bind:value={newUser.visibility} required>
								<option value="OwnOnly">Nur eigene</option>
								<option value="Team">Team</option>
								<option value="All">Alle</option>
							</select>
						</div>
					</div>
				</div>
				<div class="modal-footer">
					<button type="button" class="btn btn-secondary" onclick={() => showCreateModal = false}>Abbrechen</button>
					<button type="submit" class="btn btn-primary">Benutzer anlegen</button>
				</div>
			</form>
		</div>
	</div>
{/if}

<style>
	.users-page {
		max-width: 1400px;
		margin: 0 auto;
	}

	.loading {
		text-align: center;
		padding: 3rem;
		color: var(--color-text-muted);
	}

	.modal-overlay {
		position: fixed;
		top: 0;
		left: 0;
		right: 0;
		bottom: 0;
		background-color: rgba(0, 0, 0, 0.5);
		display: flex;
		align-items: center;
		justify-content: center;
		z-index: 1000;
	}

	.modal {
		background-color: var(--color-bg-card);
		border-radius: var(--radius-lg);
		box-shadow: var(--shadow-lg);
		width: 100%;
		max-width: 500px;
		max-height: 90vh;
		overflow-y: auto;
	}

	.modal-header {
		display: flex;
		align-items: center;
		justify-content: space-between;
		padding: 1rem 1.5rem;
		border-bottom: 1px solid var(--color-border);
	}

	.modal-header h2 {
		font-size: 1.125rem;
		font-weight: 600;
		margin: 0;
	}

	.modal-close {
		background: none;
		border: none;
		font-size: 1.5rem;
		cursor: pointer;
		color: var(--color-text-muted);
		line-height: 1;
	}

	.modal-body {
		padding: 1.5rem;
	}

	.modal-footer {
		display: flex;
		justify-content: flex-end;
		gap: 0.75rem;
		padding: 1rem 1.5rem;
		border-top: 1px solid var(--color-border);
	}

	.form-row {
		display: grid;
		grid-template-columns: 1fr 1fr;
		gap: 1rem;
	}

	.error-message {
		background-color: #fee2e2;
		color: #991b1b;
		padding: 0.75rem 1rem;
		border-radius: var(--radius-md);
	}
</style>
