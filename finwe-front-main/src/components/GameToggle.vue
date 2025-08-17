<script setup lang="ts">
import { computed } from 'vue'
import { gameStoreName } from '@/enums/localstore'
import { useGameStore } from '@/stores/game.store'

const gameStore = useGameStore()

const selectedGame = computed({
  get: () => gameStore.selectedGame,
  set: (val) => {
    if (val) {
      gameStore.setSelectedGame(val)
      localStorage.setItem(gameStoreName, val.id.toString())
    }
  },
})
</script>

<template>
  <label>
    <v-select
      v-model="selectedGame"
      :items="gameStore.games"
      :disabled="!gameStore.games.length"
      item-title="name"
      outlined
      dense
      hide-no-data
      hide-details
      return-object
    />
  </label>
</template>
