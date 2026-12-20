<script setup lang="ts">
import { onMounted, onUnmounted, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import WeatherMap from '../components/WeatherMap.vue'
import WeeklyForecastCards from '../components/WeeklyForecastCards.vue'
import WeeklyForecastChart from '../components/WeeklyForecastChart.vue'
import { useWeatherStore } from '../stores/weatherStore'

interface WorldSpot {
  labelPt: string
  labelEn: string
  latitude: number
  longitude: number
}

const curatedSpots: WorldSpot[] = [
  { labelPt: 'Parque Nacional da Tijuca, Rio de Janeiro', labelEn: 'Tijuca National Park, Rio de Janeiro', latitude: -22.9519, longitude: -43.2847 },
  { labelPt: 'Reykjavík, Islândia', labelEn: 'Reykjavík, Iceland', latitude: 64.1466, longitude: -21.9426 },
  { labelPt: 'Tóquio, Japão', labelEn: 'Tokyo, Japan', latitude: 35.6762, longitude: 139.6503 },
  { labelPt: 'Parque Nacional Banff, Canadá', labelEn: 'Banff National Park, Canada', latitude: 51.4968, longitude: -115.9281 },
  { labelPt: 'Machu Picchu, Peru', labelEn: 'Machu Picchu, Peru', latitude: -13.1631, longitude: -72.545 },
  { labelPt: 'Ushuaia, Terra do Fogo - Argentina', labelEn: 'Ushuaia, Tierra del Fuego - Argentina', latitude: -54.8019, longitude: -68.303 },
  { labelPt: 'Fernando de Noronha, Brasil', labelEn: 'Fernando de Noronha, Brazil', latitude: -3.8549, longitude: -32.4233 },
  { labelPt: 'Zermatt, Alpes Suíços', labelEn: 'Zermatt, Swiss Alps', latitude: 46.0207, longitude: 7.7491 },
  { labelPt: 'Cairo, Egito', labelEn: 'Cairo, Egypt', latitude: 30.0444, longitude: 31.2357 },
  { labelPt: 'Sydney, Austrália', labelEn: 'Sydney, Australia', latitude: -33.8688, longitude: 151.2093 },
  { labelPt: 'Parque Nacional Serengeti, Tanzânia', labelEn: 'Serengeti National Park, Tanzania', latitude: -2.3333, longitude: 34.8333 },
  { labelPt: 'Lisboa, Portugal', labelEn: 'Lisbon, Portugal', latitude: 38.7223, longitude: -9.1393 },
  { labelPt: 'Nova Iorque, EUA', labelEn: 'New York, USA', latitude: 40.7128, longitude: -74.006 },
  { labelPt: 'Queenstown, Nova Zelândia', labelEn: 'Queenstown, New Zealand', latitude: -45.0312, longitude: 168.6626 }
]

const { t } = useI18n()
const store = useWeatherStore()

const spots = ref<WorldSpot[]>([...curatedSpots].sort(() => Math.random() - 0.5))
const currentIndex = ref(0)
const isAutoPlaying = ref(false)
let intervalId: number | null = null

async function loadCurrentSpot() {
  const spot = spots.value[currentIndex.value]
  const label = store.locale === 'en-US' ? spot.labelEn : spot.labelPt
  await store.loadForecast(spot.latitude, spot.longitude, label)
}

async function previousSpot() {
  currentIndex.value = (currentIndex.value - 1 + spots.value.length) % spots.value.length
  await loadCurrentSpot()
}

async function nextSpot() {
  currentIndex.value = (currentIndex.value + 1) % spots.value.length
  await loadCurrentSpot()
}

async function pickRandomSpot() {
  if (spots.value.length <= 1) return
  let nextIdx = currentIndex.value
  while (nextIdx === currentIndex.value) {
    nextIdx = Math.floor(Math.random() * spots.value.length)
  }
  currentIndex.value = nextIdx
  await loadCurrentSpot()
}

function stopAutoPlay() {
  isAutoPlaying.value = false
  if (intervalId !== null) {
    window.clearInterval(intervalId)
    intervalId = null
  }
}

function toggleAutoPlay() {
  if (isAutoPlaying.value) {
    stopAutoPlay()
    return
  }

  isAutoPlaying.value = true
  intervalId = window.setInterval(() => {
    void nextSpot()
  }, 10_000)
}

async function handleMapClick(lat: number, lon: number) {
  stopAutoPlay()
  await store.resolveClickedLocation(lat, lon)
}

onMounted(async () => {
  await loadCurrentSpot()
})

onUnmounted(() => {
  stopAutoPlay()
})
</script>

<template>
  <div class="top-bar">
    <div>
      <h2 class="page-title">🌍 {{ t('exploreTitle') }}</h2>
      <p class="page-subtitle">{{ t('exploreSubtitle') }}</p>
    </div>

    <div class="carousel-controls">
      <div class="btn-group">
        <button type="button" class="ctrl-btn" :disabled="store.isLoadingForecast" @click="previousSpot">
          ⏮ {{ t('previousSpot') }}
        </button>
        <span class="ctrl-counter">{{ `${currentIndex + 1} / ${spots.length}` }}</span>
        <button type="button" class="ctrl-btn" :disabled="store.isLoadingForecast" @click="nextSpot">
          {{ t('nextSpot') }} ⏭
        </button>
      </div>

      <button type="button" class="pill-btn primary" :disabled="store.isLoadingForecast" @click="pickRandomSpot">
        🎲 {{ t('randomSpot') }}
      </button>

      <button
        type="button"
        class="pill-btn"
        :class="isAutoPlaying ? 'warning' : 'outline'"
        @click="toggleAutoPlay"
      >
        {{ isAutoPlaying ? `⏸ ${t('pauseCarousel')}` : `▶ ${t('startCarousel')}` }}
      </button>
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
    </div>
  </div>
</template>

<style scoped>
.carousel-controls {
  display: flex;
  flex-wrap: wrap;
  align-items: center;
  gap: 0.5rem;
}

.btn-group {
  display: inline-flex;
  border: 1px solid var(--mw-border);
  border-radius: 0.5rem;
  overflow: hidden;
  background: var(--mw-surface);
}

.ctrl-btn {
  border: none;
  background: transparent;
  padding: 0.38rem 0.65rem;
  font-size: 0.82rem;
  cursor: pointer;
  color: var(--mw-text);
}

.ctrl-btn:hover:not(:disabled) {
  background: #f1f5f9;
}

.ctrl-counter {
  padding: 0.38rem 0.65rem;
  font-size: 0.82rem;
  font-weight: 600;
  border-left: 1px solid var(--mw-border);
  border-right: 1px solid var(--mw-border);
  background: #f8fafc;
}

.pill-btn {
  border-radius: 999px;
  padding: 0.4rem 0.9rem;
  font-size: 0.82rem;
  font-weight: 600;
  cursor: pointer;
  border: 1px solid transparent;
}

.pill-btn.primary {
  background: var(--mw-accent);
  color: #ffffff;
}

.pill-btn.primary:hover:not(:disabled) {
  background: var(--mw-accent-hover);
}

.pill-btn.outline {
  background: var(--mw-surface);
  color: var(--mw-accent);
  border-color: var(--mw-accent);
}

.pill-btn.warning {
  background: #f59e0b;
  color: #0f172a;
}
</style>
