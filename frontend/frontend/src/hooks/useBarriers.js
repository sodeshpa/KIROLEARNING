import { useQuery } from '@tanstack/react-query'
import { getBarriers, getDegradedBarriers, getBarrierTrend } from '../api/barriers'

export const useBarriers = (siteId, assetId) =>
  useQuery({
    queryKey: ['barriers', siteId, assetId],
    queryFn: () => getBarriers({ siteId, assetId }),
  })

export const useDegradedBarriers = (siteId) =>
  useQuery({
    queryKey: ['barriers', 'degraded', siteId],
    queryFn: () => getDegradedBarriers(siteId),
  })

export const useBarrierTrend = (barrierId, periodDays = 30) =>
  useQuery({
    queryKey: ['barrier-trend', barrierId, periodDays],
    queryFn: () => getBarrierTrend(barrierId, periodDays),
    enabled: !!barrierId,
  })
