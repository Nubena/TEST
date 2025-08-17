import type { Hero } from '@/models/hero'
import api from '@/services/api.service'

export async function fetchHeroes(id: number): Promise<Hero[]> {
  const response = await api.get<Hero[]>('/heroes?gameId=' + id)
  return response.data
}

export async function createHero(name: string, gameId: number, imageLink: string, factionId: number|undefined): Promise<void> {
  await api.post<void>('/heroes/', { name, gameId, imageLink, factionId })
}

export async function updateHero(id: number, imageLink: string, factionId: number|undefined): Promise<void> {
  await api.put<void>('/heroes/' + id, { imageLink, factionId })
}

export async function deleteHero(id: number): Promise<void> {
  await api.delete<void>('/heroes/' + id)
}
