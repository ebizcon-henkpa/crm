<script lang="ts">
	import { onMount } from 'svelte';
	import { api } from '$lib/api/client';
	import type { PersonListItem, CompanyListItem, JobRequestListItem } from '$lib/api/types';

	let recentPersons = $state<PersonListItem[]>([]);
	let recentCompanies = $state<CompanyListItem[]>([]);
	let openJobRequests = $state<JobRequestListItem[]>([]);
	let isLoading = $state(true);

	let stats = $state({
		totalPersons: 0,
		totalCompanies: 0,
		openRequests: 0,
		pendingConsents: 0
	});

	onMount(async () => {
		try {
			const [persons, companies, jobRequests] = await Promise.all([
				api.get<PersonListItem[]>('/api/persons?pageSize=5'),
				api.get<CompanyListItem[]>('/api/companies?pageSize=5'),
				api.get<JobRequestListItem[]>('/api/jobrequests?status=Open&pageSize=5')
			]);

			recentPersons = persons;
			recentCompanies = companies;
			openJobRequests = jobRequests;

			stats = {
				totalPersons: persons.length,
				totalCompanies: companies.length,
				openRequests: jobRequests.length,
				pendingConsents: persons.filter(p => p.consentStatus === 'Pending').length
			};
		} catch (error) {
			console.error('Failed to load dashboard data:', error);
		} finally {
			isLoading = false;
		}
	});

	function formatDate(dateString: string): string {
		return new Date(dateString).toLocaleDateString('de-DE', {
			day: '2-digit',
			month: '2-digit',
			year: 'numeric'
		});
	}

	function getConsentBadgeClass(status: string): string {
		switch (status) {
			case 'Granted': return 'badge-success';
			case 'Pending': return 'badge-warning';
			case 'Denied': return 'badge-danger';
			default: return 'badge-secondary';
		}
	}

	function getStatusBadgeClass(status: string): string {
		switch (status) {
			case 'Open': return 'badge-info';
			case 'InProgress': return 'badge-warning';
			case 'Filled': return 'badge-success';
			case 'Cancelled': return 'badge-danger';
			default: return 'badge-secondary';
		}
	}
</script>

<div class="dashboard">
	<header class="page-header">
		<h1 class="page-title">Dashboard</h1>
	</header>

	{#if isLoading}
		<div class="loading">Laden...</div>
	{:else}
		<div class="stats-grid">
			<div class="stat-card">
				<div class="stat-icon persons">
					<svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>
				</div>
				<div class="stat-content">
					<span class="stat-value">{stats.totalPersons}</span>
					<span class="stat-label">Personen</span>
				</div>
			</div>

			<div class="stat-card">
				<div class="stat-icon companies">
					<svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="16" height="20" x="4" y="2" rx="2" ry="2"/><path d="M9 22v-4h6v4"/><path d="M8 6h.01"/><path d="M16 6h.01"/><path d="M12 6h.01"/><path d="M12 10h.01"/><path d="M12 14h.01"/><path d="M16 10h.01"/><path d="M16 14h.01"/><path d="M8 10h.01"/><path d="M8 14h.01"/></svg>
				</div>
				<div class="stat-content">
					<span class="stat-value">{stats.totalCompanies}</span>
					<span class="stat-label">Firmen</span>
				</div>
			</div>

			<div class="stat-card">
				<div class="stat-icon requests">
					<svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="20" height="14" x="2" y="7" rx="2" ry="2"/><path d="M16 21V5a2 2 0 0 0-2-2h-4a2 2 0 0 0-2 2v16"/></svg>
				</div>
				<div class="stat-content">
					<span class="stat-value">{stats.openRequests}</span>
					<span class="stat-label">Offene Anfragen</span>
				</div>
			</div>

			<div class="stat-card">
				<div class="stat-icon consents">
					<svg xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12 22s8-4 8-10V5l-8-3-8 3v7c0 6 8 10 8 10"/></svg>
				</div>
				<div class="stat-content">
					<span class="stat-value">{stats.pendingConsents}</span>
					<span class="stat-label">Ausstehende Einwilligungen</span>
				</div>
			</div>
		</div>

		<div class="dashboard-grid">
			<div class="card">
				<div class="card-header flex justify-between items-center">
					<h2 class="font-semibold">Neueste Personen</h2>
					<a href="/persons" class="text-sm">Alle anzeigen</a>
				</div>
				<div class="card-body">
					{#if recentPersons.length === 0}
						<p class="text-muted text-sm">Keine Personen vorhanden</p>
					{:else}
						<div class="list">
							{#each recentPersons as person}
								<a href="/persons/{person.id}" class="list-item">
									<div class="list-item-content">
										<span class="list-item-title">{person.fullName}</span>
										<span class="list-item-subtitle">{person.companyName || 'Keine Firma'}</span>
									</div>
									<span class="badge {getConsentBadgeClass(person.consentStatus)}">
										{person.consentStatus}
									</span>
								</a>
							{/each}
						</div>
					{/if}
				</div>
			</div>

			<div class="card">
				<div class="card-header flex justify-between items-center">
					<h2 class="font-semibold">Neueste Firmen</h2>
					<a href="/companies" class="text-sm">Alle anzeigen</a>
				</div>
				<div class="card-body">
					{#if recentCompanies.length === 0}
						<p class="text-muted text-sm">Keine Firmen vorhanden</p>
					{:else}
						<div class="list">
							{#each recentCompanies as company}
								<a href="/companies/{company.id}" class="list-item">
									<div class="list-item-content">
										<span class="list-item-title">{company.name}</span>
										<span class="list-item-subtitle">{company.city || 'Kein Ort'} - {company.industry || 'Keine Branche'}</span>
									</div>
									<span class="badge badge-secondary">
										{company.contactCount} Kontakte
									</span>
								</a>
							{/each}
						</div>
					{/if}
				</div>
			</div>

			<div class="card">
				<div class="card-header flex justify-between items-center">
					<h2 class="font-semibold">Offene Anfragen</h2>
					<a href="/jobrequests" class="text-sm">Alle anzeigen</a>
				</div>
				<div class="card-body">
					{#if openJobRequests.length === 0}
						<p class="text-muted text-sm">Keine offenen Anfragen</p>
					{:else}
						<div class="list">
							{#each openJobRequests as request}
								<a href="/jobrequests/{request.id}" class="list-item">
									<div class="list-item-content">
										<span class="list-item-title">{request.title}</span>
										<span class="list-item-subtitle">{request.companyName || 'Keine Firma'}</span>
									</div>
									<span class="badge {getStatusBadgeClass(request.status)}">
										{request.candidateCount} Kandidaten
									</span>
								</a>
							{/each}
						</div>
					{/if}
				</div>
			</div>
		</div>
	{/if}
</div>

<style>
	.dashboard {
		max-width: 1400px;
		margin: 0 auto;
	}

	.loading {
		text-align: center;
		padding: 3rem;
		color: var(--color-text-muted);
	}

	.stats-grid {
		display: grid;
		grid-template-columns: repeat(4, 1fr);
		gap: 1.5rem;
		margin-bottom: 2rem;
	}

	.stat-card {
		background-color: var(--color-bg-card);
		border-radius: var(--radius-lg);
		padding: 1.5rem;
		display: flex;
		align-items: center;
		gap: 1rem;
		box-shadow: var(--shadow-sm);
		border: 1px solid var(--color-border);
	}

	.stat-icon {
		width: 48px;
		height: 48px;
		border-radius: var(--radius-lg);
		display: flex;
		align-items: center;
		justify-content: center;
	}

	.stat-icon.persons {
		background-color: #dbeafe;
		color: #2563eb;
	}

	.stat-icon.companies {
		background-color: #dcfce7;
		color: #16a34a;
	}

	.stat-icon.requests {
		background-color: #fef3c7;
		color: #d97706;
	}

	.stat-icon.consents {
		background-color: #fee2e2;
		color: #dc2626;
	}

	.stat-content {
		display: flex;
		flex-direction: column;
	}

	.stat-value {
		font-size: 1.5rem;
		font-weight: 700;
		color: var(--color-text);
	}

	.stat-label {
		font-size: 0.875rem;
		color: var(--color-text-muted);
	}

	.dashboard-grid {
		display: grid;
		grid-template-columns: repeat(3, 1fr);
		gap: 1.5rem;
	}

	.list {
		display: flex;
		flex-direction: column;
	}

	.list-item {
		display: flex;
		align-items: center;
		justify-content: space-between;
		padding: 0.75rem 0;
		border-bottom: 1px solid var(--color-border);
		text-decoration: none;
		color: inherit;
		transition: background-color 0.15s ease;
	}

	.list-item:last-child {
		border-bottom: none;
	}

	.list-item:hover {
		background-color: var(--color-bg-hover);
		margin: 0 -1rem;
		padding-left: 1rem;
		padding-right: 1rem;
	}

	.list-item-content {
		display: flex;
		flex-direction: column;
		min-width: 0;
	}

	.list-item-title {
		font-weight: 500;
		color: var(--color-text);
		white-space: nowrap;
		overflow: hidden;
		text-overflow: ellipsis;
	}

	.list-item-subtitle {
		font-size: 0.75rem;
		color: var(--color-text-muted);
	}

	@media (max-width: 1200px) {
		.stats-grid {
			grid-template-columns: repeat(2, 1fr);
		}

		.dashboard-grid {
			grid-template-columns: 1fr;
		}
	}
</style>
