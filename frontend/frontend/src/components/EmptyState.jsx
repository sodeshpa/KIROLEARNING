export default function EmptyState({ title, message, icon = '📋' }) {
  return (
    <div className="flex flex-col items-center justify-center gap-2 py-16 text-slate-400">
      <span className="text-4xl" aria-hidden="true">{icon}</span>
      <p className="font-semibold text-slate-600">{title}</p>
      {message && <p className="text-sm text-center max-w-xs">{message}</p>}
    </div>
  )
}
