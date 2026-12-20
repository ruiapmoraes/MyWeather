<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { RouterLink } from 'vue-router'
import { useWeatherStore } from '../stores/weatherStore'
import type { SupportedLocale } from '../i18n'

const { t } = useI18n()
const store = useWeatherStore()

const emit = defineEmits<{
  localeChanged: [locale: SupportedLocale]
}>()

function changeLocale(next: SupportedLocale) {
  if (store.locale === next) return
  store.setLocale(next)
  emit('localeChanged', next)
}
</script>

<template>
  <header class="mw-header">
    <div class="mw-container mw-header-inner">
      <div class="mw-header-left">
        <RouterLink to="/" class="mw-brand">
          <span class="mw-brand-icon" aria-hidden="true">🌤️</span>
          <span>MyWeather</span>
        </RouterLink>
        <nav class="mw-nav" aria-label="Main navigation">
          <RouterLink to="/" class="mw-nav-link" active-class="active">
            🗺️ {{ t('navMap') }}
          </RouterLink>
          <RouterLink to="/explore" class="mw-nav-link" active-class="active">
            🌍 {{ t('navExplore') }}
          </RouterLink>
        </nav>
      </div>

      <div class="mw-header-right">
        <div class="mw-lang-group" role="group" aria-label="Language switcher">
          <button
            type="button"
            class="mw-lang-btn"
            :class="{ active: store.locale === 'pt-BR' }"
            @click="changeLocale('pt-BR')"
          >
            PT
          </button>
          <button
            type="button"
            class="mw-lang-btn"
            :class="{ active: store.locale === 'en-US' }"
            @click="changeLocale('en-US')"
          >
            EN
          </button>
        </div>
        <span class="mw-badge">Vue 3 + Pinia</span>
        <span class="mw-badge mw-badge-muted hide-mobile">.NET 11 API</span>
      </div>
    </div>
  </header>
</template>

<style scoped>
.mw-header {
  background: linear-gradient(135deg, #0f172a 0%, #1e3a5f 100%);
  color: #f8fafc;
  height: 3.75rem;
  display: flex;
  align-items: center;
  box-shadow: 0 2px 12px rgba(15, 23, 42, 0.14);
  position: sticky;
  top: 0;
  z-index: 1030;
}

.mw-header-inner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 1rem;
  width: 100%;
}

.mw-header-left,
.mw-header-right {
  display: flex;
  align-items: center;
  gap: 0.75rem;
}

.mw-brand {
  color: #ffffff;
  font-size: 1.2rem;
  font-weight: 700;
  letter-spacing: -0.02em;
  text-decoration: none;
  display: inline-flex;
  align-items: center;
  gap: 0.45rem;
}

.mw-brand-icon {
  font-size: 1.35rem;
  line-height: 1;
}

.mw-nav {
  display: flex;
  align-items: center;
  gap: 0.35rem;
}

.mw-nav-link {
  color: #cbd5e1;
  text-decoration: none;
  font-size: 0.85rem;
  font-weight: 500;
  padding: 0.35rem 0.75rem;
  border-radius: 999px;
  transition: background-color 0.15s ease, color 0.15s ease;
}

.mw-nav-link:hover {
  color: #ffffff;
  background: rgba(255, 255, 255, 0.12);
}

.mw-nav-link.active {
  color: #ffffff;
  background: rgba(56, 189, 248, 0.25);
}

.mw-lang-group {
  display: inline-flex;
  border: 1px solid rgba(255, 255, 255, 0.35);
  border-radius: 0.375rem;
  overflow: hidden;
}

.mw-lang-btn {
  border: none;
  background: transparent;
  color: #e2e8f0;
  font-size: 0.78rem;
  padding: 0.25rem 0.55rem;
  cursor: pointer;
}

.mw-lang-btn.active {
  background: #ffffff;
  color: #0f172a;
  font-weight: 700;
}

.mw-badge {
  font-size: 0.72rem;
  font-weight: 600;
  padding: 0.25rem 0.6rem;
  border-radius: 999px;
  background: rgba(56, 189, 248, 0.2);
  color: #bae6fd;
  border: 1px solid rgba(56, 189, 248, 0.35);
}

.mw-badge-muted {
  background: rgba(255, 255, 255, 0.1);
  color: #e2e8f0;
  border-color: rgba(255, 255, 255, 0.18);
}

@media (max-width: 640px) {
  .hide-mobile {
    display: none;
  }
}
</style>
