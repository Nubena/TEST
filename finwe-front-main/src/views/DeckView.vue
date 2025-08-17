<script setup lang="ts">
import type { Deck, FullDeck } from '@/models/deck'
import { onMounted, ref, watch } from 'vue'
import { fetchDecks, createDeck, updateDeck, deleteDeck } from '@/services/deck.service'
import { useNotificationStore } from '@/stores/notification.store'
import { useI18n } from 'vue-i18n'
import { useAuthStore } from '@/stores/user.store'
import { useDisplay } from 'vuetify'
import { useGameStore } from '@/stores/game.store'
import ConfirmDeleteDialog from '@/components/ConfirmDeleteDialog.vue'
import DeckEditDrawer from '@/components/DeckDrawer.vue'

const { smAndDown } = useDisplay()
const { t } = useI18n()

const search = ref('')
const loading = ref(false)
const loadedDecks = ref<FullDeck[]>([])
const openDeleteDialog = ref(false)
const deckToPerformAction = ref<Deck>()
const showEditDrawer = ref(false)
const isEditing = ref(false)

const gameStore = useGameStore()
const authStore = useAuthStore()
const notificationStore = useNotificationStore()

const headers = [
  {
    key: 'hero',
    title: t('Hero'),
    width: 100,
    align: 'center',
    sortable: false
  },
  {
    key: 'heroName',
    title: t('HeroName'),
    align: 'center'
  },
  {
    key: 'deckName',
    title: t('DeckName'),
    align: 'center'
  },
  {
    key: 'playedCount',
    title: t('PlayedCount'),
    align: 'center'
  },
  {
    key: 'percentagePlayed',
    title: t('PercentagePlayed'),
    align: 'center'
  },
  {
    key: 'winrate',
    title: t('Winrate'),
    align: 'center'
  },
  {
    key: 'description',
    title: t('Description'),
    sortable: false
  },
  {
    key: 'actions',
    title: t('Actions'),
    align: 'center',
    sortable: false
  }
] as const

onMounted(async () => {
  if (authStore.user && gameStore.selectedGame) {
    loading.value = true
    await tryFetchDecks(authStore.user!.id, gameStore.selectedGame.id)
    loading.value = false
  }
})

watch(
  () => authStore.user,
  async (user) => {
    if (user && gameStore.selectedGame) {
      loading.value = true
      await tryFetchDecks(user.id, gameStore.selectedGame.id)
      loading.value = false
    }
  },
  { immediate: true }
)

watch(
  () => gameStore.selectedGame,
  async (selected) => {
    if (selected && authStore.user && gameStore.selectedGame) {
      loading.value = true
      await tryFetchDecks(authStore.user!.id, gameStore.selectedGame.id)
      loading.value = false
    }
  },
  { immediate: true }
)

async function tryFetchDecks(userId: number, gameId: number) {
  try {
    loadedDecks.value = (await fetchDecks(userId, gameId)).map(deck => ({
      ...deck,
      heroName: deck.hero.name,
      deckName: deck.name,
    }))
  }
  catch(error) {
    console.error(error)
  }
}

async function tryCreateDeck(name: string, description: string, heroId: number) {
  loading.value = true
  try {
    await createDeck(authStore.user!.id, name, description, heroId)
    await tryFetchDecks(authStore.user!.id, gameStore.selectedGame!.id)
    notificationStore.success(t('DeckCreated'))
    showEditDrawer.value = false
  }
  catch(error) {
    console.error(error)
  }
  loading.value = false
}

async function tryUpdateDeck(id: number, name: string, description: string, heroId: number) {
  if (deckToPerformAction.value) {
    loading.value = true
    try {
      await updateDeck(id, authStore.user!.id, name, description, heroId)
      await tryFetchDecks(authStore.user!.id, gameStore.selectedGame!.id)
      notificationStore.success(t('DeckUpdated'))
      showEditDrawer.value = false
    }
    catch(error) {
      console.error(error)
    }
    loading.value = false
  }
}

async function tryDeleteDeck() {
  if (deckToPerformAction.value) {
    try {
      await deleteDeck(deckToPerformAction.value.id)
      loadedDecks.value = loadedDecks.value.filter(d => d.id !== deckToPerformAction.value?.id)
      notificationStore.success(t('DeckDeleted'))
    }
    catch(error) {
      console.error(error)
    }
  }
}

</script>

<template>
  <confirm-delete-dialog
    v-model="openDeleteDialog"
    :item-label="deckToPerformAction?.name"
    @confirm="tryDeleteDeck"
  />

  <deck-edit-drawer
    v-model="showEditDrawer"
    :deck="deckToPerformAction"
    :is-editing="isEditing"
    @save="(deck) => tryCreateDeck(deck.name, deck.description, deck.heroId)"
    @update="(deck) =>  tryUpdateDeck(deck.id, deck.name, deck.description, deck.heroId)"
  />

  <v-container>
    <v-row>
      <v-col cols="10">
        <h2 class="mb-4">{{ $t('MyDecks') }}</h2>
      </v-col>
      <v-col cols="2" class="text-right">
        <v-btn
          color="primary"
          @click="{ deckToPerformAction = undefined; showEditDrawer = true; isEditing = false; }"
        >
          {{ $t('CreateDeck') }}
        </v-btn>
      </v-col>
    </v-row>
    <v-row
      class="fill-height"
      align="center"
      justify="center"
    >
      <v-col cols="12">
        <v-card flat>
          <v-card-title class="search-bar d-flex align-center pe-2">
            <v-row>
              <v-col xs="12" md="4">
                <v-text-field
                  v-model="search"
                  density="compact"
                  :label="t('Search')"
                  prepend-inner-icon="mdi-magnify"
                  variant="solo-filled"
                  flat
                  hide-details
                  single-line
                ></v-text-field>
              </v-col>
            </v-row>
          </v-card-title>

          <v-divider></v-divider>

          <v-data-table
            v-model:search="search"
            :filter-keys="['name', 'description']"
            :items="loadedDecks"
            :headers="headers"
            :mobile="smAndDown"
            :loading="loading"
            :items-per-page="5"
            density="comfortable"
            elevation="2"
            rounded
            hover
            class="my-data-table"
          >
            <template v-slot:[`item.hero`]="{ item }">
              <v-card class="my-2 align-end-mobile" elevation="2" rounded width="70">
                <v-img
                  :src="item.hero.imageLink"
                  width="70"
                  cover
                ></v-img>
              </v-card>
            </template>

            <template v-slot:[`item.heroName`]="{ item }">
              {{ item.hero.name }}
            </template>

            <template v-slot:[`item.deckName`]="{ item }">
              {{ item.name }}
            </template>

            <template v-slot:[`item.playedCount`]="{ item }">
              <div class="text-center">{{ item.playedCount }}</div>
            </template>

            <template v-slot:[`item.percentagePlayed`]="{ item }">
              <div class="text-center">{{ item.playedCount > 0 ? item.percentagePlayed + '%' : '-' }}</div>
            </template>

            <template v-slot:[`item.winrate`]="{ item }">
              <template v-if="item.playedCount > 0">
                <div class="d-flex align-center justify-center text-center w-100">
                  <v-rating
                    :model-value="item.winrate"
                    class="mr-1"
                    color="orange-darken-2"
                    density="compact"
                    size="small"
                    readonly
                  ></v-rating>({{ item.winrate }} / 5)
                </div>
              </template>
              <template v-else>
                {{ '-' }}
              </template>
            </template>

            <template v-slot:[`item.description`]="{ item }">
              {{ item.description }}
            </template>

            <template v-slot:[`item.actions`]="{ item }">
              <div class="d-flex ga-2 justify-center">
                <v-icon color="primary" icon="mdi-pencil" size="large" @click="{ deckToPerformAction = item; isEditing = true; showEditDrawer = true; }" />
                <v-icon color="error" icon="mdi-delete" size="large" @click="{ deckToPerformAction = item; openDeleteDialog = true; }" />
              </div>
            </template>
          </v-data-table>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<style scoped>

.my-data-table {
  border-left: 8px solid rgb(var(--v-theme-secondary));
  border-right: 8px solid rgb(var(--v-theme-secondary));
  border-radius: 4px;
}

:deep(.my-data-table thead th) {
  background-color: rgb(var(--v-theme-secondary));
  color: white;
  font-weight: 600;
  transition: color 0.2s;
}

:deep(.my-data-table thead th:hover) {
  color: #B0BEC5 !important;
}

:deep(.my-data-table .v-data-table__sort-icon) {
  color: #B0BEC5 !important;
}

.search-bar {
  background-color: rgb(var(--v-theme-secondary));
  padding: 8px;
  border-top-left-radius: 8px;
  border-top-right-radius: 8px;
}

:deep(.my-data-table .v-data-table-footer) {
  background-color: rgb(var(--v-theme-secondary));
  color: white;
}

:deep(.my-data-table .v-data-table-footer * ) {
  color: white;
}

.custom-search {
  background-color: rgb(var(--v-theme-secondary));
}

.custom-search input {
  color: white;
}

.custom-search .v-field-label {
  color: rgba(255, 255, 255, 0.7);
}

.custom-search .v-icon {
  color: white;
}

@media (max-width: 959px) {
  .align-end-mobile {
    margin-left: auto;
    margin-right: 0;
  }
}

h1 {
  font-size: 3rem;
  color: #222945;
  text-shadow: 2px 2px 4px rgba(0,0,0,0.3);
  text-align: center;
}
</style>


