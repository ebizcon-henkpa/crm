<script lang="ts">
	import { goto } from '$app/navigation';
	import { auth } from '$lib/stores/auth';

	let email = $state('');
	let password = $state('');
	let error = $state('');
	let isLoading = $state(false);

	async function handleSubmit(e: Event) {
		e.preventDefault();
		error = '';
		isLoading = true;

		try {
			await auth.login(email, password);
			goto('/');
		} catch (err) {
			error = err instanceof Error ? err.message : 'Anmeldung fehlgeschlagen';
		} finally {
			isLoading = false;
		}
	}
</script>

<div class="login-page">
	<div class="login-card">
		<div class="login-header">
			<h1 class="login-title">CRM</h1>
			<p class="login-subtitle">Personaldienstleister</p>
		</div>

		<form class="login-form" onsubmit={handleSubmit}>
			{#if error}
				<div class="error-message">
					{error}
				</div>
			{/if}

			<div class="form-group">
				<label class="form-label" for="email">E-Mail</label>
				<input
					type="email"
					id="email"
					class="form-input"
					bind:value={email}
					placeholder="name@firma.de"
					required
					disabled={isLoading}
				/>
			</div>

			<div class="form-group">
				<label class="form-label" for="password">Passwort</label>
				<input
					type="password"
					id="password"
					class="form-input"
					bind:value={password}
					placeholder="Passwort eingeben"
					required
					disabled={isLoading}
				/>
			</div>

			<button type="submit" class="btn btn-primary btn-lg w-full" disabled={isLoading}>
				{#if isLoading}
					Anmelden...
				{:else}
					Anmelden
				{/if}
			</button>
		</form>

		<div class="login-footer">
			<p class="text-sm text-muted">
				Demo-Zugangsdaten: admin@crm.local / admin123
			</p>
		</div>
	</div>
</div>

<style>
	.login-page {
		min-height: 100vh;
		display: flex;
		align-items: center;
		justify-content: center;
		background: linear-gradient(135deg, #1e293b 0%, #334155 100%);
		padding: 1rem;
	}

	.login-card {
		width: 100%;
		max-width: 400px;
		background-color: var(--color-bg-card);
		border-radius: var(--radius-xl);
		box-shadow: var(--shadow-lg);
		padding: 2rem;
	}

	.login-header {
		text-align: center;
		margin-bottom: 2rem;
	}

	.login-title {
		font-size: 2rem;
		font-weight: 700;
		color: var(--color-primary);
		margin-bottom: 0.25rem;
	}

	.login-subtitle {
		color: var(--color-text-muted);
		font-size: 0.875rem;
	}

	.login-form {
		display: flex;
		flex-direction: column;
		gap: 1rem;
	}

	.error-message {
		background-color: #fee2e2;
		color: #991b1b;
		padding: 0.75rem 1rem;
		border-radius: var(--radius-md);
		font-size: 0.875rem;
	}

	.login-footer {
		margin-top: 1.5rem;
		text-align: center;
	}
</style>
