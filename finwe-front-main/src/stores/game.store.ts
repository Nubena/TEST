import type { Game } from '@/models/game'
import { defineStore } from 'pinia'
import { fetchGames } from '@/services/game.service'
import { gameStoreName } from '@/enums/localstore'

export const useGameStore = defineStore('game', {
  state: () => ({
    games: [] as Game[],
    selectedGame: null as Game | null,
  }),
  actions: {
    async initialize() {
      this.games = await fetchGames()
      const storedId = localStorage.getItem(gameStoreName)
      const found = storedId ? this.games.find(g => g.id === parseInt(storedId)) : null
      this.selectedGame = found || this.games[0]
    },
    setSelectedGame(game: Game) {
      this.selectedGame = game
    }
  },
})
