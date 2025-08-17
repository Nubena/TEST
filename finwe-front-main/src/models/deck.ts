import type { Hero } from "./hero"

export interface Deck {
  id: number
  name: string
  gameId: number
  description: string,
  hero: Hero
}

export interface FullDeck {
  id: number
  name: string
  gameId: number
  description: string,
  hero: Hero,
  lastPlayedDate: Date,
  playedCount: number,
  percentagePlayed: number,
  winrate: number
}
