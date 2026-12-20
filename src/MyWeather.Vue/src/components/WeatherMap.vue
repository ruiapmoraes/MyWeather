<script setup lang="ts">
import L from 'leaflet'
import 'leaflet/dist/leaflet.css'
import markerIcon2x from 'leaflet/dist/images/marker-icon-2x.png'
import markerIcon from 'leaflet/dist/images/marker-icon.png'
import markerShadow from 'leaflet/dist/images/marker-shadow.png'
import { onMounted, onUnmounted, ref, watch } from 'vue'

L.Icon.Default.mergeOptions({
  iconRetinaUrl: markerIcon2x,
  iconUrl: markerIcon,
  shadowUrl: markerShadow
})

const props = defineProps<{
  latitude: number
  longitude: number
  label: string
  identifyingText: string
}>()

const emit = defineEmits<{
  mapClicked: [latitude: number, longitude: number]
}>()

const mapContainer = ref<HTMLElement | null>(null)
let map: L.Map | null = null
let marker: L.Marker | null = null

onMounted(() => {
  if (!mapContainer.value) return

  map = L.map(mapContainer.value).setView([props.latitude, props.longitude], 10)

  L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
    attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>',
    maxZoom: 18
  }).addTo(map)

  marker = L.marker([props.latitude, props.longitude]).addTo(map)
  if (props.label) {
    marker.bindPopup(props.label).openPopup()
  }

  map.on('click', (e: L.LeafletMouseEvent) => {
    const clickedLat = e.latlng.lat
    const clickedLon = e.latlng.lng

    if (marker) {
      marker.setLatLng([clickedLat, clickedLon])
      marker.bindPopup(props.identifyingText).openPopup()
    }

    emit('mapClicked', clickedLat, clickedLon)
  })
})

watch(
  () => [props.latitude, props.longitude] as const,
  ([newLat, newLon]) => {
    if (!map || !marker) return
    map.flyTo([newLat, newLon], 10, { duration: 0.8 })
    marker.setLatLng([newLat, newLon])
  }
)

watch(
  () => props.label,
  (newLabel) => {
    if (marker && newLabel) {
      marker.bindPopup(newLabel).openPopup()
    }
  }
)

onUnmounted(() => {
  if (map) {
    map.remove()
    map = null
    marker = null
  }
})
</script>

<template>
  <div ref="mapContainer" class="mw-map-box"></div>
</template>

<style scoped>
.mw-map-box {
  height: 500px;
  width: 100%;
  border-radius: 0.75rem;
}
</style>
