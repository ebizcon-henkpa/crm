<script lang="ts">
	import { goto } from '$app/navigation';
	import { api } from '$lib/api/client';
	import type { CreateCompanyRequest, CompanyType } from '$lib/api/types';

	let isLoading = $state(false);
	let error = $state('');

	let formData = $state<CreateCompanyRequest>({
		name: '',
		type: 'Interessent',
		street: '',
		city: '',
		postalCode: '',
		country: 'Deutschland',
		phone: '',
		email: '',
		website: '',
		industry: '',
		employeeCount: undefined,
		sharePointFolderUrl: '',
		notes: ''
	});

	async function handleSubmit(e: Event) {
		e.preventDefault();
		error = '';
		isLoading = true;

		try {
			await api.post('/api/companies', formData);
			goto('/companies');
		} catch (err) {
			error = err instanceof Error ? err.message : 'Fehler beim Speichern';
		} finally {
			isLoading = false;
		}
	}
</script>

<div class="new-company-page">
	<header class="page-header">
		<h1 class="page-title">Neue Firma anlegen</h1>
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
						<label class="form-label" for="name">Firmenname *</label>
						<input type="text" id="name" class="form-input" bind:value={formData.name} required />
					</div>

					<div class="form-group">
						<label class="form-label" for="type">Typ *</label>
						<select id="type" class="form-select" bind:value={formData.type} required>
							<option value="Interessent">Interessent</option>
							<option value="Kunde">Kunde</option>
						</select>
					</div>
				</div>

				<div class="form-row">
					<div class="form-group">
						<label class="form-label" for="industry">Branche</label>
						<input type="text" id="industry" class="form-input" bind:value={formData.industry} placeholder="z.B. IT, Automotive, Finanzen" />
					</div>

					<div class="form-group">
						<label class="form-label" for="employeeCount">Mitarbeiteranzahl</label>
						<input type="number" id="employeeCount" class="form-input" bind:value={formData.employeeCount} min="1" />
					</div>
				</div>
			</div>

			<div class="form-section">
				<h2 class="form-section-title">Adresse</h2>

				<div class="form-group">
					<label class="form-label" for="street">Straße</label>
					<input type="text" id="street" class="form-input" bind:value={formData.street} />
				</div>

				<div class="form-row">
					<div class="form-group">
						<label class="form-label" for="postalCode">PLZ</label>
						<input type="text" id="postalCode" class="form-input" bind:value={formData.postalCode} />
					</div>

					<div class="form-group">
						<label class="form-label" for="city">Ort</label>
						<input type="text" id="city" class="form-input" bind:value={formData.city} />
					</div>

					<div class="form-group">
						<label class="form-label" for="country">Land</label>
						<input type="text" id="country" class="form-input" bind:value={formData.country} />
					</div>
				</div>
			</div>

			<div class="form-section">
				<h2 class="form-section-title">Kontaktdaten</h2>

				<div class="form-row">
					<div class="form-group">
						<label class="form-label" for="phone">Telefon</label>
						<input type="tel" id="phone" class="form-input" bind:value={formData.phone} />
					</div>

					<div class="form-group">
						<label class="form-label" for="email">E-Mail</label>
						<input type="email" id="email" class="form-input" bind:value={formData.email} />
					</div>
				</div>

				<div class="form-group">
					<label class="form-label" for="website">Website</label>
					<input type="url" id="website" class="form-input" bind:value={formData.website} placeholder="https://..." />
				</div>
			</div>

			<div class="form-section">
				<h2 class="form-section-title">SharePoint</h2>

				<div class="form-group">
					<label class="form-label" for="sharePoint">SharePoint Ordner URL</label>
					<input type="url" id="sharePoint" class="form-input" bind:value={formData.sharePointFolderUrl} placeholder="https://..." />
				</div>
			</div>

			<div class="form-section">
				<h2 class="form-section-title">Notizen</h2>

				<div class="form-group">
					<textarea id="notes" class="form-textarea" bind:value={formData.notes} rows="4"></textarea>
				</div>
			</div>

			<div class="form-actions">
				<a href="/companies" class="btn btn-secondary">Abbrechen</a>
				<button type="submit" class="btn btn-primary" disabled={isLoading}>
					{#if isLoading}
						Speichern...
					{:else}
						Firma anlegen
					{/if}
				</button>
			</div>
		</div>
	</form>
</div>

<style>
	.new-company-page {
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
