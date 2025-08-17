<script setup lang="ts">
import { ref, watch } from 'vue'
import { useI18n } from 'vue-i18n'
import { languages } from '@/enums/languages'
import { languageStoreName } from '@/enums/localstore'

const { locale } = useI18n()

const selectedLanguage = ref(locale.value)

watch(selectedLanguage, (newLang) => {
  locale.value = newLang
  localStorage.setItem(languageStoreName, newLang)
})
</script>

<template>
  <label>
    <v-select
      v-model="selectedLanguage"
      :items="languages"
      item-title="designation"
      item-value="code"
      outlined
      dense
      hide-no-data
      hide-details
    />
  </label>
</template>
