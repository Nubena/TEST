import 'vuetify/styles'
import '@mdi/font/css/materialdesignicons.css'
import { createVuetify } from 'vuetify'
import * as components from 'vuetify/components'
import * as directives from 'vuetify/directives'
import { aliases, mdi } from 'vuetify/iconsets/mdi'
import i18n from '@/i18n'
import { en as vuetifyEn, fr as vuetifyFr } from 'vuetify/locale'
import { VDateInput } from 'vuetify/labs/VDateInput'

const customTheme = {
  dark: false,
  colors: {
    primary: '#121627',
    secondary: '#222945',
    accent: '#82B1FF',
    error: '#FF5252',
    info: '#2196F3',
    success: '#4CAF50',
    warning: '#FB8C00',
  },
}

export const vuetify = createVuetify({
  components: { ...components, VDateInput },
  directives,
  icons: {
    defaultSet: 'mdi',
    aliases,
    sets: { mdi },
  },
  theme: {
    defaultTheme: 'customTheme',
    themes: {
      customTheme,
    }
  },
  locale: {
    locale: i18n.global.locale.value,
    fallback: 'en',
    messages: {
      en: vuetifyEn,
      fr: vuetifyFr
    }
  }
})
