export interface CityDto {
  id: number
  name: string
  country: string
  region?: string | null
  latitude: number
  longitude: number
  placeType?: string | null
}

export interface DailyForecastDto {
  date: string
  tempMinC: number
  tempMaxC: number
  precipitationProbabilityPercent: number
  weatherCode: number
  weatherDescription: string
}

export interface WeeklyForecastDto {
  latitude: number
  longitude: number
  timezone: string
  days: DailyForecastDto[]
}
