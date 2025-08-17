<script setup lang="ts">
import { onMounted, ref, computed, watch } from 'vue'
import { useGameStore } from '@/stores/game.store'
import { useAuthStore } from '@/stores/user.store'
import { fetchHeroes } from '@/services/hero.service'
import { fetchDecks } from '@/services/deck.service'
import { fetchFactions } from '@/services/faction.service'
import { createMatch, fetchMatches, updateMatch } from '@/services/match.service'
import type { Hero } from '@/models/hero'
import type { FullDeck } from '@/models/deck'
import type { Faction } from '@/models/faction'
import type { Match } from '@/models/match'
import MatchEditDrawer from '@/components/MatchDrawer.vue'
import { useI18n } from 'vue-i18n'
import { useNotificationStore } from '@/stores/notification.store'

const { t } = useI18n()
const loading = ref(false)
const gameStore = useGameStore()
const authStore = useAuthStore()
const notificationStore = useNotificationStore()

const dateMatch = ref<Date[] | null>(null)
const selectedFaction = ref<number | null>(null)
const selectedHero = ref<number | null>(null)
const selectedDeck = ref<number | null>(null)
const loadedFactions = ref<Faction[]>([])
const loadedHeroes = ref<Hero[]>([])
const loadedDecks = ref<FullDeck[]>([])
const loadedMatches = ref<Match[]>([])
const showEditDrawer = ref(false)
const searchPanel = ref([0])
const isEditing = ref(false)
const matchToPerformAction = ref<Match>()

const filteredFactions = computed(() => {
  if (!selectedHero.value && !selectedDeck.value) return loadedFactions.value
  let factions = loadedFactions.value

  if (selectedHero.value) {
    const hero = loadedHeroes.value.find(h => h.id === selectedHero.value)
    if (hero?.faction?.id) factions = factions.filter(f => f.id === hero.faction!.id)
  }
  if (selectedDeck.value) {
    const deck = loadedDecks.value.find(d => d.id === selectedDeck.value)
    if (deck?.hero?.faction?.id) factions = factions.filter(f => f.id === deck.hero.faction!.id)
  }
  return factions
})

const filteredHeroes = computed(() => {
  if (!selectedFaction.value && !selectedDeck.value) return loadedHeroes.value
  let heroes = loadedHeroes.value

  if (selectedFaction.value) {
    heroes = heroes.filter(h => h.faction?.id === selectedFaction.value)
  }
  if (selectedDeck.value) {
    const deck = loadedDecks.value.find(d => d.id === selectedDeck.value)
    if (deck) heroes = heroes.filter(h => h.id === deck.hero.id)
  }
  return heroes
})

const filteredDecks = computed(() => {
  if (!selectedHero.value && !selectedFaction.value) return loadedDecks.value
  let decks = loadedDecks.value

  if (selectedHero.value) decks = decks.filter(d => d.hero.id === selectedHero.value)
  if (selectedFaction.value) decks = decks.filter(d => d.hero.faction?.id === selectedFaction.value)

  return decks
})

const matchesByDate = computed(() => {
  const groups: Record<string, Match[]> = {}

  loadedMatches.value.forEach(m => {
    const dateKey = new Date(m.date).toLocaleDateString('fr-FR', {
      weekday: 'long',
      day: 'numeric',
      month: 'long'
    })
    if (!groups[dateKey]) groups[dateKey] = []
    groups[dateKey].push(m)
  })

  for (const key in groups) {
    groups[key].sort((a, b) => new Date(b.date).getTime() - new Date(a.date).getTime())
  }

  return groups
})

onMounted(loadAll)

watch(
  () => [authStore.user, gameStore.selectedGame],
  async ([user, game]) => {
    if (user && game) await loadAll()
  },
  { immediate: true }
)

async function loadAll() {
  if (!authStore.user || !gameStore.selectedGame) return
  loading.value = true
  try {
    const gameId = gameStore.selectedGame.id
    const userId = authStore.user.id

    loadedHeroes.value = await fetchHeroes(gameId)
    loadedDecks.value = await fetchDecks(userId, gameId)
    loadedFactions.value = gameStore.selectedGame.hasFactions
      ? await fetchFactions(gameId)
      : []
    //await loadMatches()
  } catch (err) {
    console.error(err)
  } finally {
    loading.value = false
  }
}

async function loadMatches() {
  if (!authStore.user || !gameStore.selectedGame) return
  loading.value = true
  try {
    loadedMatches.value = await fetchMatches(
      gameStore.selectedGame.id,
      authStore.user.id,
      selectedFaction.value || undefined,
      selectedHero.value || undefined,
      selectedDeck.value || undefined,
      dateMatch.value ? dateMatch.value[0] : undefined,
      dateMatch.value ? dateMatch.value[1] : undefined
    )
  } catch (err) {
    console.error(err)
  } finally {
    loading.value = false
  }
}

function searchAndClose() {
  loadMatches()
  searchPanel.value = []
}

async function tryFetchMatches(userId: number, gameId: number) {
  try {
    loadedMatches.value = await fetchMatches(gameId, userId)
  }
  catch(error) {
    console.error(error)
  }
}

async function tryCreateMatch(date: Date, deckId: number, notes: string, isVictory: boolean) {
  loading.value = true
  try {
    await createMatch(date, deckId, notes, isVictory)
    await tryFetchMatches(authStore.user!.id, gameStore.selectedGame!.id)
    notificationStore.success(t('MatchCreated'))
    showEditDrawer.value = false
  }
  catch(error) {
    console.error(error)
  }
  loading.value = false
}

async function tryUpdateMatch(id: number, date: Date, deckId: number, notes: string, isVictory: boolean) {
  if (matchToPerformAction.value) {
    loading.value = true
    try {
      await updateMatch(id, date, deckId, notes, isVictory)
      await tryFetchMatches(authStore.user!.id, gameStore.selectedGame!.id)
      notificationStore.success(t('MatchUpdated'))
      showEditDrawer.value = false
    }
    catch(error) {
      console.error(error)
    }
    loading.value = false
  }
}
</script>

<template>
  <v-container>
    <v-row>
      <v-col cols="10">
        <h2 class="mb-4">{{ $t('MatchesHistory') }}</h2>
      </v-col>
      <v-col cols="2" class="text-right">
        <v-btn
          color="primary"
          @click="showEditDrawer = true; isEditing = false; matchToPerformAction = undefined"
        >
          {{ $t('AddMatch') }}
        </v-btn>
      </v-col>
    </v-row>

    <v-expansion-panels v-model="searchPanel">
      <v-expansion-panel>
        <v-expansion-panel-title>
          {{ $t('SearchFilters') }}
        </v-expansion-panel-title>
        <v-expansion-panel-text>
          <v-row>
            <v-col cols="12" md="3">
              <v-date-input
                v-model="dateMatch"
                :label="$t('MatchDate')"
                multiple="range"
              />
            </v-col>
            <v-col cols="12" md="3" v-if="gameStore.selectedGame?.hasFactions">
              <v-select
                v-model="selectedFaction"
                :items="filteredFactions"
                item-value="id"
                item-title="name"
                :label="$t('Factions')"
                clearable
              />
            </v-col>
            <v-col cols="12" md="3">
              <v-select
                v-model="selectedHero"
                :items="filteredHeroes"
                item-value="id"
                item-title="name"
                :label="$t('Heroes')"
                clearable
              />
            </v-col>
            <v-col cols="12" md="3">
              <v-select
                v-model="selectedDeck"
                :items="filteredDecks"
                item-value="id"
                item-title="name"
                :label="$t('Decks')"
                clearable
              />
            </v-col>
          </v-row>
          <v-row>
            <v-col cols="12" class="text-right">
              <v-btn color="primary" @click="searchAndClose">
                {{ $t('Search') }}
              </v-btn>
            </v-col>
          </v-row>
        </v-expansion-panel-text>
      </v-expansion-panel>
    </v-expansion-panels>

    <match-edit-drawer
      v-model="showEditDrawer"
      :match="matchToPerformAction"
      :is-editing="isEditing"
      :user-id="authStore.user?.id"
      @save="(match) => tryCreateMatch(match.date, match.deckId, match.notes, match.isVictory)"
      @update="(match) => tryUpdateMatch(match.id, match.date, match.deckId, match.notes, match.isVictory)"
    />

    <v-row>
      <template v-for="date in Object.keys(matchesByDate).sort((a, b) => {
        const dateA = new Date(matchesByDate[a][0].date).getTime()
        const dateB = new Date(matchesByDate[b][0].date).getTime()
        return dateB - dateA
      })" :key="date">
        <v-col cols="12">
          <h3 class="mt-8 mb-4">{{ date.charAt(0).toUpperCase() + date.slice(1) }}</h3>
        </v-col>
        <v-col v-for="match in matchesByDate[date]" :key="match.id" cols="12" md="4">
          <v-card
            class="match-card"
            :class="match.isVictory ? 'victory' : 'defeat'"
          >
            <v-card-title class="d-flex align-center">
              <v-avatar size="64" class="me-3">
                <v-img :src="match.deck.hero.imageLink" alt="Hero" cover />
              </v-avatar>

              <div>
                <div class="font-weight-bold">
                  {{ match.deck.name }}
                </div>
                <small>{{ match.deck.hero.name }} {{ match.deck.hero.faction ? (' - ' + match.deck.hero.faction.name) : '' }} </small><br>
              </div>

              <v-spacer></v-spacer>
              <span
                :class="match.isVictory ? 'text-success' : 'text-error'"
                class="font-weight-bold"
              >
                {{ match.isVictory ? $t('Victory') : $t('Defeat') }}
              </span>
            </v-card-title>

            <v-card-text>
              {{ match.notes || $t('NoNote') }}
            </v-card-text>
          </v-card>
        </v-col>
      </template>
    </v-row>
  </v-container>
</template>

<style scoped>
.match-card {
  border-left: 6px solid transparent;
  transition: 0.2s;
}

.match-card.victory {
  border-left-color: #4CAF50; /* Vert */
  background-color: rgba(76, 175, 80, 0.05);
}

.match-card.defeat {
  border-left-color: #F44336; /* Rouge */
  background-color: rgba(244, 67, 54, 0.05);
}

.faction-badge {
  position: absolute;
  bottom: -4px;
  right: -4px;
  border: 2px solid white;
}

</style>
