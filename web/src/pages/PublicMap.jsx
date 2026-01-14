import { useState, useEffect } from 'react'
import { MapContainer, TileLayer, Marker, Popup } from 'react-leaflet'
import { collection, query, where, getDocs, orderBy, limit } from 'firebase/firestore'
import { db } from '../firebase/config'
import 'leaflet/dist/leaflet.css'
import L from 'leaflet'

// Fix for default marker icons in React-Leaflet
delete L.Icon.Default.prototype._getIconUrl
L.Icon.Default.mergeOptions({
  iconRetinaUrl: 'https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/images/marker-icon-2x.png',
  iconUrl: 'https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/images/marker-icon.png',
  shadowUrl: 'https://cdnjs.cloudflare.com/ajax/libs/leaflet/1.9.4/images/marker-shadow.png',
})

export default function PublicMap() {
  const [leaks, setLeaks] = useState([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    loadLeaks()
  }, [])

  const loadLeaks = async () => {
    try {
      const q = query(
        collection(db, 'leakReports'),
        where('status', '!=', 'closed'),
        orderBy('urgencyScore', 'desc'),
        limit(100)
      )

      const snapshot = await getDocs(q)
      const leaksData = snapshot.docs.map(doc => ({
        id: doc.id,
        ...doc.data()
      }))

      setLeaks(leaksData)
    } catch (error) {
      console.error('Error loading leaks:', error)
    } finally {
      setLoading(false)
    }
  }

  const getMarkerColor = (severity) => {
    switch (severity) {
      case 'gusher':
        return 'red'
      case 'stream':
        return 'orange'
      default:
        return 'blue'
    }
  }

  return (
    <div style={{ height: '100vh', width: '100%', position: 'relative' }}>
      <div style={{
        position: 'absolute',
        top: 20,
        left: 20,
        zIndex: 1000,
        background: 'white',
        padding: '16px 24px',
        borderRadius: '12px',
        boxShadow: '0 2px 8px rgba(0,0,0,0.1)',
      }}>
        <h1 style={{ 
          margin: 0, 
          fontSize: '24px', 
          color: 'var(--primary-blue)',
          fontFamily: 'Poppins'
        }}>
          💧 AquaWatch SA
        </h1>
        <p style={{ margin: '4px 0 0 0', fontSize: '14px', color: '#666' }}>
          {leaks.length} active leaks reported
        </p>
      </div>

      {loading ? (
        <div style={{
          display: 'flex',
          justifyContent: 'center',
          alignItems: 'center',
          height: '100%'
        }}>
          <div>Loading map...</div>
        </div>
      ) : (
        <MapContainer
          center={[-25.7479, 28.2293]} // Pretoria, South Africa
          zoom={12}
          style={{ height: '100%', width: '100%' }}
        >
          <TileLayer
            attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
            url="https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png"
          />
          {leaks.map(leak => {
            const location = leak.location
            if (!location) return null

            return (
              <Marker
                key={leak.id}
                position={[location.latitude, location.longitude]}
              >
                <Popup>
                  <div style={{ minWidth: '200px' }}>
                    <h3 style={{ margin: '0 0 8px 0', fontSize: '16px' }}>
                      {leak.severity?.toUpperCase() || 'LEAK'}
                    </h3>
                    <p style={{ margin: '4px 0', fontSize: '14px' }}>
                      <strong>Location:</strong> {leak.address || 'Unknown'}
                    </p>
                    <p style={{ margin: '4px 0', fontSize: '14px' }}>
                      <strong>Status:</strong> {leak.status || 'Pending'}
                    </p>
                    {leak.description && (
                      <p style={{ margin: '8px 0 0 0', fontSize: '12px', color: '#666' }}>
                        {leak.description}
                      </p>
                    )}
                    {leak.imageUrl && (
                      <img 
                        src={leak.imageUrl} 
                        alt="Leak" 
                        style={{ 
                          width: '100%', 
                          marginTop: '8px', 
                          borderRadius: '4px' 
                        }} 
                      />
                    )}
                  </div>
                </Popup>
              </Marker>
            )
          })}
        </MapContainer>
      )}

      <div style={{
        position: 'absolute',
        bottom: 20,
        right: 20,
        zIndex: 1000,
      }}>
        <a
          href="/login"
          style={{
            background: 'var(--primary-blue)',
            color: 'white',
            padding: '12px 24px',
            borderRadius: '8px',
            textDecoration: 'none',
            fontWeight: '600',
            boxShadow: '0 2px 8px rgba(0,0,0,0.2)',
          }}
        >
          Municipal Login
        </a>
      </div>
    </div>
  )
}
