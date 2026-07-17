const CONFIG = {
  Green:  { bg: 'bg-rag-greenBg', text: 'text-rag-green',  dot: 'bg-rag-green',  label: 'Healthy' },
  Amber:  { bg: 'bg-rag-amberBg', text: 'text-rag-amber',  dot: 'bg-rag-amber',  label: 'Degraded' },
  Red:    { bg: 'bg-rag-redBg',   text: 'text-rag-red',    dot: 'bg-rag-red',    label: 'Critical' },
}

export default function RagBadge({ status, size = 'md' }) {
  const cfg = CONFIG[status] ?? CONFIG.Green
  const sizeCls = size === 'sm'
    ? 'text-xs px-2 py-0.5 gap-1'
    : 'text-sm px-2.5 py-1 gap-1.5'
  const dotSize = size === 'sm' ? 'h-1.5 w-1.5' : 'h-2 w-2'

  return (
    <span
      role="status"
      aria-label={`${cfg.label} status`}
      className={`inline-flex items-center rounded-full font-semibold ${cfg.bg} ${cfg.text} ${sizeCls}`}
    >
      <span className={`rounded-full ${cfg.dot} ${dotSize}`} aria-hidden="true" />
      {cfg.label}
    </span>
  )
}
