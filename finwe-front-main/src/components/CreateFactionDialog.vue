<script lang="ts" setup>
import { ref, watch } from 'vue'
import type { FactionPost } from '@/models/faction'
import { createFaction } from '@/services/faction.service'
import { useI18n } from 'vue-i18n'
import { useNotificationStore } from '@/stores/notification.store'
import { useGameStore } from '@/stores/game.store'

const props = defineProps<{
  modelValue: boolean
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: boolean): void
  (e: 'confirm'): void
}>()

const { t } = useI18n()
const gameStore = useGameStore()
const notificationStore = useNotificationStore()
const isOpen = ref(props.modelValue)
const factionPost = ref<FactionPost>(getDefaultFactionPost())

watch(() => props.modelValue, (val) => {
  isOpen.value = val
})

watch(isOpen, (val) => {
  emit('update:modelValue', val)
})

async function confirm() {
  if (factionPost.value.name) {
    try {
      await createFaction(factionPost.value.name, gameStore.selectedGame?.id ?? 0, factionPost.value.imageLink)
      notificationStore.success(t('FactionCreated'))
      isOpen.value = false
      emit('confirm')
      factionPost.value = getDefaultFactionPost()
    }
    catch(error) {
      console.error(error)
    }
  } else {
    notificationStore.error(t('NameMandatory'))
  }
}

function getDefaultFactionPost(): FactionPost {
  return {
    name: '',
    imageLink: ''
  }
}

function cancel() {
  isOpen.value = false
  factionPost.value = getDefaultFactionPost()
}
</script>

<template>
  <v-dialog v-model="isOpen" max-width="400">
    <v-card>
      <v-card-title class="text-h4 text-center">
        {{ $t('CreateFaction') }}
      </v-card-title>
      <v-card-text>
        <v-text-field
          class="pa-2"
          v-model="factionPost.name"
          :label="$t('FactionName')"
          density="compact"
          hide-details />

        <v-text-field
          class="pa-2"
          v-model="factionPost.imageLink"
          :label="$t('ImageUrl')"
          density="compact"
          hide-details
        />

        <div class="d-flex justify-center">
          <img v-if="factionPost.imageLink" class="px-2 pt-4" width="350" :src="factionPost.imageLink" />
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
