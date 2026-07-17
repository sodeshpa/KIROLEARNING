import { useQuery } from '@tanstack/react-query'
import { getIncidentSummary, getNearMissSummary, getRiskHeatmap, getSiteRiskScore } from '../api/risk'

export const useIncidentSummary = (params) =>
  useQuery({
    queryKey: ['incidents-summary', params],
    queryFn: () => getIncidentSummary(params),
  })

export const useNearMissSummary = (params) =>
  useQuery({
    queryKey: ['nearmiss-summary', params],
    queryFn: () => getNearMissSummary(params),
  })

export const useRiskHeatmap = (periodDays = 30) =>
  useQuery({
    queryKey: ['risk-heatmap', periodDays],
    queryFn: () => getRiskHeatmap(periodDays),
  })

export const useSiteRiskScore = (siteId) =>
  useQuery({
    queryKey: ['risk-score', siteId],
    queryFn: () => getSiteRiskScore(siteId),
    enabled: !!siteId,
  })
