import './assets/main.css'

import { createApp } from 'vue'
import App from './App.vue'
import router from './router'
import i18n from './i18n'
import { createPinia } from 'pinia'
import { watch } from 'vue'
import { vuetify } from '@/plugins/vuetify'

const pinia = createPinia()
const app = createApp(App)

app.use(pinia)
app.use(i18n)
app.use(router)
app.use(vuetify)

watch(i18n.global.locale, (newLocale) => {
  vuetify.locale.current.value = newLocale
})

app.mount('#app')
