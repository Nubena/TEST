import type { Faction } from "./faction"

export interface Hero {
  id: number
  name: string
  imageLink: string,
  gameId: number,
  faction: Faction | null
}

export interface HeroPost {
  name: string
  imageLink: string,
  factionId: number | undefined
}
