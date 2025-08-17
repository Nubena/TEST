<script lang="ts" setup>
import { ref, watch } from 'vue'

const props = defineProps<{
  modelValue: boolean
  itemLabel?: string
}>()

const emit = defineEmits<{
  (e: 'update:modelValue', value: boolean): void
  (e: 'confirm'): void
}>();

const isOpen = ref(props.modelValue)

watch(() => props.modelValue, (val) => {
  isOpen.value = val
})

watch(isOpen, (val) => {
  emit('update:modelValue', val)
})

function confirm() {
  emit('confirm')
  isOpen.value = false
}

function cancel() {
  isOpen.value = false
}
</script>

<template>
  <v-dialog v-model="isOpen" max-width="400">
    <v-card>
      <v-card-title class="text-h6">
        {{ $t('ConfirmDelete') }}
      </v-card-title>
      <v-card-text>
        {{ $t('AreYouSureToDelete') }} <strong>{{ itemLabel }}</strong> ?
        {{ $t('ThisActionCannotBeUndone') }}
      </v-card-text>
      <v-card-actions>
        <v-spacer />
        <v-btn variant="text" @click="cancel">{{ $t('Cancel') }}</v-btn>
        <v-btn color="red" variant="tonal" @click="confirm">{{ $t('Confirm') }}</v-btn>
      </v-card-actions>
    </v-card>
  </v-dialog>
</template>
