<script lang="ts">
	import '../app.css';
	import { onMount } from 'svelte';
	import { page } from '$app/stores';
	import { auth } from '$lib/stores/auth';
	import Sidebar from '$lib/components/Sidebar.svelte';

	let { children } = $props();

	let pageUrl = $state('/');
	let authState = $state({ isAuthenticated: false, isLoading: true, user: null as any });

	onMount(() => {
		auth.init();
		
		const unsubPage = page.subscribe(p => {
			pageUrl = p.url.pathname;
		});
		
		const unsubAuth = auth.subscribe(a => {
			authState = a;
		});
		
		return () => {
			unsubPage();
			unsubAuth();
		};
	});

	let isLoginPage = $derived(pageUrl === '/login');
	let isAuthenticated = $derived(authState.isAuthenticated);
	let isLoading = $derived(authState.isLoading);
</script>

{#if isLoading}
	<div class="loading-screen">
		<div class="loading-spinner"></div>
		<p>Laden...</p>
	</div>
{:else if isLoginPage}
	{@render children()}
{:else if isAuthenticated}
	<div class="app-layout">
		<Sidebar />
		<main class="main-content">
			{@render children()}
		</main>
	</div>
{:else}
	<script>
		window.location.href = '/login';
	</script>
{/if}

<style>
	.loading-screen {
		display: flex;
		flex-direction: column;
		align-items: center;
		justify-content: center;
		height: 100vh;
		gap: 1rem;
		color: var(--color-text-muted);
	}

	.loading-spinner {
		width: 40px;
		height: 40px;
		border: 3px solid var(--color-border);
		border-top-color: var(--color-primary);
		border-radius: 50%;
		animation: spin 1s linear infinite;
	}

	@keyframes spin {
		to {
			transform: rotate(360deg);
		}
	}

	.app-layout {
		display: flex;
		min-height: 100vh;
	}

	.main-content {
		flex: 1;
		margin-left: 260px;
		padding: 2rem;
		background-color: var(--color-bg);
	}
</style>
