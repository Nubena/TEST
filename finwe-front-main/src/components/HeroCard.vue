<script setup lang="ts">
import type { Hero } from '@/models/hero'
import { ref } from 'vue'
import type { Faction } from '@/models/faction'

const props = defineProps<{
  hero: Hero,
  hasFaction?: boolean,
  factions?: Faction[]
}>()

defineEmits<{
  (e: 'delete-hero', hero: Hero): void
  (e: 'update-hero', id: number, imageLink: string, factionId: number|undefined): void
}>()

const isEditing = ref(false)
const tempImageLink = ref('')
const selectedFactionId = ref<number|undefined>()

selectedFactionId.value = props.hero.faction?.id

</script>

<template>
  <v-card elevation="4" class="hero-card" min-width="250px">
    <v-img
      height="350px"
      width="300px"
      :src="isEditing ? tempImageLink : hero.imageLink"
      cover
    ></v-img>

    <transition name="edit-slide">
      <div v-if="isEditing" class="edit-overlay">
        <h2 class="text-center pb-4">{{ $t('HeroUpdate') }}</h2>
        <v-text-field
          class="pa-2"
          v-model="tempImageLink"
          :label="$t('ImageUrl')"
          density="compact"
          hide-details />

        <v-select
          v-if="hasFaction"
          class="pa-2"
          v-model="selectedFactionId"
          key="id"
          item-value="id"
          item-title="name"
          :label="$t('Faction')"
          :items="factions"
          hide-details
        />
        <div class="d-flex justify-center">
          <img class="pa-2" :src="tempImageLink" height="170" />
        </div>
      </div>
    </transition>

    <v-card-title class="text-h5 font-weight-bold text-center">
      {{ hero.name }}
    </v-card-title>

    <v-card-subtitle v-if="hasFaction" class="text-h5 font-weight-bold text-center">
      {{ hero.faction ? hero.faction!.name : '-' }}
    </v-card-subtitle>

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
          @click="() => { $emit('update-hero', hero.id, tempImageLink, selectedFactionId); isEditing = false }"
        >{{ $t('Save') }}</v-btn>
      </template>
      <template v-else>
        <v-btn
          color="primary"
          prepend-icon="mdi-pencil"
          @click="() => { tempImageLink = hero.imageLink; isEditing = true }"
        >{{ $t('Edit') }}</v-btn>
        <v-spacer></v-spacer>
        <v-btn
          color="error"
          prepend-icon="mdi-delete"
          @click="$emit('delete-hero', hero)"
        >{{ $t('Delete') }}</v-btn>
      </template>
    </v-card-actions>
  </v-card>
</template>

<style scoped>
.hero-card {
  position: relative;
  width: 300px;
  overflow: hidden;
}

.image-wrapper {
  height: 350px;
  width: 100%;
  position: relative;
}

.edit-overlay {
  position: absolute;
  top: 0;
  left: 0;
  height: 350px;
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

