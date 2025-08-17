<script lang="ts" setup>
import { ref, watch } from 'vue'
import type { HeroPost } from '@/models/hero'
import type { Faction } from '@/models/faction'
import { createHero } from '@/services/hero.service'
import { useI18n } from 'vue-i18n'
import { useNotificationStore } from '@/stores/notification.store'
import { useGameStore } from '@/stores/game.store'

const props = defineProps<{
  modelValue: boolean
  hasFaction?: boolean
  factions: Faction[]
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: boolean): void
  (e: 'confirm'): void
}>()

const { t } = useI18n()
const gameStore = useGameStore()
const notificationStore = useNotificationStore()
const isOpen = ref(props.modelValue)
const heroPost = ref<HeroPost>(getDefaultHeroPost())

watch(() => props.modelValue, (val) => {
  isOpen.value = val
})

watch(isOpen, (val) => {
  emit('update:modelValue', val)
})

async function confirm() {
  if (heroPost.value.name) {
    try {
      await createHero(heroPost.value.name, gameStore.selectedGame?.id ?? 0, heroPost.value.imageLink, heroPost.value.factionId)
      notificationStore.success(t('HeroCreated'))
      isOpen.value = false
      heroPost.value = getDefaultHeroPost()
      emit('confirm')
    }
    catch(error) {
      console.error(error)
    }
  } else {
    notificationStore.error(t('NameMandatory'))
  }
}

function getDefaultHeroPost(): HeroPost {
  return {
    name: '',
    imageLink: '',
    factionId: undefined
  }
}

function cancel() {
  isOpen.value = false
  heroPost.value = getDefaultHeroPost()
}
</script>

<template>
  <v-dialog v-model="isOpen" max-width="400">
    <v-card>
      <v-card-title class="text-h4 text-center">
        {{ $t('CreateHero') }}
      </v-card-title>
      <v-card-text>
        <v-text-field
          class="pa-2"
          v-model="heroPost.name"
          :label="$t('HeroName')"
          density="compact"
          hide-details />

        <v-select
          v-if="hasFaction"
          class="pa-2"
          v-model="heroPost.factionId"
          key="id"
          item-value="id"
          item-title="name"
          :label="$t('Faction')"
          :items="factions"
          hide-details
        />

        <v-text-field
          class="pa-2"
          v-model="heroPost.imageLink"
          :label="$t('ImageUrl')"
          density="compact"
          hide-details
        />

        <div class="d-flex justify-center">
          <img v-if="heroPost.imageLink" class="px-2 pt-4" height="200" :src="heroPost.imageLink" />
        </div>
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn variant="text" color="red" @click="cancel">{{ $t('Cancel') }}</v-btn>
        <v-btn color="primary" @click="confirm">{{ $t('Create') }}</v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
