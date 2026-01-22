<script lang="ts">
	import { onMount } from 'svelte';
	import { api } from '$lib/api/client';
	import type { DocumentListItem, DocumentType } from '$lib/api/types';

	let documents = $state<DocumentListItem[]>([]);
	let isLoading = $state(true);
	let typeFilter = $state<DocumentType | ''>('');

	onMount(async () => {
		await loadDocuments();
	});

	async function loadDocuments() {
		isLoading = true;
		try {
			let url = '/api/documents?pageSize=50';
			if (typeFilter) url += `&type=${typeFilter}`;
			
			documents = await api.get<DocumentListItem[]>(url);
		} catch (error) {
			console.error('Failed to load documents:', error);
		} finally {
			isLoading = false;
		}
	}

	function formatDate(dateString: string): string {
		return new Date(dateString).toLocaleDateString('de-DE');
	}

	function getTypeBadgeClass(type: string): string {
		switch (type) {
			case 'Vertrag': return 'badge-info';
			case 'Angebot': return 'badge-warning';
			case 'Rechnung': return 'badge-success';
			case 'Lebenslauf': return 'badge-primary';
			case 'Zeugnis': return 'badge-secondary';
			default: return 'badge-secondary';
		}
	}
</script>

<div class="documents-page">
	<header class="page-header">
		<h1 class="page-title">Dokumente</h1>
		<a href="/documents/new" class="btn btn-primary">
			<svg xmlns="http://www.w3.org/2000/svg" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M5 12h14"/><path d="M12 5v14"/></svg>
			Neues Dokument
		</a>
	</header>

	<div class="filters card">
		<div class="filters-row">
			<select class="form-select" bind:value={typeFilter} onchange={loadDocuments}>
				<option value="">Alle Typen</option>
				<option value="Vertrag">Vertrag</option>
				<option value="Angebot">Angebot</option>
				<option value="Rechnung">Rechnung</option>
				<option value="Lebenslauf">Lebenslauf</option>
				<option value="Zeugnis">Zeugnis</option>
				<option value="Sonstiges">Sonstiges</option>
			</select>
		</div>
	</div>

	<div class="card">
		{#if isLoading}
			<div class="loading">Laden...</div>
		{:else if documents.length === 0}
			<div class="empty-state">
				<div class="empty-state-icon">
					<svg xmlns="http://www.w3.org/2000/svg" width="48" height="48" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V8z"/><polyline points="14 2 14 8 20 8"/><line x1="16" y1="13" x2="8" y2="13"/><line x1="16" y1="17" x2="8" y2="17"/><polyline points="10 9 9 9 8 9"/></svg>
				</div>
				<p>Keine Dokumente gefunden</p>
				<a href="/documents/new" class="btn btn-primary mt-4">Erstes Dokument anlegen</a>
			</div>
		{:else}
			<table class="table">
				<thead>
					<tr>
						<th>Name</th>
						<th>Typ</th>
						<th>Firma</th>
						<th>Person</th>
						<th>SharePoint</th>
						<th>Erstellt</th>
					</tr>
				</thead>
				<tbody>
					{#each documents as doc}
						<tr>
							<td>
								<span class="font-medium">{doc.name}</span>
							</td>
							<td>
								<span class="badge {getTypeBadgeClass(doc.type)}">{doc.type}</span>
							</td>
							<td>{doc.companyName || '-'}</td>
							<td>{doc.personName || '-'}</td>
							<td>
								{#if doc.sharePointUrl}
									<a href={doc.sharePointUrl} target="_blank" rel="noopener noreferrer" class="link">
										<svg xmlns="http://www.w3.org/2000/svg" width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M18 13v6a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2V8a2 2 0 0 1 2-2h6"/><polyline points="15 3 21 3 21 9"/><line x1="10" y1="14" x2="21" y2="3"/></svg>
										Öffnen
									</a>
								{:else}
									-
								{/if}
							</td>
							<td class="text-muted">{formatDate(doc.createdAt)}</td>
						</tr>
					{/each}
				</tbody>
			</table>
		{/if}
	</div>
</div>

<style>
	.documents-page {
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

	.link {
		display: inline-flex;
		align-items: center;
		gap: 0.25rem;
		color: var(--color-primary);
		text-decoration: none;
	}

	.link:hover {
		text-decoration: underline;
	}
</style>
