import { createI18n } from 'vue-i18n'
import fr from '@/locales/fr.json'
import en from '@/locales/en.json'
import { defaultLanguage } from '@/enums/languages.ts'
import { languageStoreName } from './enums/localstore'

let language = localStorage.getItem(languageStoreName)

if (!language) {
  language = defaultLanguage.code
  localStorage.setItem(languageStoreName, language)
}

const i18n = createI18n({
  legacy: false,
  locale: language,
  fallbackLocale: 'en',
  messages: {
    fr,
    en
  }
})

export default i18n
