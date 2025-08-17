import { defineStore } from 'pinia'
import type { User } from '@/models/user'
import { login } from '@/services/user.service'
import api from '@/services/api.service'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: localStorage.getItem('token'),
    user: null as User | null
  }),
  getters: {
    isAuthenticated: (state) => !!state.token
  },
  actions: {
    async login(username: string, password: string) {
      const data = await login(username, password)

      this.token = data.token
      this.user = data.user
      localStorage.setItem('token', data.token)
    },
    logout() {
      this.token = null
      this.user = null
      localStorage.removeItem('token')
    },
    async initialize() {
      const token = localStorage.getItem('token')
      if (token) {
        this.token = token
        try {
          const response = await api.get('/users')
          this.user = response.data
        } catch {
          this.logout()
        }
      }
    }
  },
})
