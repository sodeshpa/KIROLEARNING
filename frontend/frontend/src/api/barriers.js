import client from './client'

export const getBarriers = (params) =>
  client.get('/barriers', { params }).then(r => r.data)

export const getDegradedBarriers = (siteId) =>
  client.get('/barriers/degraded', { params: siteId ? { siteId } : {} }).then(r => r.data)

export const getBarrierTrend = (barrierId, periodDays = 30) =>
  client.get(`/barriers/${barrierId}/trend`, { params: { periodDays } }).then(r => r.data)
