export default function TrendArrow({ direction }) {
  if (direction === 'Improving') return (
    <span className="text-rag-green font-bold text-lg" aria-label="Improving trend" title="Improving">↑</span>
  )
  if (direction === 'Degrading') return (
    <span className="text-rag-red font-bold text-lg" aria-label="Degrading trend" title="Degrading">↓</span>
  )
  return (
    <span className="text-slate-400 font-bold text-lg" aria-label="Stable trend" title="Stable">→</span>
  )
}
