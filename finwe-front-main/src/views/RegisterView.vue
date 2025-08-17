<script setup lang="ts">
import router from '@/router'

import { computed, ref } from 'vue'
import { register } from '@/services/user.service'
import { useNotificationStore } from '@/stores/notification.store'
import { useI18n } from 'vue-i18n'

const { t } = useI18n()
const notificationStore = useNotificationStore()
const username = ref('')
const password = ref('')
const confirmationPassword = ref('')
const formRef = ref()

const usernameRule = computed(() => {
  return [
    (v: string) => v.length >= 6 || t('Minimum6Characters'),
    (v: string) => /^[a-zA-Z0-9_]+$/.test(v) || t('UsernameInvalidCharacters')
  ]
})

const passwordRule = computed(() => {
  return [
    (v: string) => !!v || t('MandatoryField'),
    (v: string) => v.length >= 6 || t('Minimum6Characters'),
    (v: string) => /[A-Z]/.test(v) || t('PasswordMustContainUppercase'),
    (v: string) => /[a-z]/.test(v) || t('PasswordMustContainLowercase'),
    (v: string) => /\d/.test(v) || t('PasswordMustContainNumber')
  ]
})

async function submit() {
  const validation = await formRef.value?.validate()
  if (!validation.valid) return

  if (password.value !== confirmationPassword.value) {
    notificationStore.error(t('PasswordMismatch'))
    return
  }

  try {
    await register(username.value, password.value)
    notificationStore.success(t('RegistrationSuccess'))
    router.push({ name: 'login' })
  }
  catch(error) {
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
            {{ $t('Registration') }}
          </v-card-title>

          <v-card-text>
            <v-form @submit.prevent="submit" ref="formRef">
              <v-text-field
                class="my-8"
                v-model="username"
                :label="$t('Username')"
                prepend-inner-icon="mdi-account"
                :rules="usernameRule"
                required
              />
              <v-text-field
                class="my-8"
                v-model="password"
                :label="$t('Password')"
                type="password"
                prepend-inner-icon="mdi-lock"
                :rules="passwordRule"
                required
              />
              <v-text-field
                class="my-8"
                v-model="confirmationPassword"
                :label="$t('ConfirmationPassword')"
                type="password"
                prepend-inner-icon="mdi-lock"
                :rules="passwordRule"
                required
              />

              <v-btn type="submit" color="secondary" block class="mt-4">
                {{ $t('Register') }}
              </v-btn>
              <div class="mt-8 text-center">
                <router-link class="link" :to="{ name: 'login' }">
                  {{ $t('Login') }}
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
