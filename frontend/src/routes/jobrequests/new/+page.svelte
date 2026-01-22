<script lang="ts">
	import { goto } from '$app/navigation';
	import { onMount } from 'svelte';
	import { api } from '$lib/api/client';
	import type { CreateJobRequestRequest, CompanyListItem } from '$lib/api/types';

	let companies = $state<CompanyListItem[]>([]);
	let isLoading = $state(false);
	let error = $state('');

	let formData = $state<CreateJobRequestRequest>({
		title: '',
		description: '',
		companyId: '',
		location: '',
		remoteAllowed: false,
		salaryMin: undefined,
		salaryMax: undefined,
		requirements: '',
		benefits: '',
		startDate: undefined,
		deadline: undefined,
		positionsCount: 1,
		notes: ''
	});

	onMount(async () => {
		try {
			companies = await api.get<CompanyListItem[]>('/api/companies?pageSize=100');
		} catch (err) {
			console.error('Failed to load companies:', err);
		}
	});

	async function handleSubmit(e: Event) {
		e.preventDefault();
		error = '';
		isLoading = true;

		try {
			await api.post('/api/jobrequests', formData);
			goto('/jobrequests');
		} catch (err) {
			error = err instanceof Error ? err.message : 'Fehler beim Speichern';
		} finally {
			isLoading = false;
		}
	}
</script>

<div class="new-jobrequest-page">
	<header class="page-header">
		<h1 class="page-title">Neue Anfrage anlegen</h1>
	</header>

	<form class="card" onsubmit={handleSubmit}>
		<div class="card-body">
			{#if error}
				<div class="error-message mb-4">
					{error}
				</div>
			{/if}

			<div class="form-section">
				<h2 class="form-section-title">Grunddaten</h2>
				
				<div class="form-group">
					<label class="form-label" for="title">Titel *</label>
					<input type="text" id="title" class="form-input" bind:value={formData.title} required placeholder="z.B. Senior Java Developer" />
				</div>

				<div class="form-group">
					<label class="form-label" for="company">Firma *</label>
					<select id="company" class="form-select" bind:value={formData.companyId} required>
						<option value="">Firma auswählen</option>
						{#each companies as company}
							<option value={company.id}>{company.name}</option>
						{/each}
					</select>
				</div>

				<div class="form-group">
					<label class="form-label" for="description">Beschreibung</label>
					<textarea id="description" class="form-textarea" bind:value={formData.description} rows="4"></textarea>
				</div>
			</div>

			<div class="form-section">
				<h2 class="form-section-title">Standort & Remote</h2>

				<div class="form-row">
					<div class="form-group">
						<label class="form-label" for="location">Standort</label>
						<input type="text" id="location" class="form-input" bind:value={formData.location} placeholder="z.B. München" />
					</div>

					<div class="form-group">
						<label class="form-label" for="remote">Remote möglich</label>
						<div class="checkbox-wrapper">
							<input type="checkbox" id="remote" bind:checked={formData.remoteAllowed} />
							<label for="remote">Ja, Remote-Arbeit ist möglich</label>
						</div>
					</div>
				</div>
			</div>

			<div class="form-section">
				<h2 class="form-section-title">Gehalt & Positionen</h2>

				<div class="form-row">
					<div class="form-group">
						<label class="form-label" for="salaryMin">Gehalt von (EUR)</label>
						<input type="number" id="salaryMin" class="form-input" bind:value={formData.salaryMin} min="0" step="1000" />
					</div>

					<div class="form-group">
						<label class="form-label" for="salaryMax">Gehalt bis (EUR)</label>
						<input type="number" id="salaryMax" class="form-input" bind:value={formData.salaryMax} min="0" step="1000" />
					</div>

					<div class="form-group">
						<label class="form-label" for="positions">Anzahl Positionen</label>
						<input type="number" id="positions" class="form-input" bind:value={formData.positionsCount} min="1" />
					</div>
				</div>
			</div>

			<div class="form-section">
				<h2 class="form-section-title">Termine</h2>

				<div class="form-row">
					<div class="form-group">
						<label class="form-label" for="startDate">Startdatum</label>
						<input type="date" id="startDate" class="form-input" bind:value={formData.startDate} />
					</div>

					<div class="form-group">
						<label class="form-label" for="deadline">Deadline</label>
						<input type="date" id="deadline" class="form-input" bind:value={formData.deadline} />
					</div>
				</div>
			</div>

			<div class="form-section">
				<h2 class="form-section-title">Anforderungen & Benefits</h2>

				<div class="form-group">
					<label class="form-label" for="requirements">Anforderungen</label>
					<textarea id="requirements" class="form-textarea" bind:value={formData.requirements} rows="4" placeholder="z.B. 5+ Jahre Java-Erfahrung, Spring Boot, Microservices..."></textarea>
				</div>

				<div class="form-group">
					<label class="form-label" for="benefits">Benefits</label>
					<textarea id="benefits" class="form-textarea" bind:value={formData.benefits} rows="4" placeholder="z.B. Flexible Arbeitszeiten, Home Office, Weiterbildung..."></textarea>
				</div>
			</div>

			<div class="form-section">
				<h2 class="form-section-title">Notizen</h2>

				<div class="form-group">
					<textarea id="notes" class="form-textarea" bind:value={formData.notes} rows="3"></textarea>
				</div>
			</div>

			<div class="form-actions">
				<a href="/jobrequests" class="btn btn-secondary">Abbrechen</a>
				<button type="submit" class="btn btn-primary" disabled={isLoading}>
					{#if isLoading}
						Speichern...
					{:else}
						Anfrage anlegen
					{/if}
				</button>
			</div>
		</div>
	</form>
</div>

<style>
	.new-jobrequest-page {
		max-width: 800px;
		margin: 0 auto;
	}

	.form-section {
		margin-bottom: 2rem;
		padding-bottom: 2rem;
		border-bottom: 1px solid var(--color-border);
	}

	.form-section:last-of-type {
		border-bottom: none;
		margin-bottom: 0;
	}

	.form-section-title {
		font-size: 1rem;
		font-weight: 600;
		color: var(--color-text);
		margin-bottom: 1rem;
	}

	.form-row {
		display: grid;
		grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
		gap: 1rem;
	}

	.checkbox-wrapper {
		display: flex;
		align-items: center;
		gap: 0.5rem;
		margin-top: 0.5rem;
	}

	.checkbox-wrapper input[type="checkbox"] {
		width: 1rem;
		height: 1rem;
	}

	.form-actions {
		display: flex;
		justify-content: flex-end;
		gap: 1rem;
		padding-top: 1.5rem;
		border-top: 1px solid var(--color-border);
		margin-top: 1.5rem;
	}

	.error-message {
		background-color: #fee2e2;
		color: #991b1b;
		padding: 0.75rem 1rem;
		border-radius: var(--radius-md);
	}
</style>
