<script setup lang="ts">
import type { Faction } from '@/models/faction'
import { fetchFactions, updateFaction, deleteFaction } from '@/services/faction.service'
import { useNotificationStore } from '@/stores/notification.store'
import { useI18n } from 'vue-i18n'
import { useGameStore } from '@/stores/game.store'
import { ref, watch } from 'vue'
import FactionCard from '@/components/FactionCard.vue'
import ConfirmDeleteDialog from '@/components/ConfirmDeleteDialog.vue'
import CreateFactionDialog from '@/components/CreateFactionDialog.vue'

const { t } = useI18n()
const notificationStore = useNotificationStore()

const gameStore = useGameStore()
const loadedFactions = ref<Faction[]>([])
const openDialog = ref(false)
const openCreateDialog = ref(false)
const factionToDelete = ref<Faction | null>(null)

watch(
  () => gameStore.selectedGame,
  async (selected) => {
    if (selected) {
      try {
        loadedFactions.value = await fetchFactions(gameStore.selectedGame!.id)
      }
      catch(error) {
        console.error(error)
      }
    }
  },
  { immediate: true }
)

async function tryFetchFactions(gameId: number) {
  try {
    loadedFactions.value = await fetchFactions(gameId)
  }
  catch(error) {
    console.error(error)
  }
}

async function tryUpdateFaction(factionId: number, imageLink: string) {
  try {
    await updateFaction(factionId, imageLink)
    notificationStore.success(t('FactionUpdated'))
  }
  catch(error) {
    console.error(error)
  }
  await tryFetchFactions(gameStore.selectedGame!.id)
}

function tryDeleteFaction() {
  try {
    deleteFaction(factionToDelete.value!.id)
    loadedFactions.value = loadedFactions.value.filter(h => h.id !== factionToDelete.value!.id)
    factionToDelete.value = null
    notificationStore.success(t('FactionDeleted'))
  }
  catch(error) {
    console.error(error)
  }
}

</script>

<template>
  <confirm-delete-dialog
    v-model="openDialog"
    item-label="test"
    @confirm="tryDeleteFaction"
  />

  <create-faction-dialog
    v-model="openCreateDialog"
    @confirm="tryFetchFactions(gameStore.selectedGame?.id ?? 0)"
  />

  <v-container>
    <v-row>
      <v-col cols="10">
        <h2 class="mb-4">{{ $t('Factions') }}</h2>
      </v-col>
      <v-col cols="2" class="text-right">
        <v-btn
          color="primary"
          @click="openCreateDialog = true"
        >
          {{ $t('CreateFaction') }}
        </v-btn>
      </v-col>
    </v-row>
    <v-row
      class="fill-height"
      align="center"
      justify="center"
    >
      <v-col
        v-for="faction in loadedFactions"
        :key="faction.id"
        class="d-flex justify-center"
        sm="12"
        md="6"
        xl="4"
      >
        <faction-card
          :faction="faction"
          @update-faction="(factionId, imageLink) => tryUpdateFaction(factionId, imageLink)"
          @delete-faction="(faction) => { factionToDelete = faction; openDialog = true; }" />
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
