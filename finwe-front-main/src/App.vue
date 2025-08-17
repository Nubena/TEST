<script setup lang="ts">
import { RouterView } from 'vue-router'
import SideMenu from '@/components/SideMenu.vue'
import { onMounted } from 'vue'
import { useGameStore } from '@/stores/game.store'
import { useLoadingStore } from '@/stores/loader.store'
import AppNotification from '@/components/AppNotification.vue'
import '@/assets/main.css'
import { useAuthStore } from './stores/user.store'
import { useNotificationStore } from './stores/notification.store'
import { useI18n } from 'vue-i18n'

const gameStore = useGameStore()
const authStore = useAuthStore()
const loadingStore = useLoadingStore()
const notificationStore = useNotificationStore()

const { t } = useI18n()

onMounted(async () => {
  loadingStore.setLoading(true)

  try {
    await Promise.all([
      authStore.initialize(),
      gameStore.initialize()
    ])
  } catch {
    notificationStore.error(t('InitializationError'))
  } finally {
    loadingStore.setLoading(false)
  }
})
</script>

<template>
  <v-app>
    <side-menu />
    <app-notification />
    <v-main>
      <router-view />
    </v-main>
    <v-dialog v-model="loadingStore.loading" persistent>
      <v-progress-circular indeterminate color="primary" size="64" class="global-loader" />
    </v-dialog>
  </v-app>
</template>

<style scoped>
.global-loader {
  position: fixed;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
}
</style>
