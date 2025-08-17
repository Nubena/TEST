import axios from 'axios'
import { useAuthStore } from '@/stores/user.store'
import { useNotificationStore } from '@/stores/notification.store'
import i18n from '@/i18n'
import router from '@/router'

const api = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
  headers: {
    'Content-Type': 'application/json',
  },
})

// Ajout du token si dispo
api.interceptors.request.use((config) => {
  const authStore = useAuthStore()
  if (authStore.token) {
    config.headers.Authorization = `Bearer ${authStore.token}`
  }
  return config
})

// Gestion des erreurs globales
api.interceptors.response.use(
  (response) => response,
  (error) => {
    const notificationStore = useNotificationStore()
    const status = error.response?.status
    const data = error.response?.data

    let message = i18n.global.t('StandardError')

    // Gestion de l'erreur 404 laissée à l'appelant
    if (status === 404) {
      return Promise.reject(error)
    }
    // Gestion de l'erreur 400 contenant le message à afficher
    else if (status === 400 && data) {
      if (data.errors) {
        message = Object.values(data.errors).flat().join('\n')
      } else if (data.message) {
        message = data.message
      }
      else {
        message = data
      }
    }
    else {
      switch (status) {
        case 401:
          message = i18n.global.t('Unauthorized')
          const authStore = useAuthStore()
          authStore.logout()
          router.push({ name: 'login' })
        break
        case 403: message = i18n.global.t('Forbidden'); break
        case 404: message = i18n.global.t('NotFound'); break
        case 500: message = i18n.global.t('ServerError'); break
        default: message = data?.message || i18n.global.t('StandardError')
      }
    }

    notificationStore.error(message)
    return Promise.reject(error)
  }
)

export default api
