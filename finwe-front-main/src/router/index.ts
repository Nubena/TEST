import { createRouter, createWebHistory } from 'vue-router'
import ConnectionView from '@/views/ConnectionView.vue'
import RegisterView from '@/views/RegisterView.vue'
import MainView from '@/views/MainView.vue'
import FactionView from '@/views/FactionView.vue'
import HeroView from '@/views/HeroView.vue'
import DeckView from '@/views/DeckView.vue'
import AboutView from '@/views/AboutView.vue'
import MatchView from '@/views/MatchView.vue'

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    {
      path: '/',
      name: 'home',
      component: ConnectionView
    },
    {
      path: '/login',
      name: 'login',
      component: ConnectionView
    },
    {
      path: '/register',
      name: 'register',
      component: RegisterView
    },
    {
      path: '/menu',
      name: 'menu',
      component: MainView
    },
    {
      path: '/factions',
      name: 'factions',
      component: FactionView
    },
    {
      path: '/heroes',
      name: 'heroes',
      component: HeroView
    },
    {
      path: '/decks',
      name: 'decks',
      component: DeckView
    },
    {
      path: '/matches',
      name: 'matches',
      component: MatchView
    },
    {
      path: '/about',
      name: 'about',
      component: AboutView
    },
    {
      path: '/preferences',
      name: 'preferences',
      component: AboutView
    }
  ],
})

export default router
