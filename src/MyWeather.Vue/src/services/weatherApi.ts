import type { CityDto, WeeklyForecastDto } from '../types/weather'

const API_BASE_URL = (import.meta.env.VITE_API_BASE_URL as string | undefined) ?? 'http://localhost:5106'

export class ApiRateLimitError extends Error {
  constructor(message: string) {
    super(message)
    this.name = 'ApiRateLimitError'
  }
}

async function fetchJson<T>(path: string, locale: string): Promise<T> {
  const response = await fetch(`${API_BASE_URL}${path}`, {
    headers: {
      'Accept-Language': locale
    }
  })

  if (response.status === 429) {
    const body = await response.json().catch(() => null)
    throw new ApiRateLimitError(body?.detail ?? 'Rate limit exceeded.')
  }

  if (!response.ok) {
    throw new Error(`HTTP ${response.status}`)
  }

  return (await response.json()) as T
}

export const weatherApi = {
  async searchCities(name: string, locale: string, limit = 5): Promise<CityDto[]> {
    const trimmed = name.trim()
    if (trimmed.length < 2) {
      return []
    }
    const encoded = encodeURIComponent(trimmed)
    return fetchJson<CityDto[]>(`/api/cities?name=${encoded}&limit=${limit}`, locale)
  },

  async reverseGeocode(lat: number, lon: number, locale: string): Promise<CityDto | null> {
    try {
      return await fetchJson<CityDto>(
        `/api/cities/reverse?lat=${lat.toFixed(6)}&lon=${lon.toFixed(6)}`,
        locale
      )
    } catch (error) {
      if (error instanceof ApiRateLimitError) {
        throw error
      }
      return null
    }
  },

  async getWeeklyForecast(lat: number, lon: number, locale: string): Promise<WeeklyForecastDto> {
    return fetchJson<WeeklyForecastDto>(
      `/api/weather/forecast?lat=${lat.toFixed(6)}&lon=${lon.toFixed(6)}`,
      locale
    )
  }
}
