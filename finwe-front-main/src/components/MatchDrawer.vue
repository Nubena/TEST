<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useDisplay } from 'vuetify'
import { useNotificationStore } from '@/stores/notification.store'
import { useGameStore } from '@/stores/game.store'
import { useI18n } from 'vue-i18n'
import type { Match } from '@/models/match'
import type { Deck } from '@/models/deck'
import { fetchDecks } from '@/services/deck.service'

const props = defineProps<{
  modelValue: boolean
  match: Match | null | undefined
  isEditing: boolean
  userId: number | undefined
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: boolean): void
  (e: 'save', match: { date: Date; notes: string; isVictory: boolean; deckId: number }): void
  (e: 'update', deck: { id: number; date: Date; notes: string; isVictory: boolean; deckId: number }): void
}>()

const gameStore = useGameStore()
const notificationStore = useNotificationStore()

const { t } = useI18n()
const isVictory = ref(false)
const date = ref<Date>(new Date())
const notes = ref('')
const deckId = ref<number|null>()
const loadedDecks = ref<Deck[]>([])
const menu = ref(false)
const dateInput = ref("")

const drawerModel = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

const { smAndDown } = useDisplay()

watch(
  () => gameStore.selectedGame,
  async (newGame) => {
    if (newGame) {
      await tryFetchDecks(newGame.id)
    }
  },
  { immediate: true }
)

watch(
  () => props.match,
  (match) => {
    if (match) {
      date.value = match.date
      notes.value = match.notes
      deckId.value = match.deck.id
      isVictory.value = match.isVictory
    }
  },
  { immediate: true }
)

async function tryFetchDecks(gameId: number) {
  try {
    if (props.userId !== undefined) {
      loadedDecks.value = await fetchDecks(props.userId, gameId)
    }
  }
  catch(error) {
    console.error(error)
  }
}

function close() {
  emit('update:modelValue', false)
  setDefault()
}

function save() {
  if (props.isEditing) {
    if (props.match && deckId.value) {
      emit('update', {
        id: props.match.id,
        date: date.value,
        notes: notes.value,
        isVictory: isVictory.value,
        deckId: deckId.value
      })
      setDefault()
    } else {
      notificationStore.error(t('DeckMandatory'))
    }
  }
  else {
    if (deckId.value && date.value) {
      emit('save', {
        date: date.value,
        notes: notes.value,
        isVictory: isVictory.value,
        deckId: deckId.value
      })
      setDefault()
    } else {
      notificationStore.error(t('DeckMandatory'))
    }
  }
}

function setDefault() {
  date.value = new Date()
  notes.value = ''
  deckId.value = null
  isVictory.value = false
}

function updateDateInput(newDate: Date) {
  if (newDate) {
    dateInput.value = new Intl.DateTimeFormat("fr-FR").format(new Date(newDate))
    menu.value = false
  }
}

function parseDateInput() {
  if (!dateInput.value) {
    date.value = new Date()
    return
  }
  const parts = dateInput.value.split("/")
  if (parts.length === 3) {
    const [day, month, year] = parts.map(Number)
    const parsedDate = new Date(year, month - 1, day)
    date.value = new Date(parsedDate.toISOString().slice(0, 10))
  }
}
</script>

<template>
  <v-navigation-drawer
    v-model="drawerModel"
    location="right"
    temporary
    :width="smAndDown ? '100%' : 400"
  >
    <v-toolbar flat class="bg-primary">
      <v-toolbar-title class="text-white">{{ props.isEditing ? $t('EditMatch') : $t('AddMatch') }}</v-toolbar-title>
      <v-spacer />
      <v-btn icon @click="close">
        <v-icon>mdi-close</v-icon>
      </v-btn>
    </v-toolbar>

    <v-divider />

    <v-container>
      <v-select
        v-model="deckId"
        key="id"
        item-value="id"
        item-title="name"
        :label="$t('Deck')"
        :items="loadedDecks"
        hide-details
        class="mb-4"
      />
      <v-menu
        v-model="menu"
        :close-on-content-click="false"
        transition="scale-transition"
        offset-y
      >
        <template #activator="{ props }">
          <v-text-field
            v-model="dateInput"
            :label="$t('Date')"
            placeholder="jj/mm/aaaa"
            v-bind="props"
            @blur="parseDateInput"
          />
        </template>

        <v-date-picker
          v-model="date"
          @update:modelValue="updateDateInput"
          color="primary"
          locale="fr"
        />
      </v-menu>
      <v-textarea
        v-model="notes"
        :label="$t('Notes')"
        rows="4"
        class="mb-4"
        hide-details
      />
      <v-checkbox
        v-model="isVictory"
        :label="$t('Victory')"
        class="mb-4"
        hide-details
      />
      <v-btn
        color="primary"
        prepend-icon="mdi-content-save"
        block
        @click="save"
      >
        {{ $t('Save') }}
      </v-btn>
    </v-container>
  </v-navigation-drawer>
</template>
