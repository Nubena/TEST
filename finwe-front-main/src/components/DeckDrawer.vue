<script setup lang="ts">
import { computed, ref, watch } from 'vue'
import { useDisplay } from 'vuetify'
import type { Deck } from '@/models/deck'
import type { Hero } from '@/models/hero'
import { fetchHeroes } from '@/services/hero.service'
import { useNotificationStore } from '@/stores/notification.store'
import { useGameStore } from '@/stores/game.store'
import { useI18n } from 'vue-i18n'

const props = defineProps<{
  modelValue: boolean
  deck: Deck | null | undefined
  isEditing: boolean
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: boolean): void
  (e: 'save', deck: { name: string; description: string; heroId: number }): void
  (e: 'update', deck: { id: number; name: string; description: string; heroId: number }): void
}>()

const gameStore = useGameStore()
const notificationStore = useNotificationStore()

const { t } = useI18n()
const name = ref('')
const description = ref('')
const heroId = ref<number|null>()
const loadedHeroes = ref<Hero[]>([])

const { smAndDown } = useDisplay()

const drawerModel = computed({
  get: () => props.modelValue,
  set: (val) => emit('update:modelValue', val)
})

watch(
  () => gameStore.selectedGame,
  async (newGame) => {
    if (newGame) {
      await tryFetchHeroes(newGame.id)
    }
  },
  { immediate: true }
)

watch(
  () => props.deck,
  (deck) => {
    if (deck) {
      name.value = deck.name
      description.value = deck.description
      heroId.value = deck.hero.id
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

function close() {
  emit('update:modelValue', false)
  setDefault()
}

function save() {
  if (props.isEditing) {
    if (props.deck && heroId.value) {
      emit('update', {
        id: props.deck.id,
        name: name.value,
        description: description.value,
        heroId: heroId.value
      })
      setDefault()
    } else {
      notificationStore.error(t('NameMandatory'))
    }
  }
  else {
    if (heroId.value && name.value) {
      emit('save', {
        name: name.value,
        description: description.value,
        heroId: heroId.value
      })
      setDefault()
    } else {
      notificationStore.error(t('NameAndHeroMandatory'))
    }
  }
}

function setDefault() {
  name.value =''
  description.value = ''
  heroId.value = null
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
      <v-toolbar-title class="text-white">{{ props.isEditing ? $t('EditDeck') : $t('CreateDeck') }}</v-toolbar-title>
      <v-spacer />
      <v-btn icon @click="close">
        <v-icon>mdi-close</v-icon>
      </v-btn>
    </v-toolbar>

    <v-divider />

    <v-container>
      <v-text-field
        v-model="name"
        :label="$t('DeckName')"
        class="mb-4"
        required
      />
      <v-textarea
        v-model="description"
        :label="$t('Description')"
        rows="4"
        class="mb-6"
      />
      <v-select
        v-model="heroId"
        key="id"
        item-value="id"
        item-title="name"
        :label="$t('Hero')"
        :items="loadedHeroes"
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
