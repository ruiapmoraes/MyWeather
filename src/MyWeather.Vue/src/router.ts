import { createRouter, createWebHistory } from 'vue-router'
import ExploreView from './views/ExploreView.vue'
import HomeView from './views/HomeView.vue'

export const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'home', component: HomeView },
    { path: '/explore', name: 'explore', component: ExploreView }
  ]
})
