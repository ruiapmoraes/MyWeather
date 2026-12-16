let map = null;
let marker = null;
let loadingPopupText = "Identificando local...";

export function initMap(elementId, lat, lon, label, loadingText, dotNetRef) {
    const container = document.getElementById(elementId);
    if (!container || typeof L === "undefined") {
        return;
    }

    if (loadingText) {
        loadingPopupText = loadingText;
    }

    if (map) {
        map.remove();
        map = null;
    }

    map = L.map(elementId).setView([lat, lon], 10);

    L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>',
        maxZoom: 18
    }).addTo(map);

    marker = L.marker([lat, lon]).addTo(map);
    if (label) {
        marker.bindPopup(label).openPopup();
    }

    map.on("click", (e) => {
        const clickedLat = e.latlng.lat;
        const clickedLon = e.latlng.lng;

        if (marker) {
            marker.setLatLng([clickedLat, clickedLon]);
            marker.bindPopup(loadingPopupText).openPopup();
        }

        if (dotNetRef) {
            dotNetRef.invokeMethodAsync("OnMapClicked", clickedLat, clickedLon);
        }
    });
}

export function updatePopup(label) {
    if (marker && label) {
        marker.bindPopup(label).openPopup();
    }
}

export function setLocation(lat, lon, label) {
    if (!map) return;

    map.flyTo([lat, lon], 10, { duration: 0.8 });

    if (marker) {
        marker.setLatLng([lat, lon]);
        if (label) {
            marker.bindPopup(label).openPopup();
        }
    }
}

export function disposeMap() {
    if (map) {
        map.remove();
        map = null;
        marker = null;
    }
}
