import { Outlet, NavLink } from 'react-router-dom'

const nav = [
  { to: '/barriers',  label: 'Barrier Cockpit',   icon: '🛡️' },
  { to: '/risk',      label: 'Incident & Risk',    icon: '⚠️' },
  { to: '/executive', label: 'Executive View',     icon: '📊' },
]

export default function Layout() {
  return (
    <div className="flex h-screen overflow-hidden">
      {/* Sidebar */}
      <aside className="flex w-60 flex-shrink-0 flex-col bg-brand-900 text-white">
        {/* Logo */}
        <div className="flex items-center gap-3 px-5 py-5 border-b border-brand-700">
          <span className="text-2xl" aria-hidden="true">🔒</span>
          <div>
            <p className="font-bold text-sm leading-tight">D4HSE</p>
            <p className="text-xs text-slate-400 leading-tight">Digital HSE Cockpit</p>
          </div>
        </div>

        {/* Nav */}
        <nav className="flex-1 px-3 py-4 space-y-1" aria-label="Main navigation">
          {nav.map(({ to, label, icon }) => (
            <NavLink
              key={to}
              to={to}
              className={({ isActive }) =>
                `nav-link${isActive ? ' active' : ''}`
              }
            >
              <span aria-hidden="true">{icon}</span>
              {label}
            </NavLink>
          ))}
        </nav>

        {/* Footer */}
        <div className="px-5 py-4 border-t border-brand-700">
          <p className="text-xs text-slate-500">MVP · v1.0</p>
        </div>
      </aside>

      {/* Main */}
      <main className="flex-1 overflow-y-auto">
        <Outlet />
      </main>
    </div>
  )
}
