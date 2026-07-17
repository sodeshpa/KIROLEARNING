import { useState } from 'react'
import {
  LineChart, Line, XAxis, YAxis, Tooltip, ResponsiveContainer, ReferenceLine,
} from 'recharts'
import { useBarriers, useBarrierTrend } from '../hooks/useBarriers'
import RagBadge from '../components/RagBadge'
import TrendArrow from '../components/TrendArrow'
import SiteSelector from '../components/SiteSelector'
import QualityBanner from '../components/QualityBanner'
import LoadingSpinner from '../components/LoadingSpinner'
import EmptyState from '../components/EmptyState'

// Map numeric score to a colour for the sparkline
const ragColour = { Green: '#16a34a', Amber: '#d97706', Red: '#dc2626' }

function TrendModal({ barrier, onClose }) {
  const { data: trend = [], isLoading } = useBarrierTrend(barrier.barrierId, 60)

  const points = trend.map(t => ({
    date: t.date?.slice(0, 10),
    score: t.conditionScore ?? 0,
    status: t.ragStatus,
  }))

  return (
    <div
      className="fixed inset-0 z-50 flex items-center justify-center bg-black/40 p-4"
      role="dialog" aria-modal="true" aria-labelledby="trend-title"
    >
      <div className="bg-white rounded-2xl shadow-2xl w-full max-w-lg p-6">
        <div className="flex items-start justify-between mb-4">
          <div>
            <h2 id="trend-title" className="font-bold text-brand-900">{barrier.barrierName}</h2>
            <p className="text-sm text-slate-500">{barrier.siteName}{barrier.assetName ? ` · ${barrier.assetName}` : ''}</p>
          </div>
          <button onClick={onClose} className="btn-ghost" aria-label="Close trend view">✕</button>
        </div>

        {isLoading ? <LoadingSpinner label="Loading trend…" /> : (
          points.length === 0
            ? <EmptyState title="No trend data" message="No observations found for this barrier in the last 60 days." icon="📉" />
            : (
              <ResponsiveContainer width="100%" height={220}>
                <LineChart data={points}>
                  <XAxis dataKey="date" tick={{ fontSize: 11 }} />
                  <YAxis domain={[0, 100]} tick={{ fontSize: 11 }} />
                  <Tooltip
                    formatter={(v, _, { payload }) => [`${v} (${payload?.status})`, 'Score']}
                  />
                  <ReferenceLine y={80} stroke="#16a34a" strokeDasharray="4 4" label={{ value: 'Green', fontSize: 10 }} />
                  <ReferenceLine y={60} stroke="#d97706" strokeDasharray="4 4" label={{ value: 'Amber', fontSize: 10 }} />
                  <Line
                    type="monotone" dataKey="score" strokeWidth={2}
                    dot={{ r: 4 }}
                    stroke="#334155"
                  />
                </LineChart>
              </ResponsiveContainer>
            )
        )}
      </div>
    </div>
  )
}

function BarrierRow({ barrier, onClick }) {
  const degradedCls = barrier.isDegraded
    ? 'border-l-4 border-l-rag-red bg-red-50'
    : 'border-l-4 border-l-transparent'

  return (
    <tr
      className={`border-b border-slate-100 hover:bg-slate-50 cursor-pointer transition-colors ${degradedCls}`}
      onClick={() => onClick(barrier)}
      tabIndex={0}
      onKeyDown={e => e.key === 'Enter' && onClick(barrier)}
      aria-label={`View trend for ${barrier.barrierName}`}
    >
      <td className="py-3 px-4">
        <div className="flex items-center gap-2">
          {barrier.isDegraded && (
            <span className="text-rag-red text-xs font-bold" aria-label="Degraded barrier" title="Degraded">▼</span>
          )}
          <div>
            <p className="font-medium text-sm text-brand-900">{barrier.barrierName}</p>
            <p className="text-xs text-slate-400">{barrier.barrierType}</p>
          </div>
        </div>
      </td>
      <td className="py-3 px-4 text-sm text-slate-600">{barrier.siteName}</td>
      <td className="py-3 px-4 text-sm text-slate-500">{barrier.assetName ?? '—'}</td>
      <td className="py-3 px-4"><RagBadge status={barrier.currentStatus} /></td>
      <td className="py-3 px-4 text-center">
        <TrendArrow direction={barrier.trendDirection} />
      </td>
      <td className="py-3 px-4 text-sm text-slate-500 text-center">
        {barrier.conditionScore != null ? barrier.conditionScore.toFixed(0) : '—'}
      </td>
      <td className="py-3 px-4 text-xs text-slate-400">
        {barrier.lastAssessedDate?.slice(0, 10) ?? '—'}
      </td>
      <td className="py-3 px-4 text-center">
        {barrier.hasQualityIssue && (
          <span className="text-amber-500 text-xs font-semibold" title="Data quality issue">⚠</span>
        )}
      </td>
    </tr>
  )
}

export default function BarrierCockpit() {
  const [siteId, setSiteId] = useState(null)
  const [assetId, setAssetId] = useState(null)
  const [selectedBarrier, setSelectedBarrier] = useState(null)

  const { data: barriers = [], isLoading, isError } = useBarriers(siteId, assetId)

  const hasQualityIssue = barriers.some(b => b.hasQualityIssue)
  const degradedCount   = barriers.filter(b => b.isDegraded).length
  const redCount        = barriers.filter(b => b.currentStatus === 'Red').length
  const amberCount      = barriers.filter(b => b.currentStatus === 'Amber').length
  const greenCount      = barriers.filter(b => b.currentStatus === 'Green').length

  return (
    <div className="flex flex-col gap-6 p-6">
      {/* Header */}
      <div>
        <h1 className="text-2xl font-bold text-brand-900">Critical Barriers Cockpit</h1>
        <p className="text-sm text-slate-500 mt-0.5">Real-time safety barrier health by site and asset</p>
      </div>

      {/* Filters */}
      <div className="card">
        <SiteSelector
          siteId={siteId}
          assetId={assetId}
          onSiteChange={setSiteId}
          onAssetChange={setAssetId}
        />
      </div>

      {/* Quality banner */}
      <QualityBanner show={hasQualityIssue} />

      {/* Summary tiles */}
      <div className="grid grid-cols-2 sm:grid-cols-4 gap-4">
        <div className="card border-l-4 border-l-slate-300">
          <p className="text-xs font-semibold text-slate-500 uppercase tracking-wide">Total</p>
          <p className="text-3xl font-bold">{barriers.length}</p>
        </div>
        <div className="card border-l-4 border-l-rag-green">
          <p className="text-xs font-semibold text-slate-500 uppercase tracking-wide">Healthy</p>
          <p className="text-3xl font-bold text-rag-green">{greenCount}</p>
        </div>
        <div className="card border-l-4 border-l-rag-amber">
          <p className="text-xs font-semibold text-slate-500 uppercase tracking-wide">Degraded</p>
          <p className="text-3xl font-bold text-rag-amber">{amberCount}</p>
        </div>
        <div className="card border-l-4 border-l-rag-red">
          <p className="text-xs font-semibold text-slate-500 uppercase tracking-wide">Critical</p>
          <p className="text-3xl font-bold text-rag-red">{redCount}</p>
        </div>
      </div>

      {/* Degradation alert banner */}
      {degradedCount > 0 && (
        <div role="alert" className="flex items-center gap-3 rounded-lg bg-red-50 border border-red-200 px-4 py-3">
          <span className="text-rag-red text-lg" aria-hidden="true">▼</span>
          <p className="text-sm text-red-800 font-medium">
            {degradedCount} barrier{degradedCount > 1 ? 's have' : ' has'} degraded since the last assessment — review highlighted rows.
          </p>
        </div>
      )}

      {/* Barrier table */}
      <div className="card p-0 overflow-hidden">
        <div className="overflow-x-auto">
          <table className="w-full text-left" aria-label="Critical barriers">
            <thead className="bg-brand-50 border-b border-slate-200">
              <tr>
                <th className="py-3 px-4 text-xs font-semibold text-slate-500 uppercase tracking-wide">Barrier</th>
                <th className="py-3 px-4 text-xs font-semibold text-slate-500 uppercase tracking-wide">Site</th>
                <th className="py-3 px-4 text-xs font-semibold text-slate-500 uppercase tracking-wide">Asset</th>
                <th className="py-3 px-4 text-xs font-semibold text-slate-500 uppercase tracking-wide">Status</th>
                <th className="py-3 px-4 text-xs font-semibold text-slate-500 uppercase tracking-wide text-center">Trend</th>
                <th className="py-3 px-4 text-xs font-semibold text-slate-500 uppercase tracking-wide text-center">Score</th>
                <th className="py-3 px-4 text-xs font-semibold text-slate-500 uppercase tracking-wide">Last Assessed</th>
                <th className="py-3 px-4 text-xs font-semibold text-slate-500 uppercase tracking-wide text-center">Quality</th>
              </tr>
            </thead>
            <tbody>
              {isLoading ? (
                <tr><td colSpan={8}><LoadingSpinner /></td></tr>
              ) : isError ? (
                <tr><td colSpan={8}>
                  <EmptyState title="Unable to load barriers" message="Check the API connection." icon="⚠️" />
                </td></tr>
              ) : barriers.length === 0 ? (
                <tr><td colSpan={8}>
                  <EmptyState
                    title="No barriers found"
                    message={siteId ? 'No barriers recorded for this selection.' : 'Select a site to view barriers.'}
                  />
                </td></tr>
              ) : (
                barriers.map(b => (
                  <BarrierRow key={b.barrierId} barrier={b} onClick={setSelectedBarrier} />
                ))
              )}
            </tbody>
          </table>
        </div>
        <div className="px-4 py-2 border-t border-slate-100 text-xs text-slate-400">
          Click any row to view health trend · ▼ = degraded since last assessment
        </div>
      </div>

      {/* Trend modal */}
      {selectedBarrier && (
        <TrendModal barrier={selectedBarrier} onClose={() => setSelectedBarrier(null)} />
      )}
    </div>
  )
}
