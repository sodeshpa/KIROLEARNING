import client from './client'

export const getIncidentSummary = (params) =>
  client.get('/risk/incidents/summary', { params }).then(r => r.data)

export const getNearMissSummary = (params) =>
  client.get('/risk/near-misses/summary', { params }).then(r => r.data)

export const getRiskHeatmap = (periodDays = 30) =>
  client.get('/risk/heatmap', { params: { periodDays } }).then(r => r.data)

export const getSiteRiskScore = (siteId) =>
  client.get(`/risk/score/${siteId}`).then(r => r.data)
