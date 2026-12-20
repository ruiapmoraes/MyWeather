<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import WeatherMap from '../components/WeatherMap.vue'
import WeeklyForecastCards from '../components/WeeklyForecastCards.vue'
import WeeklyForecastChart from '../components/WeeklyForecastChart.vue'
import { formatCityDisplay, useWeatherStore } from '../stores/weatherStore'
import type { CityDto } from '../types/weather'

const { t } = useI18n()
const store = useWeatherStore()
const searchQuery = ref('')

onMounted(async () => {
  if (!store.forecast) {
    await store.loadForecast(store.selectedLat, store.selectedLon, store.selectedLabel)
  }
})

async function handleSearch() {
  await store.searchCities(searchQuery.value)
}

async function selectCity(city: CityDto) {
  store.cityResults = []
  const label = formatCityDisplay(city)
  searchQuery.value = label
  store.addRecentCity(city)
  await store.loadForecast(city.latitude, city.longitude, label)
}

async function handleMapClick(lat: number, lon: number) {
  store.cityResults = []
  await store.resolveClickedLocation(lat, lon)
}
</script>

<template>
  <div class="top-bar">
    <div>
      <h2 class="page-title">{{ t('heroTitle') }}</h2>
      <p class="page-subtitle">{{ t('heroSubtitle') }}</p>
    </div>

    <div class="search-wrapper">
      <form class="search-group" @submit.prevent="handleSearch">
        <input
          v-model="searchQuery"
          type="text"
          class="search-input"
          :placeholder="t('searchPlaceholder')"
        />
        <button type="submit" class="search-btn" :disabled="store.isSearching">
          {{ store.isSearching ? t('searchingButton') : t('searchButton') }}
        </button>
      </form>

      <div v-if="store.recentCities.length > 0 && store.cityResults.length === 0" class="recent-pills">
        <span class="recent-title">{{ t('recentLabel') }}:</span>
        <button
          v-for="recent in store.recentCities"
          :key="recent.id"
          type="button"
          class="recent-pill"
          @click="selectCity(recent)"
        >
          {{ recent.name }}
        </button>
      </div>

      <div v-if="store.cityResults.length > 0" class="search-dropdown">
        <button
          v-for="city in store.cityResults"
          :key="city.id"
          type="button"
          class="dropdown-item"
          @click="selectCity(city)"
        >
          <div>
            <span class="city-name">{{ city.region ? `${city.name}, ${city.region} - ${city.country}` : `${city.name}, ${city.country}` }}</span>
            <span v-if="city.placeType" class="place-badge">{{ city.placeType }}</span>
          </div>
          <small class="city-coords">{{ `${city.latitude.toFixed(6)}, ${city.longitude.toFixed(6)}` }}</small>
        </button>
      </div>
    </div>
  </div>

  <div v-if="store.errorMessage" class="alert-warning">
    {{ store.errorMessage }}
  </div>

  <div class="dashboard-grid">
    <div class="mw-card p-2">
      <WeatherMap
        :latitude="store.selectedLat"
        :longitude="store.selectedLon"
        :label="store.selectedLabel"
        :identifying-text="t('identifyingLocation')"
        @map-clicked="handleMapClick"
      />
    </div>

    <div>
      <div class="mw-card p-3 mb-3">
        <div class="location-header">
          <div>
            <h3 class="location-title">📍 {{ store.selectedLabel }}</h3>
            <div v-if="store.forecast" class="pills-row">
              <span class="mw-location-pill">
                {{ `Lat ${store.forecast.latitude.toFixed(6)} • Lon ${store.forecast.longitude.toFixed(6)}` }}
              </span>
              <span class="mw-location-pill">
                {{ `${t('timezoneLabel')}: ${store.forecast.timezone}` }}
              </span>
            </div>
          </div>
          <span v-if="store.isLoadingForecast" class="spinner" aria-label="Loading"></span>
        </div>
      </div>

      <template v-if="store.forecast">
        <WeeklyForecastChart :days="store.forecast.days" />
        <WeeklyForecastCards :days="store.forecast.days" :location-label="store.selectedLabel" />
      </template>

      <div v-else-if="!store.isLoadingForecast" class="mw-card p-4 text-center text-muted">
        {{ t('emptyState') }}
      </div>
    </div>
  </div>
</template>

<style scoped>
.recent-pills {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 0.35rem;
  margin-top: 0.45rem;
}

.recent-title {
  font-size: 0.75rem;
  color: var(--mw-muted);
}

.recent-pill {
  border: 1px solid var(--mw-border);
  background: var(--mw-surface);
  color: var(--mw-text);
  border-radius: 999px;
  font-size: 0.74rem;
  padding: 0.15rem 0.55rem;
  cursor: pointer;
}

.recent-pill:hover {
  border-color: var(--mw-accent);
  color: var(--mw-accent);
}
</style>
