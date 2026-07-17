import { useQuery } from '@tanstack/react-query'
import { getExecutiveKpis, getCriticalRisks, getBarrierHealthScore, getComplianceSummary } from '../api/executive'

export const useExecutiveKpis      = () => useQuery({ queryKey: ['exec-kpis'],        queryFn: getExecutiveKpis })
export const useCriticalRisks      = () => useQuery({ queryKey: ['critical-risks'],    queryFn: getCriticalRisks })
export const useBarrierHealthScore = () => useQuery({ queryKey: ['barrier-health'],    queryFn: getBarrierHealthScore })
export const useComplianceSummary  = () => useQuery({ queryKey: ['compliance'],        queryFn: getComplianceSummary })
