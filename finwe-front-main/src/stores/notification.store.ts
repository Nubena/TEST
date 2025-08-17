import { defineStore } from 'pinia'

export const useNotificationStore = defineStore('notification', {
  state: () => ({
    text: '',
    type: '' as 'success' | 'error' | '',
    visible: false,
    duration: 3000 as number | undefined
  }),
  actions: {
    error(text: string, duration?: number) {
      this.show(text, 'error', duration)
    },
    success(text: string, duration?: number) {
      this.show(text, 'success', duration)
    },
    show(text: string, type: 'success' | 'error' = 'success', duration?: number) {
      this.text = text
      this.type = type
      this.visible = true
      this.duration = duration

      setTimeout(() => {
        this.visible = false
      }, this.duration ?? 3000)
    },
    clear() {
      this.text = ''
      this.type = ''
      this.visible = false
    },
  },
})
