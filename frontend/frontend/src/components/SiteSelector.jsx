import { useSites, useAssets } from '../hooks/useSites'

export default function SiteSelector({ siteId, assetId, onSiteChange, onAssetChange, showAsset = true }) {
  const { data: sites = [], isLoading: sitesLoading } = useSites()
  const { data: assets = [], isLoading: assetsLoading } = useAssets(siteId)

  return (
    <div className="flex flex-wrap gap-3 items-center">
      {/* Site */}
      <div className="flex flex-col gap-1">
        <label htmlFor="site-select" className="text-xs font-medium text-slate-500 uppercase tracking-wide">
          Site
        </label>
        <select
          id="site-select"
          value={siteId ?? ''}
          onChange={e => {
            onSiteChange(e.target.value || null)
            onAssetChange?.(null)
          }}
          disabled={sitesLoading}
          className="rounded-lg border border-slate-200 bg-white px-3 py-2 text-sm shadow-sm focus:outline-none focus:ring-2 focus:ring-brand-800 min-w-[220px]"
        >
          <option value="">All Sites</option>
          {sites.map(s => (
            <option key={s.siteId} value={s.siteId}>{s.siteName}</option>
          ))}
        </select>
      </div>

      {/* Asset */}
      {showAsset && (
        <div className="flex flex-col gap-1">
          <label htmlFor="asset-select" className="text-xs font-medium text-slate-500 uppercase tracking-wide">
            Asset
          </label>
          <select
            id="asset-select"
            value={assetId ?? ''}
            onChange={e => onAssetChange?.(e.target.value || null)}
            disabled={!siteId || assetsLoading}
            className="rounded-lg border border-slate-200 bg-white px-3 py-2 text-sm shadow-sm focus:outline-none focus:ring-2 focus:ring-brand-800 min-w-[200px] disabled:opacity-50"
          >
            <option value="">All Assets</option>
            {assets.map(a => (
              <option key={a.assetId} value={a.assetId}>{a.assetName}</option>
            ))}
          </select>
        </div>
      )}
    </div>
  )
}
