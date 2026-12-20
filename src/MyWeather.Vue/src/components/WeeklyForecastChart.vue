<script setup lang="ts">
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import type { DailyForecastDto } from '../types/weather'

const props = defineProps<{
  days: DailyForecastDto[]
}>()

const { t } = useI18n()

const width = 640
const height = 200
const padLeft = 38
const padRight = 24
const padTop = 24
const padBottom = 34

const plotWidth = width - padLeft - padRight
const plotHeight = height - padTop - padBottom

const minTemp = computed(() =>
  props.days.length ? Math.min(...props.days.map((d) => d.tempMinC)) - 2 : 0
)
const maxTemp = computed(() =>
  props.days.length ? Math.max(...props.days.map((d) => d.tempMaxC)) + 2 : 10
)
const range = computed(() => Math.max(1, maxTemp.value - minTemp.value))

function toX(index: number): number {
  const stepX = props.days.length > 1 ? plotWidth / (props.days.length - 1) : 0
  return Number((padLeft + index * stepX).toFixed(1))
}

function toY(temp: number): number {
  return Number((padTop + plotHeight - ((temp - minTemp.value) / range.value) * plotHeight).toFixed(1))
}

const maxPoints = computed(() =>
  props.days.map((d, i) => `${toX(i)},${toY(d.tempMaxC)}`).join(' ')
)

const minPoints = computed(() =>
  props.days.map((d, i) => `${toX(i)},${toY(d.tempMinC)}`).join(' ')
)

function formatShortDate(dateStr: string): string {
  const [, month, day] = dateStr.split('-')
  return `${day}/${month}`
}
</script>

<template>
  <div v-if="days.length > 0" class="mw-card p-3 mb-3">
    <div class="chart-header">
      <h6 class="chart-title">{{ t('chartTitle') }}</h6>
      <div class="chart-legend">
        <span><span style="color: #ea580c">●</span> {{ t('maxLabel') }}</span>
        <span><span style="color: #0284c7">●</span> {{ t('minLabel') }}</span>
      </div>
    </div>

    <svg viewBox="0 0 640 200" class="chart-svg" role="img" :aria-label="t('chartTitle')">
      <line :x1="padLeft" :y1="padTop" :x2="padLeft" :y2="height - padBottom" stroke="#e5e7eb" stroke-width="1" />
      <line
        :x1="padLeft"
        :y1="height - padBottom"
        :x2="width - padRight"
        :y2="height - padBottom"
        stroke="#e5e7eb"
        stroke-width="1"
      />

      <polyline fill="none" stroke="#ea580c" stroke-width="2.5" :points="maxPoints" />
      <polyline fill="none" stroke="#0284c7" stroke-width="2.5" :points="minPoints" />

      <g v-for="(day, i) in days" :key="day.date">
        <circle :cx="toX(i)" :cy="toY(day.tempMaxC)" r="4" fill="#ea580c" />
        <text
          :x="toX(i)"
          :y="toY(day.tempMaxC) - 8"
          text-anchor="middle"
          font-size="11"
          fill="#c2410c"
          font-weight="600"
        >
          {{ `${Math.round(day.tempMaxC)}°` }}
        </text>

        <circle :cx="toX(i)" :cy="toY(day.tempMinC)" r="4" fill="#0284c7" />
        <text
          :x="toX(i)"
          :y="toY(day.tempMinC) + 15"
          text-anchor="middle"
          font-size="11"
          fill="#0369a1"
          font-weight="600"
        >
          {{ `${Math.round(day.tempMinC)}°` }}
        </text>

        <text :x="toX(i)" :y="height - 10" text-anchor="middle" font-size="11" fill="#6b7280">
          {{ formatShortDate(day.date) }}
        </text>
      </g>
    </svg>
  </div>
</template>

<style scoped>
.chart-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 0.5rem;
  gap: 0.5rem;
  flex-wrap: wrap;
}

.chart-title {
  margin: 0;
  font-size: 0.95rem;
  font-weight: 600;
}

.chart-legend {
  display: flex;
  gap: 0.9rem;
  font-size: 0.8rem;
  color: var(--mw-muted);
}

.chart-svg {
  width: 100%;
  max-height: 220px;
}
</style>
