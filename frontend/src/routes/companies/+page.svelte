<script lang="ts">
	import { onMount } from 'svelte';
	import { goto } from '$app/navigation';
	import { api } from '$lib/api/client';
	import type { CompanyListItem, CompanyType } from '$lib/api/types';

	let companies = $state<CompanyListItem[]>([]);
	let isLoading = $state(true);
	let search = $state('');
	let typeFilter = $state<CompanyType | ''>('');

	onMount(async () => {
		await loadCompanies();
	});

	async function loadCompanies() {
		isLoading = true;
		try {
			let url = '/api/companies?pageSize=50';
			if (typeFilter) url += `&type=${typeFilter}`;
			if (search) url += `&search=${encodeURIComponent(search)}`;
			
			companies = await api.get<CompanyListItem[]>(url);
		} catch (error) {
			console.error('Failed to load companies:', error);
		} finally {
			isLoading = false;
		}
	}

	function handleSearch() {
		loadCompanies();
	}

	function formatDate(dateString: string): string {
		return new Date(dateString).toLocaleDateString('de-DE');
	}

	function getTypeBadgeClass(type: string): string {
		return type === 'Kunde' ? 'badge-success' : 'badge-info';
	}
</script>

<div class="companies-page">
	<header class="page-header">
		<h1 class="page-title">Firmen</h1>
		<a href="/companies/new" class="btn btn-primary">
			<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
			Neue Firma
		</a>
	</header>

	<div class="filters card">
		<div class="filters-row">
			<div class="search-input">
				<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="11" cy="11" r="8"/><path d="m21 21-4.3-4.3"/></svg>
				<input
					type="text"
					class="form-input"
					placeholder="Suchen nach Name, Ort, Branche..."
					bind:value={search}
					onkeydown={(e) => e.key === 'Enter' && handleSearch()}
				/>
			</div>

			<select class="form-select" bind:value={typeFilter} onchange={loadCompanies}>
				<option value="">Alle Typen</option>
				<option value="Kunde">Kunden</option>
				<option value="Interessent">Interessenten</option>
			</select>

			<button class="btn btn-secondary" onclick={handleSearch}>
				Suchen
			</button>
		</div>
	</div>

	<div class="card">
		{#if isLoading}
			<div class="loading">Laden...</div>
		{:else if companies.length === 0}
			<div class="empty-state">
				<div class="empty-state-icon">
					<svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="16" height="20" x="4" y="2" rx="2" ry="2"/><path d="M9 22v-4h6v4"/><path d="M8 6h.01"/><path d="M16 6h.01"/><path d="M12 6h.01"/><path d="M12 10h.01"/><path d="M12 14h.01"/><path d="M16 10h.01"/><path d="M16 14h.01"/><path d="M8 10h.01"/><path d="M8 14h.01"/></svg>
				</div>
				<p>Keine Firmen gefunden</p>
				<a href="/companies/new" class="btn btn-primary mt-4">Erste Firma anlegen</a>
			</div>
		{:else}
			<table class="table">
				<thead>
					<tr>
						<th>Name</th>
						<th>Ort</th>
						<th>Branche</th>
						<th>Typ</th>
						<th>Kontakte</th>
						<th>Offene Anfragen</th>
						<th>Erstellt</th>
					</tr>
				</thead>
				<tbody>
					{#each companies as company}
						<tr onclick={() => goto(`/companies/${company.id}`)}>
							<td>
								<span class="font-medium">{company.name}</span>
							</td>
							<td>{company.city || '-'}</td>
							<td>{company.industry || '-'}</td>
							<td>
								<span class="badge {getTypeBadgeClass(company.type)}">{company.type}</span>
							</td>
							<td>{company.contactCount}</td>
							<td>{company.openJobRequestCount}</td>
							<td class="text-muted">{formatDate(company.createdAt)}</td>
						</tr>
					{/each}
				</tbody>
			</table>
		{/if}
	</div>
</div>

<style>
	.companies-page {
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
