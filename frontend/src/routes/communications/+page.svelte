<script lang="ts">
	import { onMount } from 'svelte';
	import { api } from '$lib/api/client';
	import type { CommunicationListItem, CommunicationType } from '$lib/api/types';

	let communications = $state<CommunicationListItem[]>([]);
	let isLoading = $state(true);
	let typeFilter = $state<CommunicationType | ''>('');

	onMount(async () => {
		await loadCommunications();
	});

	async function loadCommunications() {
		isLoading = true;
		try {
			let url = '/api/communications?pageSize=50';
			if (typeFilter) url += `&type=${typeFilter}`;
			
			communications = await api.get<CommunicationListItem[]>(url);
		} catch (error) {
			console.error('Failed to load communications:', error);
		} finally {
			isLoading = false;
		}
	}

	function formatDate(dateString: string): string {
		return new Date(dateString).toLocaleDateString('de-DE', {
			day: '2-digit',
			month: '2-digit',
			year: 'numeric',
			hour: '2-digit',
			minute: '2-digit'
		});
	}

	function getTypeBadgeClass(type: string): string {
		switch (type) {
			case 'Email': return 'badge-info';
			case 'Phone': return 'badge-success';
			case 'Meeting': return 'badge-warning';
			case 'Note': return 'badge-secondary';
			default: return 'badge-secondary';
		}
	}

	function getTypeLabel(type: string): string {
		switch (type) {
			case 'Email': return 'E-Mail';
			case 'Phone': return 'Telefon';
			case 'Meeting': return 'Meeting';
			case 'Note': return 'Notiz';
			default: return type;
		}
	}

	function getDirectionIcon(direction: string): string {
		return direction === 'Inbound' ? '←' : '→';
	}
</script>

<div class="communications-page">
	<header class="page-header">
		<h1 class="page-title">Kommunikation</h1>
		<a href="/communications/new" class="btn btn-primary">
			<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
			Neue Kommunikation
		</a>
	</header>

	<div class="filters card">
		<div class="filters-row">
			<select class="form-select" bind:value={typeFilter} onchange={loadCommunications}>
				<option value="">Alle Typen</option>
				<option value="Email">E-Mail</option>
				<option value="Phone">Telefon</option>
				<option value="Meeting">Meeting</option>
				<option value="Note">Notiz</option>
			</select>
		</div>
	</div>

	<div class="card">
		{#if isLoading}
			<div class="loading">Laden...</div>
		{:else if communications.length === 0}
			<div class="empty-state">
				<div class="empty-state-icon">
					<svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M4 4h16c1.1 0 2 .9 2 2v12c0 1.1-.9 2-2 2H4c-1.1 0-2-.9-2-2V6c0-1.1.9-2 2-2z"/><polyline points="22,6 12,13 2,6"/></svg>
				</div>
				<p>Keine Kommunikation gefunden</p>
				<a href="/communications/new" class="btn btn-primary mt-4">Erste Kommunikation anlegen</a>
			</div>
		{:else}
			<table class="table">
				<thead>
					<tr>
						<th>Typ</th>
						<th>Richtung</th>
						<th>Betreff</th>
						<th>Person</th>
						<th>Firma</th>
						<th>Datum</th>
					</tr>
				</thead>
				<tbody>
					{#each communications as comm}
						<tr>
							<td>
								<span class="badge {getTypeBadgeClass(comm.type)}">{getTypeLabel(comm.type)}</span>
							</td>
							<td>
								<span class="direction-icon">{getDirectionIcon(comm.direction)}</span>
								{comm.direction === 'Inbound' as const ? 'Eingehend' : 'Ausgehend'}
							</td>
							<td>
								<span class="font-medium">{comm.subject}</span>
							</td>
							<td>{comm.personName || '-'}</td>
							<td>{comm.companyName || '-'}</td>
							<td class="text-muted">{formatDate(comm.communicationDate)}</td>
						</tr>
					{/each}
				</tbody>
			</table>
		{/if}
	</div>
</div>

<style>
	.communications-page {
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

	.form-select {
		width: auto;
		min-width: 150px;
	}

	.loading {
		text-align: center;
		padding: 3rem;
		color: var(--color-text-muted);
	}

	.direction-icon {
		font-weight: bold;
		margin-right: 0.25rem;
	}
</style>
