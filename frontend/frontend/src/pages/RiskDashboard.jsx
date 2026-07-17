import { useState } from 'react'
import {
  BarChart, Bar, XAxis, YAxis, Tooltip, ResponsiveContainer, Cell,
  PieChart, Pie, Legend,
} from 'recharts'
import { useIncidentSummary, useNearMissSummary, useRiskHeatmap, useSiteRiskScore } from '../hooks/useRisk'
import SiteSelector from '../components/SiteSelector'
import QualityBanner from '../components/QualityBanner'
import LoadingSpinner from '../components/LoadingSpinner'
import KpiTile from '../components/KpiTile'

const BAND_CONFIG = {
  Critical: { bg: 'bg-rag-redBg',   text: 'text-rag-red',   label: 'Critical' },
  High:     { bg: 'bg-orange-100',  text: 'text-orange-700', label: 'High' },
  Medium:   { bg: 'bg-rag-amberBg', text: 'text-rag-amber',  label: 'Medium' },
  Low:      { bg: 'bg-rag-greenBg', text: 'text-rag-green',  label: 'Low' },
}

const SEV_COLORS = {
  Critical: '#dc2626',
  High:     '#ea580c',
  Medium:   '#d97706',
  Low:      '#16a34a',
}

function HeatmapRow({ row }) {
  const cfg = BAND_CONFIG[row.riskBand] ?? BAND_CONFIG.Low
  return (
    <div className={`flex items-center justify-between rounded-lg px-4 py-3 ${cfg.bg}`}>
      <div>
        <p className={`font-semibold text-sm ${cfg.text}`}>{row.siteName}</p>
        <p className="text-xs text-slate-500">{row.region}</p>
      </div>
      <div className="flex gap-6 text-sm text-center">
        <div>
          <p className="font-bold text-brand-900">{row.incidentCount}</p>
          <p className="text-xs text-slate-500">Incidents</p>
        </div>
        <div>
          <p className="font-bold text-brand-900">{row.nearMissCount}</p>
          <p className="text-xs text-slate-500">Near Misses</p>
        </div>
        <div>
          <p className="font-bold text-brand-900">{row.openCritRisks}</p>
          <p className="text-xs text-slate-500">Crit. Risks</p>
        </div>
        <span className={`self-center font-bold text-xs px-2 py-1 rounded-full ${cfg.bg} ${cfg.text} border border-current`}>
          {row.riskBand}
        </span>
      </div>
    </div>
  )
}

function SiteScorePanel({ siteId, siteName }) {
  const { data: score, isLoading } = useSiteRiskScore(siteId)

  if (isLoading) return <LoadingSpinner label="Loading risk score…" />
  if (!score) return null

  const factors = [
    { name: 'Incidents',      value: score.incidentContribution },
    { name: 'Near Misses',    value: score.nearMissContribution },
    { name: 'Open Risks',     value: score.openRiskContribution },
    { name: 'Barrier Health', value: score.barrierHealthContribution },
  ]

  const scoreColor = score.score >= 60 ? '#dc2626' : score.score >= 30 ? '#d97706' : '#16a34a'

  return (
    <div className="card flex flex-col gap-4">
      <div className="flex items-center justify-between">
        <div>
          <h3 className="font-bold text-brand-900">Site Risk Score</h3>
          <p className="text-xs text-slate-500">{siteName}</p>
        </div>
        <div className="text-right">
          <p className="text-4xl font-bold" style={{ color: scoreColor }}>
            {score.score.toFixed(1)}
          </p>
          <p className="text-xs text-slate-400">out of 100</p>
          {score.isPartial && (
            <p className="text-xs text-amber-600 font-medium mt-0.5">⚠ partial data</p>
          )}
        </div>
      </div>

      <div className="h-[180px]">
        <ResponsiveContainer width="100%" height="100%">
          <BarChart data={factors} layout="vertical" margin={{ left: 20 }}>
            <XAxis type="number" domain={[0, 30]} tick={{ fontSize: 11 }} />
            <YAxis type="category" dataKey="name" tick={{ fontSize: 11 }} width={100} />
            <Tooltip formatter={v => [`${v.toFixed(1)} pts`, 'Contribution']} />
            <Bar dataKey="value" radius={[0, 4, 4, 0]}>
              {factors.map((f, i) => (
                <Cell key={i} fill={['#dc2626', '#ea580c', '#d97706', '#3b82f6'][i]} />
              ))}
            </Bar>
          </BarChart>
        </ResponsiveContainer>
      </div>
      <p className="text-xs text-slate-400">
        Score = 30% Incidents + 25% Near Misses + 25% Open Risks + 20% Barrier Health
      </p>
    </div>
  )
}

export default function RiskDashboard() {
  const [siteId, setSiteId]   = useState(null)
  const [assetId, setAssetId] = useState(null)

  const params = { siteId, assetId }
  const { data: incidents,  isLoading: incLoading }  = useIncidentSummary(params)
  const { data: nearMisses, isLoading: nmLoading }   = useNearMissSummary(params)
  const { data: heatmap = [], isLoading: heatLoading } = useRiskHeatmap(30)

  const severityData = incidents ? [
    { name: 'Critical', value: incidents.critical },
    { name: 'High',     value: incidents.high },
    { name: 'Medium',   value: incidents.medium },
    { name: 'Low',      value: incidents.low },
  ].filter(d => d.value > 0) : []

  const nmTrend = nearMisses
    ? nearMisses.total > nearMisses.priorPeriod ? 'up' : nearMisses.total < nearMisses.priorPeriod ? 'down' : 'flat'
    : null

  return (
    <div className="flex flex-col gap-6 p-6">
      <div>
        <h1 className="text-2xl font-bold text-brand-900">Incident &amp; Risk Dashboard</h1>
        <p className="text-sm text-slate-500 mt-0.5">Last 30 days · all sites</p>
      </div>

      {/* Filters */}
      <div className="card">
        <SiteSelector siteId={siteId} assetId={assetId} onSiteChange={setSiteId} onAssetChange={setAssetId} />
      </div>

      {/* KPI row */}
      <div className="grid grid-cols-2 sm:grid-cols-4 gap-4">
        <KpiTile
          label="Incidents (30d)" icon="🔴"
          value={incLoading ? '…' : incidents?.total ?? 0}
          accent={incidents?.critical > 0 ? 'red' : incidents?.high > 0 ? 'amber' : 'green'}
        />
        <KpiTile
          label="Near Misses (30d)" icon="⚠️"
          value={nmLoading ? '…' : nearMisses?.total ?? 0}
          sub={nmTrend === 'up' ? '↑ vs prior period' : nmTrend === 'down' ? '↓ vs prior period' : '→ flat vs prior period'}
          accent={nearMisses?.critical > 0 ? 'red' : 'amber'}
        />
        <KpiTile
          label="Critical Incidents" icon="🚨"
          value={incLoading ? '…' : incidents?.critical ?? 0}
          accent={incidents?.critical > 0 ? 'red' : 'green'}
        />
        <KpiTile
          label="High Near Misses" icon="⚡"
          value={nmLoading ? '…' : (nearMisses?.critical ?? 0) + (nearMisses?.high ?? 0)}
          accent={(nearMisses?.critical ?? 0) > 0 ? 'red' : 'amber'}
        />
      </div>

      <div className="grid grid-cols-1 lg:grid-cols-2 gap-6">
        {/* Incident severity breakdown */}
        <div className="card">
          <h2 className="font-bold text-brand-900 mb-4">Incident Severity Breakdown</h2>
          {incLoading ? <LoadingSpinner /> : severityData.length === 0 ? (
            <p className="text-sm text-slate-400 text-center py-8">No incidents for this period.</p>
          ) : (
            <ResponsiveContainer width="100%" height={220}>
              <PieChart>
                <Pie
                  data={severityData} dataKey="value" nameKey="name"
                  cx="50%" cy="50%" outerRadius={80} label={({ name, value }) => `${name}: ${value}`}
                >
                  {severityData.map((d, i) => (
                    <Cell key={i} fill={SEV_COLORS[d.name] ?? '#94a3b8'} />
                  ))}
                </Pie>
                <Legend />
                <Tooltip />
              </PieChart>
            </ResponsiveContainer>
          )}
        </div>

        {/* Risk score panel (only when a site is selected) */}
        {siteId ? (
          <SiteScorePanel siteId={siteId} siteName={heatmap.find(r => r.siteId === siteId)?.siteName ?? 'Selected Site'} />
        ) : (
          <div className="card flex items-center justify-center text-sm text-slate-400">
            Select a site to view its risk score breakdown
          </div>
        )}
      </div>

      {/* Heatmap */}
      <div className="card">
        <h2 className="font-bold text-brand-900 mb-4">Risk Heatmap · All Sites (30d)</h2>
        {heatLoading ? <LoadingSpinner /> : (
          <div className="flex flex-col gap-3">
            {heatmap.map(row => (
              <HeatmapRow key={row.siteId} row={row} />
            ))}
          </div>
        )}
        <p className="text-xs text-slate-400 mt-3">
          Ordered by risk band descending. Click site selector above to drill into a specific site.
        </p>
      </div>

      <QualityBanner show={incidents?.total > 0} message="Incident metrics may be partial — validate against source system records." />
    </div>
  )
}
