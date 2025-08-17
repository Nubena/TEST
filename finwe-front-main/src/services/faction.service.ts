import type { Faction } from '@/models/faction'
import api from '@/services/api.service'

export async function fetchFactions(id: number): Promise<Faction[]> {
  const response = await api.get<Faction[]>('/factions?gameId=' + id)
  return response.data
}

export async function createFaction(name: string, gameId: number, imageLink: string): Promise<void> {
  await api.post<void>('/factions/', { name, gameId, imageLink })
}

export async function updateFaction(id: number, imageLink: string): Promise<void> {
  await api.put<void>('/factions/' + id, { imageLink })
}

export async function deleteFaction(id: number): Promise<void> {
  await api.delete<void>('/factions/' + id)
}
