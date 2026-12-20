import { createI18n } from 'vue-i18n'
import ptBR from './locales/pt-BR.json'
import enUS from './locales/en-US.json'

export type SupportedLocale = 'pt-BR' | 'en-US'

const savedLocale = localStorage.getItem('mw-locale') as SupportedLocale | null

export const i18n = createI18n({
  legacy: false,
  locale: savedLocale === 'en-US' ? 'en-US' : 'pt-BR',
  fallbackLocale: 'pt-BR',
  messages: {
    'pt-BR': ptBR,
    'en-US': enUS
  }
})
