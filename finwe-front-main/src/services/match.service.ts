import type { Match } from '@/models/match'
import api from '@/services/api.service'

export async function fetchMatches(
  gameId: number,
  userId: number,
  factionId?: number,
  heroId?: number,
  deckId?: number,
  startDate?: Date,
  endDate?: Date) : Promise<Match[]> {
  let url = `/matches?gameId=${gameId}&userId=${userId}`
  if (factionId !== undefined) {
    url += `&factionId=${factionId}`
  }
  if (heroId !== undefined) {
    url += `&heroId=${heroId}`
  }
  if (deckId !== undefined) {
    url += `&deckId=${deckId}`
  }
  if (startDate !== undefined) {
    url += `&startDate=${startDate.toISOString()}`
  }
  if (endDate !== undefined) {
    url += `&endDate=${endDate.toISOString()}`
  }
  const response = await api.get<Match[]>(url)
  return response.data
}

export async function createMatch(date: Date, deckId: number, notes: string, isVictory: boolean): Promise<void> {
  await api.post<void>('/matches/', { date, deckId, notes, isVictory })
}

export async function updateMatch(id: number, date: Date, deckId: number, notes: string, isVictory: boolean): Promise<void> {
  await api.put<void>('/matches/' + id, { date, deckId, notes, isVictory })
}

export async function deleteDeck(id: number): Promise<void> {
  await api.delete<void>('/matches/' + id)
}
