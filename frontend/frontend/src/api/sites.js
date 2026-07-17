import client from './client'

export const getSites = () =>
  client.get('/sites').then(r => r.data)

export const getAssets = (siteId) =>
  client.get(`/sites/${siteId}/assets`).then(r => r.data)
