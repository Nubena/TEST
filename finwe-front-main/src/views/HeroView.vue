<script setup lang="ts">
import type { Hero } from '@/models/hero'
import { fetchHeroes, updateHero, deleteHero } from '@/services/hero.service'
import { useNotificationStore } from '@/stores/notification.store'
import { useI18n } from 'vue-i18n'
import { useGameStore } from '@/stores/game.store'
import { ref, watch } from 'vue'
import HeroCard from '@/components/HeroCard.vue'
import ConfirmDeleteDialog from '@/components/ConfirmDeleteDialog.vue'
import CreateHeroDialog from '@/components/CreateHeroDialog.vue'
import { fetchFactions } from '@/services/faction.service'
import type { Faction } from '@/models/faction'

const { t } = useI18n()

const gameStore = useGameStore()
const notificationStore = useNotificationStore()
const loadedHeroes = ref<Hero[]>([])
const openDeleteDialog = ref(false)
const openCreateDialog = ref(false)
const heroToDelete = ref<Hero | null>(null)
const loadedFactions = ref<Faction[]>([])

watch(
  () => gameStore.selectedGame,
  async (selected) => {
    if (selected) {
      await tryFetchHeroes(selected.id)
      await tryFetchFactions(selected.id)
    }
  },
  { immediate: true }
)

async function tryFetchHeroes(gameId: number) {
  try {
    loadedHeroes.value = await fetchHeroes(gameId)
  }
  catch(error) {
    console.error(error)
  }
}

async function tryUpdateHero(heroId: number, imageLink: string, factionId: number|undefined) {
  try {
    await updateHero(heroId, imageLink, factionId)
    notificationStore.success(t('HeroUpdated'))
  }
  catch(error) {
    console.error(error)
  }
  await tryFetchHeroes(gameStore.selectedGame!.id)
}

function tryDeleteHero() {
  try {
    deleteHero(heroToDelete.value!.id)
    loadedHeroes.value = loadedHeroes.value.filter(h => h.id !== heroToDelete.value!.id)
    heroToDelete.value = null
    notificationStore.success(t('HeroDeleted'))
  }
  catch(error) {
    console.error(error)
  }
}

async function tryFetchFactions(gameId: number) {
  try {
    loadedFactions.value = await fetchFactions(gameId)
  }
  catch(error) {
    console.error(error)
  }
}

</script>

<template>
  <confirm-delete-dialog
    v-model="openDeleteDialog"
    :item-label="heroToDelete?.name"
    @confirm="tryDeleteHero"
  />

  <create-hero-dialog
    v-model="openCreateDialog"
    :has-faction="gameStore.selectedGame?.hasFactions"
    :factions="loadedFactions"
    @confirm="tryFetchHeroes(gameStore.selectedGame?.id ?? 0)"
  />

  <v-container>
    <v-row>
      <v-col cols="10">
        <h2 class="mb-4">{{ $t('Heroes') }}</h2>
      </v-col>
      <v-col cols="2" class="text-right">
        <v-btn
          color="primary"
          @click="openCreateDialog = true"
        >
          {{ $t('CreateHero') }}
        </v-btn>
      </v-col>
    </v-row>

    <v-row
      class="fill-height"
      align="center"
      justify="center"
    >
      <v-col
        v-for="hero in loadedHeroes"
        :key="hero.id"
        class="d-flex justify-center"
        xs="12"
        sm="6"
        lg="4"
        xl="3"
      >
        <hero-card
          :hero="hero"
          :has-faction="gameStore.selectedGame?.hasFactions"
          :factions="loadedFactions"
          @update-hero="(heroId, imageLink, factionId) => tryUpdateHero(heroId, imageLink, factionId)"
          @delete-hero="(heroReceived) => { heroToDelete = heroReceived; openDeleteDialog = true; }" />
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
