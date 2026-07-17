import { useQuery } from '@tanstack/react-query'
import { getSites, getAssets } from '../api/sites'

export const useSites = () =>
  useQuery({ queryKey: ['sites'], queryFn: getSites })

export const useAssets = (siteId) =>
  useQuery({
    queryKey: ['assets', siteId],
    queryFn: () => getAssets(siteId),
    enabled: !!siteId,
  })
