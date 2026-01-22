<script lang="ts">
	import { onMount } from 'svelte';
	import { goto } from '$app/navigation';
	import { api } from '$lib/api/client';
	import type { PersonListItem, PersonType, ConsentStatus } from '$lib/api/types';

	let persons = $state<PersonListItem[]>([]);
	let isLoading = $state(true);
	let search = $state('');
	let typeFilter = $state<PersonType | ''>('');
	let consentFilter = $state<ConsentStatus | ''>('');

	onMount(async () => {
		await loadPersons();
	});

	async function loadPersons() {
		isLoading = true;
		try {
			let url = '/api/persons?pageSize=50';
			if (typeFilter) url += `&type=${typeFilter}`;
			if (consentFilter) url += `&consentStatus=${consentFilter}`;
			if (search) url += `&search=${encodeURIComponent(search)}`;
			
			persons = await api.get<PersonListItem[]>(url);
		} catch (error) {
			console.error('Failed to load persons:', error);
		} finally {
			isLoading = false;
		}
	}

	function handleSearch() {
		loadPersons();
	}

	function formatDate(dateString: string): string {
		return new Date(dateString).toLocaleDateString('de-DE');
	}

	function getConsentBadgeClass(status: string): string {
		switch (status) {
			case 'Granted': return 'badge-success';
			case 'Pending': return 'badge-warning';
			case 'Denied': return 'badge-danger';
			default: return 'badge-secondary';
		}
	}

	function getTypeBadgeClass(type: string): string {
		return type === 'Kandidat' ? 'badge-info' : 'badge-secondary';
	}

	function getConsentLabel(status: string): string {
		switch (status) {
			case 'Granted': return 'Erteilt';
			case 'Pending': return 'Ausstehend';
			case 'Denied': return 'Abgelehnt';
			case 'Expired': return 'Abgelaufen';
			default: return status;
		}
	}
</script>

<div class="persons-page">
	<header class="page-header">
		<h1 class="page-title">Personen</h1>
		<a href="/persons/new" class="btn btn-primary">
			<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
			Neue Person
		</a>
	</header>

	<div class="filters card">
		<div class="filters-row">
			<div class="search-input">
				<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="11" cy="11" r="8"/><path d="m21 21-4.3-4.3"/></svg>
				<input
					type="text"
					class="form-input"
					placeholder="Suchen nach Name, E-Mail, Firma..."
					bind:value={search}
					onkeydown={(e) => e.key === 'Enter' && handleSearch()}
				/>
			</div>

			<select class="form-select" bind:value={typeFilter} onchange={loadPersons}>
				<option value="">Alle Typen</option>
				<option value="Kandidat">Kandidaten</option>
				<option value="Ansprechpartner">Ansprechpartner</option>
			</select>

			<select class="form-select" bind:value={consentFilter} onchange={loadPersons}>
				<option value="">Alle Einwilligungen</option>
				<option value="Granted">Erteilt</option>
				<option value="Pending">Ausstehend</option>
				<option value="Denied">Abgelehnt</option>
			</select>

			<button class="btn btn-secondary" onclick={handleSearch}>
				Suchen
			</button>
		</div>
	</div>

	<div class="card">
		{#if isLoading}
			<div class="loading">Laden...</div>
		{:else if persons.length === 0}
			<div class="empty-state">
				<div class="empty-state-icon">
					<svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>
				</div>
				<p>Keine Personen gefunden</p>
				<a href="/persons/new" class="btn btn-primary mt-4">Erste Person anlegen</a>
			</div>
		{:else}
			<table class="table">
				<thead>
					<tr>
						<th>Name</th>
						<th>E-Mail</th>
						<th>Firma</th>
						<th>Typ</th>
						<th>Einwilligung</th>
						<th>Erstellt</th>
					</tr>
				</thead>
				<tbody>
					{#each persons as person}
						<tr onclick={() => goto(`/persons/${person.id}`)}>
							<td>
								<span class="font-medium">{person.fullName}</span>
								{#if person.position}
									<br><span class="text-xs text-muted">{person.position}</span>
								{/if}
							</td>
							<td>{person.email}</td>
							<td>{person.companyName || '-'}</td>
							<td>
								<span class="badge {getTypeBadgeClass(person.type)}">{person.type}</span>
							</td>
							<td>
								<span class="badge {getConsentBadgeClass(person.consentStatus)}">
									{getConsentLabel(person.consentStatus)}
								</span>
							</td>
							<td class="text-muted">{formatDate(person.createdAt)}</td>
						</tr>
					{/each}
				</tbody>
			</table>
		{/if}
	</div>
</div>

<style>
	.persons-page {
		max-width: 1400px;
		margin: 0 auto;
	}

	.filters {
		margin-bottom: 1.5rem;
		padding: 1rem;
	}

	.filters-row {
		display: flex;
		gap: 1rem;
		align-items: center;
	}

	.search-input {
		flex: 1;
		position: relative;
	}

	.search-input svg {
		position: absolute;
		left: 0.75rem;
		top: 50%;
		transform: translateY(-50%);
		color: var(--color-text-muted);
	}

	.search-input input {
		padding-left: 2.5rem;
	}

	.form-select {
		width: auto;
		min-width: 150px;
	}

	.loading {
		text-align: center;
		padding: 3rem;
		color: var(--color-text-muted);
	}
</style>
