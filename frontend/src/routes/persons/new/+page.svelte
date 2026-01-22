<script lang="ts">
	import { goto } from '$app/navigation';
	import { api } from '$lib/api/client';
	import type { CreatePersonRequest, PersonType, CompanyListItem } from '$lib/api/types';
	import { onMount } from 'svelte';

	let companies = $state<CompanyListItem[]>([]);
	let isLoading = $state(false);
	let error = $state('');

	let formData = $state<CreatePersonRequest>({
		email: '',
		firstName: '',
		lastName: '',
		phone: '',
		mobile: '',
		position: '',
		type: 'Kandidat',
		companyId: undefined,
		notes: '',
		linkedInUrl: '',
		xingUrl: '',
		tags: []
	});

	let tagsInput = $state('');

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
			const data = {
				...formData,
				tags: tagsInput ? tagsInput.split(',').map(t => t.trim()).filter(t => t) : []
			};
			
			const person = await api.post('/api/persons', data);
			goto('/persons');
		} catch (err) {
			error = err instanceof Error ? err.message : 'Fehler beim Speichern';
		} finally {
			isLoading = false;
		}
	}
</script>

<div class="new-person-page">
	<header class="page-header">
		<h1 class="page-title">Neue Person anlegen</h1>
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
				
				<div class="form-row">
					<div class="form-group">
						<label class="form-label" for="type">Typ *</label>
						<select id="type" class="form-select" bind:value={formData.type} required>
							<option value="Kandidat">Kandidat</option>
							<option value="Ansprechpartner">Ansprechpartner</option>
						</select>
					</div>

					<div class="form-group">
						<label class="form-label" for="company">Firma</label>
						<select id="company" class="form-select" bind:value={formData.companyId}>
							<option value="">Keine Firma</option>
							{#each companies as company}
								<option value={company.id}>{company.name}</option>
							{/each}
						</select>
					</div>
				</div>

				<div class="form-row">
					<div class="form-group">
						<label class="form-label" for="firstName">Vorname *</label>
						<input type="text" id="firstName" class="form-input" bind:value={formData.firstName} required />
					</div>

					<div class="form-group">
						<label class="form-label" for="lastName">Nachname *</label>
						<input type="text" id="lastName" class="form-input" bind:value={formData.lastName} required />
					</div>
				</div>

				<div class="form-group">
					<label class="form-label" for="position">Position</label>
					<input type="text" id="position" class="form-input" bind:value={formData.position} />
				</div>
			</div>

			<div class="form-section">
				<h2 class="form-section-title">Kontaktdaten</h2>

				<div class="form-group">
					<label class="form-label" for="email">E-Mail *</label>
					<input type="email" id="email" class="form-input" bind:value={formData.email} required />
				</div>

				<div class="form-row">
					<div class="form-group">
						<label class="form-label" for="phone">Telefon</label>
						<input type="tel" id="phone" class="form-input" bind:value={formData.phone} />
					</div>

					<div class="form-group">
						<label class="form-label" for="mobile">Mobil</label>
						<input type="tel" id="mobile" class="form-input" bind:value={formData.mobile} />
					</div>
				</div>
			</div>

			<div class="form-section">
				<h2 class="form-section-title">Social Media</h2>

				<div class="form-row">
					<div class="form-group">
						<label class="form-label" for="linkedIn">LinkedIn URL</label>
						<input type="url" id="linkedIn" class="form-input" bind:value={formData.linkedInUrl} placeholder="https://linkedin.com/in/..." />
					</div>

					<div class="form-group">
						<label class="form-label" for="xing">XING URL</label>
						<input type="url" id="xing" class="form-input" bind:value={formData.xingUrl} placeholder="https://xing.com/profile/..." />
					</div>
				</div>
			</div>

			<div class="form-section">
				<h2 class="form-section-title">Zusätzliche Informationen</h2>

				<div class="form-group">
					<label class="form-label" for="tags">Tags (kommagetrennt)</label>
					<input type="text" id="tags" class="form-input" bind:value={tagsInput} placeholder="z.B. Java, Senior, Remote" />
				</div>

				<div class="form-group">
					<label class="form-label" for="notes">Notizen</label>
					<textarea id="notes" class="form-textarea" bind:value={formData.notes} rows="4"></textarea>
				</div>
			</div>

			<div class="form-actions">
				<a href="/persons" class="btn btn-secondary">Abbrechen</a>
				<button type="submit" class="btn btn-primary" disabled={isLoading}>
					{#if isLoading}
						Speichern...
					{:else}
						Person anlegen
					{/if}
				</button>
			</div>
		</div>
	</form>
</div>

<style>
	.new-person-page {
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
		grid-template-columns: 1fr 1fr;
		gap: 1rem;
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
