import { useState, useEffect } from 'react'
import { useAuth } from '../contexts/AuthContext'
import { collection, query, where, getDocs, onSnapshot, orderBy } from 'firebase/firestore'
import { db } from '../firebase/config'
import { signOut } from 'firebase/auth'
import { auth } from '../firebase/config'
import { useNavigate } from 'react-router-dom'
import { BarChart, Bar, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, PieChart, Pie, Cell } from 'recharts'

export default function Dashboard() {
  const { currentUser, userData } = useAuth()
  const navigate = useNavigate()
  const [leaks, setLeaks] = useState([])
  const [stats, setStats] = useState({
    total: 0,
    pending: 0,
    inProgress: 0,
    resolved: 0
  })

  useEffect(() => {
    if (!userData?.municipality) return

    const q = query(
      collection(db, 'leakReports'),
      where('municipality', '==', userData.municipality),
      orderBy('createdAt', 'desc')
    )

    const unsubscribe = onSnapshot(q, (snapshot) => {
      const leaksData = snapshot.docs.map(doc => ({
        id: doc.id,
        ...doc.data()
      }))

      setLeaks(leaksData)
      
      // Calculate stats
      const newStats = {
        total: leaksData.length,
        pending: leaksData.filter(l => l.status === 'pending').length,
        inProgress: leaksData.filter(l => l.status === 'in_progress').length,
        resolved: leaksData.filter(l => l.status === 'resolved').length
      }
      setStats(newStats)
    })

    return () => unsubscribe()
  }, [userData])

  const handleLogout = async () => {
    await signOut(auth)
    navigate('/')
  }

  const statusColors = {
    pending: '#FF6B35',
    in_progress: '#00D9FF',
    resolved: '#00C48C',
    closed: '#999'
  }

  const chartData = [
    { name: 'Pending', value: stats.pending },
    { name: 'In Progress', value: stats.inProgress },
    { name: 'Resolved', value: stats.resolved }
  ]

  const COLORS = ['#FF6B35', '#00D9FF', '#00C48C']

  return (
    <div style={{ minHeight: '100vh', background: '#f5f5f5' }}>
      {/* Header */}
      <div style={{
        background: 'var(--primary-blue)',
        color: 'white',
        padding: '20px 40px',
        display: 'flex',
        justifyContent: 'space-between',
        alignItems: 'center'
      }}>
        <div>
          <h1 style={{ margin: 0, fontSize: '24px', fontFamily: 'Poppins' }}>
            💧 AquaWatch Municipal Dashboard
          </h1>
          <p style={{ margin: '4px 0 0 0', fontSize: '14px', opacity: 0.9 }}>
            {userData?.municipality || 'Municipality'}
          </p>
        </div>
        <div style={{ display: 'flex', alignItems: 'center', gap: '16px' }}>
          <span>{currentUser?.email}</span>
          <button
            onClick={handleLogout}
            style={{
              padding: '8px 16px',
              background: 'rgba(255,255,255,0.2)',
              border: 'none',
              borderRadius: '6px',
              color: 'white',
              cursor: 'pointer'
            }}
          >
            Logout
          </button>
        </div>
      </div>

      <div style={{ padding: '40px' }}>
        {/* Stats Cards */}
        <div style={{
          display: 'grid',
          gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))',
          gap: '20px',
          marginBottom: '40px'
        }}>
          <StatCard title="Total Reports" value={stats.total} color="var(--primary-blue)" />
          <StatCard title="Pending" value={stats.pending} color="var(--sunset-orange)" />
          <StatCard title="In Progress" value={stats.inProgress} color="var(--vibrant-cyan)" />
          <StatCard title="Resolved" value={stats.resolved} color="var(--fresh-green)" />
        </div>

        {/* Charts */}
        <div style={{
          display: 'grid',
          gridTemplateColumns: 'repeat(auto-fit, minmax(400px, 1fr))',
          gap: '20px',
          marginBottom: '40px'
        }}>
          <Card title="Reports by Status">
            <ResponsiveContainer width="100%" height={300}>
              <PieChart>
                <Pie
                  data={chartData}
                  cx="50%"
                  cy="50%"
                  labelLine={false}
                  label={({ name, percent }) => `${name}: ${(percent * 100).toFixed(0)}%`}
                  outerRadius={80}
                  fill="#8884d8"
                  dataKey="value"
                >
                  {chartData.map((entry, index) => (
                    <Cell key={`cell-${index}`} fill={COLORS[index % COLORS.length]} />
                  ))}
                </Pie>
                <Tooltip />
              </PieChart>
            </ResponsiveContainer>
          </Card>

          <Card title="Recent Activity">
            <ResponsiveContainer width="100%" height={300}>
              <BarChart data={chartData}>
                <CartesianGrid strokeDasharray="3 3" />
                <XAxis dataKey="name" />
                <YAxis />
                <Tooltip />
                <Bar dataKey="value" fill="var(--primary-blue)" />
              </BarChart>
            </ResponsiveContainer>
          </Card>
        </div>

        {/* Leak Reports Table */}
        <Card title="Recent Leak Reports">
          <div style={{ overflowX: 'auto' }}>
            <table style={{ width: '100%', borderCollapse: 'collapse' }}>
              <thead>
                <tr style={{ background: '#f5f5f5' }}>
                  <th style={{ padding: '12px', textAlign: 'left', borderBottom: '2px solid #ddd' }}>Date</th>
                  <th style={{ padding: '12px', textAlign: 'left', borderBottom: '2px solid #ddd' }}>Location</th>
                  <th style={{ padding: '12px', textAlign: 'left', borderBottom: '2px solid #ddd' }}>Severity</th>
                  <th style={{ padding: '12px', textAlign: 'left', borderBottom: '2px solid #ddd' }}>Status</th>
                  <th style={{ padding: '12px', textAlign: 'left', borderBottom: '2px solid #ddd' }}>Urgency</th>
                </tr>
              </thead>
              <tbody>
                {leaks.slice(0, 10).map(leak => (
                  <tr key={leak.id} style={{ borderBottom: '1px solid #eee' }}>
                    <td style={{ padding: '12px' }}>
                      {leak.createdAt?.toDate?.().toLocaleDateString() || 'N/A'}
                    </td>
                    <td style={{ padding: '12px' }}>{leak.address || 'Unknown'}</td>
                    <td style={{ padding: '12px', textTransform: 'capitalize' }}>
                      {leak.severity || 'N/A'}
                    </td>
                    <td style={{ padding: '12px' }}>
                      <span style={{
                        padding: '4px 12px',
                        borderRadius: '12px',
                        background: statusColors[leak.status] || '#999',
                        color: 'white',
                        fontSize: '12px',
                        textTransform: 'capitalize'
                      }}>
                        {leak.status || 'pending'}
                      </span>
                    </td>
                    <td style={{ padding: '12px' }}>
                      {leak.urgencyScore || 0}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        </Card>
      </div>
    </div>
  )
}

function StatCard({ title, value, color }) {
  return (
    <div style={{
      background: 'white',
      padding: '24px',
      borderRadius: '12px',
      boxShadow: '0 2px 8px rgba(0,0,0,0.1)'
    }}>
      <div style={{ fontSize: '14px', color: '#666', marginBottom: '8px' }}>
        {title}
      </div>
      <div style={{ fontSize: '32px', fontWeight: 'bold', color }}>
        {value}
      </div>
    </div>
  )
}

function Card({ title, children }) {
  return (
    <div style={{
      background: 'white',
      padding: '24px',
      borderRadius: '12px',
      boxShadow: '0 2px 8px rgba(0,0,0,0.1)'
    }}>
      <h3 style={{ margin: '0 0 20px 0', fontSize: '18px', fontFamily: 'Poppins' }}>
        {title}
      </h3>
      {children}
    </div>
  )
}
