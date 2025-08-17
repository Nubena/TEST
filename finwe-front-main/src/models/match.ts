import type { Deck } from "./deck"

export interface Match {
  id: number
  date: Date,
  isVictory: boolean,
  notes: string,
  deck: Deck
}
