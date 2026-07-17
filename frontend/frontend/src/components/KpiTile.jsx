export default function KpiTile({ label, value, sub, icon, accent, isPartial }) {
  const accentMap = {
    green:  'border-l-4 border-l-rag-green',
    amber:  'border-l-4 border-l-rag-amber',
    red:    'border-l-4 border-l-rag-red',
    blue:   'border-l-4 border-l-blue-500',
    slate:  'border-l-4 border-l-slate-400',
  }
  const borderCls = accentMap[accent] ?? accentMap.slate

  return (
    <div className={`card flex flex-col gap-1 ${borderCls}`}>
      <div className="flex items-start justify-between">
        <span className="text-xs font-semibold text-slate-500 uppercase tracking-wide">{label}</span>
        {icon && <span className="text-xl" aria-hidden="true">{icon}</span>}
      </div>
      <p className="text-3xl font-bold text-brand-900">
        {value ?? '—'}
        {isPartial && (
          <span className="ml-2 text-xs font-normal text-amber-600" title="Metric is data-quality constrained">
            ⚠ partial
          </span>
        )}
      </p>
      {sub && <p className="text-xs text-slate-500">{sub}</p>}
    </div>
  )
}
