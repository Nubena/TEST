<script setup lang="ts">
import MenuImage from '@/components/MenuImage.vue'
import { useGameStore } from '@/stores/game.store'
import { computed } from 'vue'

const gameStore = useGameStore()
const game = computed(() => gameStore.selectedGame?.name || 'default')

</script>

<template>
  <v-row>
    <v-col cols="12" class="text-center mt-12">
      <h1>{{ $t('Dashboard') }}</h1>
    </v-col>
  </v-row>

  <v-container style="margin-top: 10%">
    <v-row
      class="fill-height"
      align="center"
      justify="center"
    >
      <v-col
        class="d-flex justify-center"
        sm="12"
        md="6"
        xl="3"
      >
        <menu-image :image="`/img/${game}/Hero.jpg`" :title="$t('Heroes')" to="heroes" />
      </v-col>
      <v-col
        v-if="gameStore.selectedGame?.hasFactions"
        class="d-flex justify-center"
        sm="12"
        md="6"
        xl="3"
      >
        <menu-image :image="`/img/${game}/Faction.jpg`" :title="$t('Factions')" to="factions" />
      </v-col>

      <v-col
        class="d-flex justify-center"
        sm="12"
        md="6"
        xl="3"
      >
        <menu-image :image="`/img/${game}/Deck.jpg`" :title="$t('Decks')" to="decks" />
      </v-col>
      <v-col
        class="d-flex justify-center"
        sm="12"
        md="6"
        xl="3"
      >
        <menu-image :image="`/img/${game}/Match.jpg`" :title="$t('Matches')" to="matches" />
      </v-col>
    </v-row>
  </v-container>
</template>

<style scoped>
h1 {
  font-size: 3rem;
  color: #222945;
  text-shadow: 2px 2px 4px rgba(0,0,0,0.3);
  text-align: center;
}
</style>
