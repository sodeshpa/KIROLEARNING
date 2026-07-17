export default function QualityBanner({ show, message }) {
  if (!show) return null
  return (
    <div
      role="alert"
      className="flex items-start gap-2 rounded-lg bg-amber-50 border border-amber-200 px-4 py-3 text-sm text-amber-800"
    >
      <span className="mt-0.5 text-base" aria-hidden="true">⚠</span>
      <span>{message ?? 'Some metrics are based on records with data quality issues. Results may be partial.'}</span>
    </div>
  )
}
