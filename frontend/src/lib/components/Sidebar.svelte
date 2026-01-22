<script lang="ts">
	import { page } from '$app/stores';
	import { auth } from '$lib/stores/auth';

	const navItems = [
		{ href: '/', label: 'Dashboard', icon: 'home' },
		{ href: '/persons', label: 'Personen', icon: 'users' },
		{ href: '/companies', label: 'Firmen', icon: 'building' },
		{ href: '/jobrequests', label: 'Anfragen', icon: 'briefcase' },
		{ href: '/communications', label: 'Kommunikation', icon: 'mail' },
		{ href: '/documents', label: 'Dokumente', icon: 'file' }
	];

	const adminItems = [
		{ href: '/users', label: 'Benutzer', icon: 'settings' }
	];

	function handleLogout() {
		auth.logout();
		window.location.href = '/login';
	}

	$: currentPath = $page.url.pathname;
	$: user = $auth.user;
	$: isAdmin = user?.role === 'Administrator';
</script>

<aside class="sidebar">
	<div class="sidebar-header">
		<h1 class="logo">CRM</h1>
		<span class="logo-subtitle">Personaldienstleister</span>
	</div>

	<nav class="sidebar-nav">
		<ul class="nav-list">
			{#each navItems as item}
				<li>
					<a 
						href={item.href} 
						class="nav-link"
						class:active={currentPath === item.href || (item.href !== '/' && currentPath.startsWith(item.href))}
					>
						<span class="nav-icon">{@html getIcon(item.icon)}</span>
						<span class="nav-label">{item.label}</span>
					</a>
				</li>
			{/each}
		</ul>

		{#if isAdmin}
			<div class="nav-section">
				<span class="nav-section-title">Administration</span>
				<ul class="nav-list">
					{#each adminItems as item}
						<li>
							<a 
								href={item.href} 
								class="nav-link"
								class:active={currentPath.startsWith(item.href)}
							>
								<span class="nav-icon">{@html getIcon(item.icon)}</span>
								<span class="nav-label">{item.label}</span>
							</a>
						</li>
					{/each}
				</ul>
			</div>
		{/if}
	</nav>

	<div class="sidebar-footer">
		{#if user}
			<div class="user-info">
				<div class="user-avatar">
					{user.firstName[0]}{user.lastName[0]}
				</div>
				<div class="user-details">
					<span class="user-name">{user.firstName} {user.lastName}</span>
					<span class="user-role">{user.role}</span>
				</div>
			</div>
			<button class="logout-btn" onclick={handleLogout} title="Abmelden">
				{@html getIcon('logout')}
			</button>
		{/if}
	</div>
</aside>

<script context="module" lang="ts">
	function getIcon(name: string): string {
		const icons: Record<string, string> = {
			home: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="m3 9 9-7 9 7v11a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z"/><polyline points="9 22 9 12 15 12 15 22"/></svg>',
			users: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M16 21v-2a4 4 0 0 0-4-4H6a4 4 0 0 0-4 4v2"/><circle cx="9" cy="7" r="4"/><path d="M22 21v-2a4 4 0 0 0-3-3.87"/><path d="M16 3.13a4 4 0 0 1 0 7.75"/></svg>',
			building: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="16" height="20" x="4" y="2" rx="2" ry="2"/><path d="M9 22v-4h6v4"/><path d="M8 6h.01"/><path d="M16 6h.01"/><path d="M12 6h.01"/><path d="M12 10h.01"/><path d="M12 14h.01"/><path d="M16 10h.01"/><path d="M16 14h.01"/><path d="M8 10h.01"/><path d="M8 14h.01"/></svg>',
			briefcase: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="20" height="14" x="2" y="7" rx="2" ry="2"/><path d="M16 21V5a2 2 0 0 0-2-2h-4a2 2 0 0 0-2 2v16"/></svg>',
			mail: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><rect width="20" height="16" x="2" y="4" rx="2"/><path d="m22 7-8.97 5.7a1.94 1.94 0 0 1-2.06 0L2 7"/></svg>',
			file: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M14.5 2H6a2 2 0 0 0-2 2v16a2 2 0 0 0 2 2h12a2 2 0 0 0 2-2V7.5L14.5 2z"/><polyline points="14 2 14 8 20 8"/></svg>',
			settings: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M12.22 2h-.44a2 2 0 0 0-2 2v.18a2 2 0 0 1-1 1.73l-.43.25a2 2 0 0 1-2 0l-.15-.08a2 2 0 0 0-2.73.73l-.22.38a2 2 0 0 0 .73 2.73l.15.1a2 2 0 0 1 1 1.72v.51a2 2 0 0 1-1 1.74l-.15.09a2 2 0 0 0-.73 2.73l.22.38a2 2 0 0 0 2.73.73l.15-.08a2 2 0 0 1 2 0l.43.25a2 2 0 0 1 1 1.73V20a2 2 0 0 0 2 2h.44a2 2 0 0 0 2-2v-.18a2 2 0 0 1 1-1.73l.43-.25a2 2 0 0 1 2 0l.15.08a2 2 0 0 0 2.73-.73l.22-.39a2 2 0 0 0-.73-2.73l-.15-.08a2 2 0 0 1-1-1.74v-.5a2 2 0 0 1 1-1.74l.15-.09a2 2 0 0 0 .73-2.73l-.22-.38a2 2 0 0 0-2.73-.73l-.15.08a2 2 0 0 1-2 0l-.43-.25a2 2 0 0 1-1-1.73V4a2 2 0 0 0-2-2z"/><circle cx="12" cy="12" r="3"/></svg>',
			logout: '<svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M9 21H5a2 2 0 0 1-2-2V5a2 2 0 0 1 2-2h4"/><polyline points="16 17 21 12 16 7"/><line x1="21" x2="9" y1="12" y2="12"/></svg>'
		};
		return icons[name] || '';
	}
</script>

<style>
	.sidebar {
		width: 260px;
		height: 100vh;
		background-color: var(--color-bg-sidebar);
		display: flex;
		flex-direction: column;
		position: fixed;
		left: 0;
		top: 0;
	}

	.sidebar-header {
		padding: 1.5rem;
		border-bottom: 1px solid rgba(255, 255, 255, 0.1);
	}

	.logo {
		font-size: 1.5rem;
		font-weight: 700;
		color: white;
		margin: 0;
	}

	.logo-subtitle {
		font-size: 0.75rem;
		color: rgba(255, 255, 255, 0.5);
	}

	.sidebar-nav {
		flex: 1;
		padding: 1rem 0;
		overflow-y: auto;
	}

	.nav-list {
		list-style: none;
		padding: 0;
		margin: 0;
	}

	.nav-link {
		display: flex;
		align-items: center;
		gap: 0.75rem;
		padding: 0.75rem 1.5rem;
		color: rgba(255, 255, 255, 0.7);
		text-decoration: none;
		transition: all 0.15s ease;
	}

	.nav-link:hover {
		background-color: rgba(255, 255, 255, 0.05);
		color: white;
		text-decoration: none;
	}

	.nav-link.active {
		background-color: var(--color-primary);
		color: white;
	}

	.nav-icon {
		display: flex;
		align-items: center;
		justify-content: center;
		width: 20px;
		height: 20px;
	}

	.nav-label {
		font-size: 0.875rem;
		font-weight: 500;
	}

	.nav-section {
		margin-top: 1.5rem;
		padding-top: 1.5rem;
		border-top: 1px solid rgba(255, 255, 255, 0.1);
	}

	.nav-section-title {
		display: block;
		padding: 0 1.5rem;
		margin-bottom: 0.5rem;
		font-size: 0.75rem;
		font-weight: 600;
		text-transform: uppercase;
		letter-spacing: 0.05em;
		color: rgba(255, 255, 255, 0.4);
	}

	.sidebar-footer {
		padding: 1rem 1.5rem;
		border-top: 1px solid rgba(255, 255, 255, 0.1);
		display: flex;
		align-items: center;
		justify-content: space-between;
	}

	.user-info {
		display: flex;
		align-items: center;
		gap: 0.75rem;
	}

	.user-avatar {
		width: 36px;
		height: 36px;
		border-radius: 50%;
		background-color: var(--color-primary);
		color: white;
		display: flex;
		align-items: center;
		justify-content: center;
		font-size: 0.75rem;
		font-weight: 600;
	}

	.user-details {
		display: flex;
		flex-direction: column;
	}

	.user-name {
		font-size: 0.875rem;
		font-weight: 500;
		color: white;
	}

	.user-role {
		font-size: 0.75rem;
		color: rgba(255, 255, 255, 0.5);
	}

	.logout-btn {
		background: none;
		border: none;
		color: rgba(255, 255, 255, 0.5);
		padding: 0.5rem;
		cursor: pointer;
		transition: color 0.15s ease;
	}

	.logout-btn:hover {
		color: white;
	}
</style>
