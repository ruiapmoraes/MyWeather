<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { useWeatherStore } from '../stores/weatherStore'
import type { DailyForecastDto } from '../types/weather'
import { getWeatherEmoji } from '../utils/weatherEmoji'

const props = defineProps<{
  days: DailyForecastDto[]
  locationLabel: string
}>()

const { t } = useI18n()
const store = useWeatherStore()

function formatWeekday(dateStr: string, index: number): string {
  if (index === 0) return t('today')
  const [year, month, day] = dateStr.split('-').map(Number)
  const date = new Date(Date.UTC(year, month - 1, day, 12, 0, 0))
  return new Intl.DateTimeFormat(store.locale, { weekday: 'short', timeZone: 'UTC' }).format(date)
}

function formatDayMonth(dateStr: string): string {
  const [, month, day] = dateStr.split('-')
  return `${day}/${month}`
}

function buildGoogleCalendarUrl(day: DailyForecastDto): string {
  const emoji = getWeatherEmoji(day.weatherCode)
  const title = `${emoji} ${props.locationLabel} (${Math.round(day.tempMaxC)}° / ${Math.round(day.tempMinC)}°)`
  const startDate = day.date.replace(/-/g, '')

  const [y, m, d] = day.date.split('-').map(Number)
  const nextDay = new Date(Date.UTC(y, m - 1, d + 1))
  const endDate = nextDay.toISOString().slice(0, 10).replace(/-/g, '')

  const details = t('calendarDetails', {
    desc: day.weatherDescription,
    max: day.tempMaxC.toFixed(1),
    min: day.tempMinC.toFixed(1),
    rain: day.precipitationProbabilityPercent
  })

  return (
    'https://calendar.google.com/calendar/render?action=TEMPLATE' +
    `&text=${encodeURIComponent(title)}` +
    `&dates=${startDate}/${endDate}` +
    `&details=${encodeURIComponent(details)}` +
    `&location=${encodeURIComponent(props.locationLabel)}`
  )
}
</script>

<template>
  <div class="days-grid">
    <div
      v-for="(day, index) in days"
      :key="day.date"
      class="mw-day-card"
      :class="{ 'mw-day-card-today': index === 0 }"
    >
      <div>
        <div class="day-name">{{ formatWeekday(day.date, index) }}</div>
        <div class="day-date">{{ formatDayMonth(day.date) }}</div>
        <div class="day-emoji" :title="day.weatherDescription">
          {{ getWeatherEmoji(day.weatherCode) }}
        </div>
        <div class="day-max">{{ `${day.tempMaxC.toFixed(1)}°` }}</div>
        <div class="day-min">{{ `${day.tempMinC.toFixed(1)}°` }}</div>
        <div class="day-rain">💧 {{ `${day.precipitationProbabilityPercent}%` }}</div>
      </div>

      <a
        :href="buildGoogleCalendarUrl(day)"
        target="_blank"
        rel="noopener noreferrer"
        class="calendar-btn"
        :title="t('saveToCalendar')"
      >
        📅
      </a>
    </div>
  </div>
</template>

<style scoped>
.days-grid {
  display: grid;
  grid-template-columns: repeat(7, minmax(0, 1fr));
  gap: 0.5rem;
}

@media (max-width: 1199px) {
  .days-grid {
    grid-template-columns: repeat(4, minmax(0, 1fr));
  }
}

@media (max-width: 575px) {
  .days-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

.mw-day-card {
  background: var(--mw-surface);
  border: 1px solid var(--mw-border);
  border-radius: 0.85rem;
  padding: 0.6rem 0.45rem;
  text-align: center;
  display: flex;
  flex-direction: column;
  justify-content: space-between;
  transition: transform 0.15s ease, box-shadow 0.15s ease;
}

.mw-day-card:hover {
  transform: translateY(-2px);
  box-shadow: 0 6px 16px rgba(15, 23, 42, 0.08);
}

.mw-day-card-today {
  background: linear-gradient(180deg, #f0f9ff 0%, #ffffff 100%);
  border-color: #bae6fd;
}

.day-name {
  font-size: 0.75rem;
  font-weight: 600;
  text-transform: uppercase;
  color: var(--mw-muted);
}

.day-date {
  font-size: 0.75rem;
  color: var(--mw-muted);
  margin-bottom: 0.25rem;
}

.day-emoji {
  font-size: 1.5rem;
  margin: 0.2rem 0;
}

.day-max {
  font-weight: 700;
  font-size: 0.85rem;
  color: #ea580c;
}

.day-min {
  font-size: 0.85rem;
  color: #0284c7;
}

.day-rain {
  font-size: 0.72rem;
  color: var(--mw-muted);
  margin-top: 0.25rem;
}

.calendar-btn {
  margin-top: 0.5rem;
  display: inline-block;
  border: 1px solid var(--mw-border);
  border-radius: 0.35rem;
  padding: 0.1rem 0.35rem;
  font-size: 0.75rem;
  text-decoration: none;
  color: var(--mw-muted);
}

.calendar-btn:hover {
  background-color: #f8fafc;
  border-color: var(--mw-accent);
}
</style>
