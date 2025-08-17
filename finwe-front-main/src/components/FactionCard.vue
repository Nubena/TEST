<script setup lang="ts">
import type { Faction } from '@/models/faction';
import { ref } from 'vue';

const props = defineProps<{
  faction: Faction
}>()

defineEmits<{
  (e: 'delete-faction', faction: Faction): void
  (e: 'update-faction', id: number, imageLink: string): void
}>()

const isEditing = ref(false)
const tempImageLink = ref('')
</script>

<template>
  <v-card elevation="4" class="faction-card">
    <div class="image-wrapper">
      <v-img
        height="200px"
        width="100%"
        :src="isEditing ? tempImageLink : props.faction.imageLink"
        cover
      />
    </div>

    <transition name="edit-slide">
      <div v-if="isEditing" class="edit-overlay">
        <h2 class="text-center pb-4">{{ $t('FactionUpdate') }}</h2>
        <v-text-field
          class="px-2"
          v-model="tempImageLink"
          :label="$t('ImageUrl')"
          density="compact"
          hide-details
        />
        <div class="d-flex justify-center">
          <img class="pa-2" :src="tempImageLink" width="220" />
        </div>
      </div>
    </transition>

    <v-card-title class="text-h5 font-weight-bold text-center">
      {{ props.faction.name }}
    </v-card-title>

    <v-card-actions class="justify-center">
      <template v-if="isEditing">
        <v-btn
          color="error"
          prepend-icon="mdi-undo"
          @click="() => { isEditing = false }"
        >{{ $t('Undo') }}</v-btn>
        <v-spacer></v-spacer>
        <v-btn
          color="primary"
          prepend-icon="mdi-content-save"
          @click="() => {
            $emit('update-faction', props.faction.id, tempImageLink)
            isEditing = false
          }"
        >{{ $t('Save') }}</v-btn>
      </template>

      <template v-else>
        <v-btn
          color="primary"
          prepend-icon="mdi-pencil"
          @click="() => {
            tempImageLink = props.faction.imageLink
            isEditing = true
          }"
        >{{ $t('Edit') }}</v-btn>
        <v-spacer></v-spacer>
        <v-btn
          color="error"
          prepend-icon="mdi-delete"
          @click="$emit('delete-faction', props.faction)"
        >{{ $t('Delete') }}</v-btn>
      </template>
    </v-card-actions>
  </v-card>
</template>

<style scoped>
.faction-card {
  position: relative;
  width: 400px;
  overflow: hidden;
}

.image-wrapper {
  height: 200px;
  width: 100%;
  position: relative;
}

.edit-overlay {
  position: absolute;
  top: 0;
  left: 0;
  height: 200px;
  width: 100%;
  background-color: white;
  z-index: 2;
  padding: 12px;
  box-sizing: border-box;
}

.edit-slide-enter-from,
.edit-slide-leave-to {
  transform: translateY(100%);
  opacity: 1;
}

.edit-slide-enter-active,
.edit-slide-leave-active {
  transition: transform 0.3s ease, opacity 0.3s ease;
}

.edit-slide-enter-to,
.edit-slide-leave-from {
  transform: translateY(0);
  opacity: 1;
}
</style>
