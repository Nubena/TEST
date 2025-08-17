<script setup lang="ts">
import router from '@/router'
import { useI18n } from 'vue-i18n'
import { ref } from 'vue'
import { useAuthStore } from '@/stores/user.store'
import { useNotificationStore } from '@/stores/notification.store'
import type { AxiosError } from 'axios'

const { t } = useI18n()
const username = ref('')
const password = ref('')
const formRef = ref()

const authStore = useAuthStore()
const notificationStore = useNotificationStore()

async function submit() {
  const validation = await formRef.value?.validate()
  if (!validation.valid) return

  try {
    await authStore.login(username.value, password.value)
    notificationStore.success(t('ConnectionSuccess'))
    router.push({ name: 'menu' })
  }
  catch(error) {
    const axiosError = error as AxiosError
    if (axiosError.response?.status === 404) {
      notificationStore.error(t('UserOrPasswordIncorrect'))
    }
    console.error(error)
  }
}
</script>

<template>
  <v-container class="fill-height">
    <v-row align="center" justify="center">
      <v-col cols="12">
        <v-card color="primary" class="pa-6 mx-auto mt-12" max-width="700">
          <v-card-title class="text-center text-h5 font-weight-bold mb-8">
            {{ $t('Connection') }}
          </v-card-title>

          <v-card-text>
            <v-form @submit.prevent="submit" ref="formRef">
              <v-text-field
                class="my-8"
                v-model="username"
                :label="$t('Username')"
                prepend-inner-icon="mdi-account"
                :rules="[(v) => !!v || $t('MandatoryField')]"
                required
                clearable
              />
              <v-text-field
                class="my-8"
                v-model="password"
                :label="$t('Password')"
                type="password"
                prepend-inner-icon="mdi-lock"
                :rules="[(v) => !!v || $t('MandatoryField')]"
                required
                clearable
              />

              <v-btn type="submit" color="secondary" block class="mt-4">
                {{ $t('Login') }}
              </v-btn>
              <div class="mt-8 text-center">
                <router-link class="link" :to="{ name: 'register' }">
                  {{ $t('CreateAccount') }}
                </router-link>
              </div>
            </v-form>
          </v-card-text>
        </v-card>
      </v-col>
    </v-row>
  </v-container>
</template>

<style scoped>
.link {
  color: #ffffff;
  cursor: pointer;
}
</style>
