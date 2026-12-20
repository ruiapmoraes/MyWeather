import { defineStore } from 'pinia'
import { ref } from 'vue'
import { i18n, type SupportedLocale } from '../i18n'
import { ApiRateLimitError, weatherApi } from '../services/weatherApi'
import type { CityDto, WeeklyForecastDto } from '../types/weather'

export function formatCityDisplay(city: CityDto): string {
  const base = city.region ? `${city.name}, ${city.region} - ${city.country}` : `${city.name}, ${city.country}`
  return city.placeType ? `${base} (${city.placeType})` : base
}

export const useWeatherStore = defineStore('weather', () => {
  const locale = ref<SupportedLocale>(i18n.global.locale.value as SupportedLocale)
  const selectedLabel = ref(locale.value === 'en-US' ? 'São Paulo, Brazil' : 'São Paulo, Brasil')
  const selectedLat = ref(-23.5505)
  const selectedLon = ref(-46.6333)
  const forecast = ref<WeeklyForecastDto | null>(null)
  const cityResults = ref<CityDto[]>([])
  const recentCities = ref<CityDto[]>([])
  const isSearching = ref(false)
  const isLoadingForecast = ref(false)
  const errorMessage = ref<string | null>(null)

  function setLocale(nextLocale: SupportedLocale) {
    locale.value = nextLocale
    i18n.global.locale.value = nextLocale
    localStorage.setItem('mw-locale', nextLocale)
  }

  function addRecentCity(city: CityDto) {
    const filtered = recentCities.value.filter((c) => c.id !== city.id)
    recentCities.value = [city, ...filtered].slice(0, 4)
  }

  async function searchCities(query: string) {
    errorMessage.value = null
    if (query.trim().length < 2) {
      cityResults.value = []
      return
    }

    try {
      isSearching.value = true
      cityResults.value = await weatherApi.searchCities(query, locale.value)
      if (cityResults.value.length === 0) {
        errorMessage.value = i18n.global.t('noCitiesFound')
      }
    } catch (error) {
      errorMessage.value = error instanceof ApiRateLimitError
        ? error.message
        : i18n.global.t('cityApiError')
    } finally {
      isSearching.value = false
    }
  }

  async function loadForecast(lat: number, lon: number, label: string) {
    errorMessage.value = null
    selectedLat.value = lat
    selectedLon.value = lon
    selectedLabel.value = label

    try {
      isLoadingForecast.value = true
      forecast.value = await weatherApi.getWeeklyForecast(lat, lon, locale.value)
    } catch (error) {
      errorMessage.value = error instanceof ApiRateLimitError
        ? error.message
        : i18n.global.t('forecastApiError')
    } finally {
      isLoadingForecast.value = false
    }
  }

  async function resolveClickedLocation(lat: number, lon: number): Promise<string> {
    const fallbackLabel = `${i18n.global.t('localPrefix')} (${lat.toFixed(6)}, ${lon.toFixed(6)})`

    const [city, _] = await Promise.all([
      weatherApi.reverseGeocode(lat, lon, locale.value).catch((err) => {
        if (err instanceof ApiRateLimitError) {
          errorMessage.value = err.message
        }
        return null
      }),
      loadForecast(lat, lon, fallbackLabel)
    ])

    if (city) {
      const label = formatCityDisplay(city)
      selectedLabel.value = label
      return label
    }

    return fallbackLabel
  }

  return {
    locale,
    selectedLabel,
    selectedLat,
    selectedLon,
    forecast,
    cityResults,
    recentCities,
    isSearching,
    isLoadingForecast,
    errorMessage,
    setLocale,
    addRecentCity,
    searchCities,
    loadForecast,
    resolveClickedLocation
  }
})
