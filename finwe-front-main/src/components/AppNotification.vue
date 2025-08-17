<script setup lang="ts">
import { computed } from 'vue'
import { useNotificationStore } from '@/stores/notification.store'
const notificationStore = useNotificationStore()

import { ref } from 'vue'
const timeout = computed(() => notificationStore.duration ?? 3000)
const progressKey = ref(0)

function startTimer(visible: boolean) {
  if (visible) {
    progressKey.value++
  }
}

</script>

<template>
  <v-snackbar
    v-model="notificationStore.visible"
    :color="notificationStore.type === 'success' ? 'success' : 'error'"
    location="top center"
    :timeout="timeout"
    rounded
    @input="startTimer"
  >
    {{ notificationStore.text }}
    <template #actions>
      <v-btn icon @click="notificationStore.clear()" variant="text">
        <v-icon>mdi-close</v-icon>
      </v-btn>
    </template>

    <div
      class="progress-bar"
      :key="progressKey"
      :style="{ animationDuration: timeout + 'ms' }"
    />
  </v-snackbar>
</template>

<style scoped>
.progress-bar {
  height: 4px;
  background-color: white;
  position: absolute;
  bottom: 0;
  left: 0;
  width: 100%;
  animation-name: progress-shrink;
  animation-timing-function: linear;
  animation-fill-mode: forwards;
}

@keyframes progress-shrink {
  from {
    width: 100%;
  }
  to {
    width: 0%;
  }
}
</style>
