<script lang="ts">
	import { onMount } from 'svelte';
	import { goto } from '$app/navigation';
	import { api } from '$lib/api/client';
	import type { JobRequestListItem, JobRequestStatus } from '$lib/api/types';

	let jobRequests = $state<JobRequestListItem[]>([]);
	let isLoading = $state(true);
	let search = $state('');
	let statusFilter = $state<JobRequestStatus | ''>('');

	onMount(async () => {
		await loadJobRequests();
	});

	async function loadJobRequests() {
		isLoading = true;
		try {
			let url = '/api/jobrequests?pageSize=50';
			if (statusFilter) url += `&status=${statusFilter}`;
			if (search) url += `&search=${encodeURIComponent(search)}`;
			
			jobRequests = await api.get<JobRequestListItem[]>(url);
		} catch (error) {
			console.error('Failed to load job requests:', error);
		} finally {
			isLoading = false;
		}
	}

	function handleSearch() {
		loadJobRequests();
	}

	function formatDate(dateString: string | undefined): string {
		if (!dateString) return '-';
		return new Date(dateString).toLocaleDateString('de-DE');
	}

	function getStatusBadgeClass(status: string): string {
		switch (status) {
			case 'Open': return 'badge-info';
			case 'InProgress': return 'badge-warning';
			case 'Filled': return 'badge-success';
			case 'OnHold': return 'badge-secondary';
			case 'Cancelled': return 'badge-danger';
			default: return 'badge-secondary';
		}
	}

	function getStatusLabel(status: string): string {
		switch (status) {
			case 'Open': return 'Offen';
			case 'InProgress': return 'In Bearbeitung';
			case 'Filled': return 'Besetzt';
			case 'OnHold': return 'Pausiert';
			case 'Cancelled': return 'Abgebrochen';
			default: return status;
		}
	}
</script>

<div class="jobrequests-page">
	<header class="page-header">
		<h1 class="page-title">Anfragen</h1>
		<a href="/jobrequests/new" class="btn btn-primary">
			<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
			Neue Anfrage
		</a>
	</header>

	<div class="filters card">
		<div class="filters-row">
			<div class="search-input">
				<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><circle cx="11" cy="11" r="8"/><path d="m21 21-4.3-4.3"/></svg>
				<input
					type="text"
					class="form-input"
					placeholder="Suchen nach Titel, Firma, Ort..."
					bind:value={search}
					onkeydown={(e) => e.key === 'Enter' && handleSearch()}
				/>
			</div>

			<select class="form-select" bind:value={statusFilter} onchange={loadJobRequests}>
				<option value="">Alle Status</option>
				<option value="Open">Offen</option>
				<option value="InProgress">In Bearbeitung</option>
				<option value="OnHold">Pausiert</option>
				<option value="Filled">Besetzt</option>
				<option value="Cancelled">Abgebrochen</option>
			</select>

			<button class="btn btn-secondary" onclick={handleSearch}>
				Suchen
			</button>
		</div>
	</div>

	<div class="card">
		{#if isLoading}
			<div class="loading">Laden...</div>
		{:else if jobRequests.length === 0}
			<div class="empty-state">
				<div class="empty-state-icon">
					<svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="20" height="14" x="2" y="7" rx="2" ry="2"/><path d="M16 21V5a2 2 0 0 0-2-2h-4a2 2 0 0 0-2 2v16"/></svg>
				</div>
				<p>Keine Anfragen gefunden</p>
				<a href="/jobrequests/new" class="btn btn-primary mt-4">Erste Anfrage anlegen</a>
			</div>
		{:else}
			<table class="table">
				<thead>
					<tr>
						<th>Titel</th>
						<th>Firma</th>
						<th>Ort</th>
						<th>Status</th>
						<th>Kandidaten</th>
						<th>Deadline</th>
						<th>Erstellt</th>
					</tr>
				</thead>
				<tbody>
					{#each jobRequests as request}
						<tr onclick={() => goto(`/jobrequests/${request.id}`)}>
							<td>
								<span class="font-medium">{request.title}</span>
							</td>
							<td>{request.companyName || '-'}</td>
							<td>{request.location || '-'}</td>
							<td>
								<span class="badge {getStatusBadgeClass(request.status)}">{getStatusLabel(request.status)}</span>
							</td>
							<td>{request.candidateCount}</td>
							<td class="text-muted">{formatDate(request.deadline)}</td>
							<td class="text-muted">{formatDate(request.createdAt)}</td>
						</tr>
					{/each}
				</tbody>
			</table>
		{/if}
	</div>
</div>

<style>
	.jobrequests-page {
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
