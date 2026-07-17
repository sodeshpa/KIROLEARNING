import { RadialBarChart, RadialBar, PolarAngleAxis, ResponsiveContainer } from 'recharts'
import {
  useExecutiveKpis, useCriticalRisks, useBarrierHealthScore, useComplianceSummary,
} from '../hooks/useExecutive'
import KpiTile from '../components/KpiTile'
import LoadingSpinner from '../components/LoadingSpinner'

const COMPLIANCE_CONFIG = {
  Compliant:    { bg: 'bg-rag-greenBg', text: 'text-rag-green',  dot: 'bg-rag-green' },
  NonCompliant: { bg: 'bg-rag-redBg',   text: 'text-rag-red',    dot: 'bg-rag-red' },
  Unknown:      { bg: 'bg-slate-100',   text: 'text-slate-500',  dot: 'bg-slate-400' },
}

function HealthGauge({ score }) {
  const colour = score >= 75 ? '#16a34a' : score >= 50 ? '#d97706' : '#dc2626'
  const data = [{ value: score, fill: colour }]

  return (
    <div className="flex flex-col items-center">
      <ResponsiveContainer width="100%" height={180}>
        <RadialBarChart
          cx="50%" cy="80%" innerRadius="60%" outerRadius="100%"
          startAngle={180} endAngle={0} data={data}
        >
          <PolarAngleAxis type="number" domain={[0, 100]} tick={false} />
          <RadialBar dataKey="value" background={{ fill: '#f1f5f9' }} cornerRadius={8} />
        </RadialBarChart>
      </ResponsiveContainer>
      <p className="text-4xl font-bold -mt-10" style={{ color: colour }}>
        {score.toFixed(1)}%
      </p>
      <p className="text-xs text-slate-500 mt-1">Barrier Health Score</p>
    </div>
  )
}

function BarrierBreakdownRow({ label, count, total, color }) {
  const pct = total > 0 ? (count / total) * 100 : 0
  return (
    <div className="flex items-center gap-3">
      <span className="w-16 text-sm font-medium" style={{ color }}>{label}</span>
      <div className="flex-1 bg-slate-100 rounded-full h-2">
        <div className="h-2 rounded-full transition-all" style={{ width: `${pct}%`, backgroundColor: color }} />
      </div>
      <span className="text-sm font-semibold w-8 text-right">{count}</span>
    </div>
  )
}

export default function ExecutiveCockpit() {
  const { data: kpis,        isLoading: kpisLoading }    = useExecutiveKpis()
  const { data: critRisks = [], isLoading: risksLoading } = useCriticalRisks()
  const { data: health,      isLoading: healthLoading }  = useBarrierHealthScore()
  const { data: compliance,  isLoading: compLoading }    = useComplianceSummary()

  return (
    <div className="flex flex-col gap-6 p-6">
      {/* Header */}
      <div className="flex items-start justify-between">
        <div>
          <h1 className="text-2xl font-bold text-brand-900">Executive HSE Cockpit</h1>
          <p className="text-sm text-slate-500 mt-0.5">Portfolio-level HSE posture · all sites</p>
        </div>
        <span className="text-xs text-slate-400 bg-slate-100 px-3 py-1.5 rounded-lg">
          Last updated: {new Date().toLocaleDateString()}
        </span>
      </div>

      {/* KPI tiles */}
      {kpisLoading ? <LoadingSpinner label="Loading KPIs…" /> : (
        <div className="grid grid-cols-2 lg:grid-cols-4 gap-4">
          <KpiTile
            label="Barrier Health Score"
            value={kpis ? `${kpis.barrierHealthScore}%` : '—'}
            icon="🛡️"
            accent={kpis?.barrierHealthScore >= 75 ? 'green' : kpis?.barrierHealthScore >= 50 ? 'amber' : 'red'}
            sub={`Across ${kpis?.totalSites ?? 0} sites`}
          />
          <KpiTile
            label="Open Critical Risks"
            value={kpis?.openCriticalRisks ?? '—'}
            icon="🚨"
            accent={kpis?.openCriticalRisks === 0 ? 'green' : 'red'}
            sub="Requiring immediate action"
          />
          <KpiTile
            label="Incidents (MTD)"
            value={kpis?.incidentsMtd ?? '—'}
            icon="📋"
            accent={kpis?.incidentsMtd === 0 ? 'green' : 'amber'}
            sub="Month to date"
          />
          <KpiTile
            label="Compliance Rate"
            value={kpis ? `${kpis.complianceRate}%` : '—'}
            icon="✅"
            accent={kpis?.complianceRate === 100 ? 'green' : kpis?.complianceRate >= 50 ? 'amber' : 'red'}
            sub="Sites in compliance"
          />
        </div>
      )}

      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Barrier health gauge */}
        <div className="card">
          <h2 className="font-bold text-brand-900 mb-2">Barrier Health</h2>
          {healthLoading ? <LoadingSpinner /> : health ? (
            <>
              <HealthGauge score={health.score} />
              <div className="mt-4 flex flex-col gap-2">
                <BarrierBreakdownRow label="Green" count={health.green} total={health.total} color="#16a34a" />
                <BarrierBreakdownRow label="Amber" count={health.amber} total={health.total} color="#d97706" />
                <BarrierBreakdownRow label="Red"   count={health.red}   total={health.total} color="#dc2626" />
              </div>
              <p className="text-xs text-slate-400 text-center mt-3">{health.total} active barriers monitored</p>
            </>
          ) : null}
        </div>

        {/* Open critical risks */}
        <div className="card lg:col-span-2">
          <h2 className="font-bold text-brand-900 mb-4">Open Critical Risks</h2>
          {risksLoading ? <LoadingSpinner /> : critRisks.length === 0 ? (
            <div className="flex flex-col items-center justify-center py-10 gap-2 text-slate-400">
              <span className="text-3xl">✅</span>
              <p className="text-sm font-medium text-slate-600">No open critical risks</p>
            </div>
          ) : (
            <div className="flex flex-col gap-3 max-h-72 overflow-y-auto">
              {critRisks.map(r => (
                <div key={r.riskId} className="flex items-start gap-3 rounded-lg bg-red-50 border border-red-100 px-4 py-3">
                  <span className="text-rag-red font-bold text-sm mt-0.5">⚡</span>
                  <div className="flex-1 min-w-0">
                    <p className="text-sm font-medium text-brand-900 leading-snug">{r.riskDescription}</p>
                    <p className="text-xs text-slate-500 mt-0.5">{r.siteName}</p>
                  </div>
                  <span className="text-xs font-semibold text-rag-red whitespace-nowrap">
                    {r.daysOpen}d open
                  </span>
                </div>
              ))}
            </div>
          )}
        </div>
      </div>

      {/* Compliance summary */}
      <div className="card">
        <h2 className="font-bold text-brand-900 mb-4">Compliance Summary</h2>
        {compLoading ? <LoadingSpinner /> : compliance ? (
          <>
            {/* Count pills */}
            <div className="flex gap-4 mb-5">
              {[
                { label: 'Compliant',     count: compliance.compliant,    key: 'Compliant' },
                { label: 'Non-Compliant', count: compliance.nonCompliant, key: 'NonCompliant' },
                { label: 'Unknown',       count: compliance.unknown,      key: 'Unknown' },
              ].map(({ label, count, key }) => {
                const cfg = COMPLIANCE_CONFIG[key]
                return (
                  <div key={key} className={`flex items-center gap-2 px-4 py-2 rounded-full ${cfg.bg}`}>
                    <span className={`h-2 w-2 rounded-full ${cfg.dot}`} aria-hidden="true" />
                    <span className={`text-sm font-semibold ${cfg.text}`}>{count} {label}</span>
                  </div>
                )
              })}
            </div>

            {/* Per-site rows */}
            <div className="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 gap-3">
              {compliance.sites.map(site => {
                const cfg = COMPLIANCE_CONFIG[site.status] ?? COMPLIANCE_CONFIG.Unknown
                return (
                  <div key={site.siteId} className={`rounded-lg px-4 py-3 border ${cfg.bg}`}>
                    <div className="flex items-center gap-2 mb-1">
                      <span className={`h-2 w-2 rounded-full flex-shrink-0 ${cfg.dot}`} aria-hidden="true" />
                      <p className={`font-semibold text-sm ${cfg.text}`}>{site.siteName}</p>
                    </div>
                    {site.notes && (
                      <p className="text-xs text-slate-500 ml-4">{site.notes}</p>
                    )}
                  </div>
                )
              })}
            </div>
          </>
        ) : null}
      </div>
    </div>
  )
}
