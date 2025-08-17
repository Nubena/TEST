import type { Game } from '@/models/game'
import api from '@/services/api.service'

export async function fetchGames(): Promise<Game[]> {
  const response = await api.get<Game[]>('/games')
  return response.data
}
