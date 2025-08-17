import type { FullDeck } from '@/models/deck'
import api from '@/services/api.service'

export async function fetchDecks(
  userId: number,
  gameId: number,
  heroIds?: number[]
): Promise<FullDeck[]> {
  const params = new URLSearchParams()
  params.append('userId', String(userId))
  params.append('gameId', String(gameId))

  if (heroIds && heroIds.length > 0) {
    heroIds.forEach(id => params.append('heroIds', String(id)))
  }

  const url = `/decks?${params.toString()}`

  const response = await api.get<FullDeck[]>(url)
  return response.data
}

export async function createDeck(userId: number, name: string, description: string, heroId: number): Promise<void> {
  await api.post<void>('/decks/', { name, description, heroId, userId })
}

export async function updateDeck(id: number, userId: number, name: string, description: string, heroId: number): Promise<void> {
  await api.put<void>('/decks/' + id, { name, description, heroId, userId })
}

export async function deleteDeck(id: number): Promise<void> {
  await api.delete<void>('/decks/' + id)
}
