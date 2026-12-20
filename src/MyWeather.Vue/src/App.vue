<script setup lang="ts">
import { RouterView } from 'vue-router'
import AppFooter from './components/AppFooter.vue'
import AppHeader from './components/AppHeader.vue'
import { useWeatherStore } from './stores/weatherStore'

const store = useWeatherStore()

async function handleLocaleChanged() {
  await store.loadForecast(store.selectedLat, store.selectedLon, store.selectedLabel)
}
</script>

<template>
  <div class="mw-shell">
    <AppHeader @locale-changed="handleLocaleChanged" />
    <main class="mw-main">
      <div class="mw-container">
        <RouterView />
      </div>
    </main>
    <AppFooter />
  </div>
</template>
