import client from './client'

export const getExecutiveKpis      = () => client.get('/executive/kpis').then(r => r.data)
export const getCriticalRisks      = () => client.get('/executive/critical-risks').then(r => r.data)
export const getBarrierHealthScore = () => client.get('/executive/barrier-health').then(r => r.data)
export const getComplianceSummary  = () => client.get('/executive/compliance').then(r => r.data)
