<script setup lang="ts">
import GameToggle from './GameToggle.vue'
import { useAuthStore } from '@/stores/user.store'
import { useNotificationStore } from '@/stores/notification.store'
import { useI18n } from 'vue-i18n'
import router from '@/router'
import { useDisplay } from 'vuetify'

const { smAndDown } = useDisplay()
const { t } = useI18n()

const authStore = useAuthStore()
const notificationStore = useNotificationStore()

function logout() {
  authStore.logout()
  notificationStore.success(t('Disconnected'))
  router.push({ name: 'login' })
}
</script>

<template>
  <v-navigation-drawer
    app
    v-model:rail="smAndDown"
    permanent
    color="primary"
    class="text-white"
  >
    <div class="text-center py-6">
      <h1 class="font-weight-bold">{{ smAndDown ? 'F' : 'Finwe' }}</h1>
    </div>

    <v-list nav>
      <div v-if="!authStore.isAuthenticated">
        <v-list-item to="/login" prepend-icon="mdi-login" class="text-h7">
          Connexion
        </v-list-item>
        <v-list-item to="/register" prepend-icon="mdi-account-plus" class="text-h7">
          Inscription
        </v-list-item>
      </div>
      <div v-if="authStore.isAuthenticated">
        <v-list-item to="/menu" prepend-icon="mdi-home" class="text-h7">
          Menu principal
        </v-list-item>
        <v-list-item to="/preferences" prepend-icon="mdi-cog" class="text-h7">
          Préférences
        </v-list-item>
        <v-list-item prepend-icon="mdi-login" class="text-h7" @click="logout">
          Déconnexion
        </v-list-item>
      </div>
    </v-list>
    <template v-slot:append>
      <div v-if="authStore.isAuthenticated" class="pa-2">
        <v-divider class="my-4" />
        <game-toggle />
      </div>
    </template>

  </v-navigation-drawer>
</template>
