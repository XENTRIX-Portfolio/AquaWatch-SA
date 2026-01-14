# Firestore API Reference

## Collections

### users

User profiles and statistics.

**Document Structure:**
```typescript
{
  name: string
  email: string
  phone: string
  role: 'citizen' | 'municipal_staff' | 'admin'
  municipality: string
  suburb: string
  points: number
  leaksReported: number
  waterSaved: number
  fcmToken: string
  createdAt: Timestamp
}
```

**Queries:**
- Get user by ID: `users/{userId}`
- Get leaderboard: `users` where `municipality == X` order by `points` desc

### leakReports

Citizen-reported water leaks.

**Document Structure:**
```typescript
{
  userId: string
  userName: string
  location: GeoPoint
  address: string
  suburb: string
  municipality: string
  severity: 'drip' | 'stream' | 'gusher'
  category: 'leak' | 'burst_pipe' | 'illegal_connection'
  description: string
  imageUrl: string
  status: 'pending' | 'assigned' | 'in_progress' | 'resolved' | 'closed'
  urgencyScore: number
  upvotes: number
  assignedTo: string
  resolvedImageUrl: string
  estimatedLitersSaved: number
  createdAt: Timestamp
  resolvedAt: Timestamp
}
```

**Queries:**
- Get pending leaks: `leakReports` where `status == 'pending'` order by `urgencyScore` desc
- Get leaks by municipality: `leakReports` where `municipality == X`
- Get leaks by suburb: `leakReports` where `suburb == X`

### waterUsage

Household water consumption readings.

**Document Structure:**
```typescript
{
  liters: number
  month: number
  year: number
  meterReading: number
  createdAt: Timestamp
}
```

**Path:** `waterUsage/{userId}/readings/{readingId}`

### challenges

Conservation challenges.

**Document Structure:**
```typescript
{
  title: string
  description: string
  type: 'individual' | 'community'
  targetLiters: number
  reward: string
  startDate: Timestamp
  endDate: Timestamp
  participants: string[]
}
```

### municipalities

Municipality information and statistics.

**Document Structure:**
```typescript
{
  name: string
  province: string
  contactEmail: string
  contactPhone: string
  totalLeaksReported: number
  totalLeaksResolved: number
  avgResponseTime: number
  waterSaved: number
}
```

### notifications

System notifications and alerts.

**Document Structure:**
```typescript
{
  title: string
  body: string
  type: 'alert' | 'outage' | 'achievement'
  municipality: string
  suburb?: string
  createdAt: Timestamp
  expiresAt: Timestamp
}
```

## Security Rules

See `firebase/firestore.rules` for complete security rules.

**Key Rules:**
- Users can read their own data
- Anyone can read leak reports (public map)
- Only authenticated users can create leak reports
- Only staff can update leak status
- Users can only read/write their own water usage

## Indexes Required

See `firebase/firestore.indexes.json` for required composite indexes.

**Key Indexes:**
- `leakReports`: `municipality` + `status` + `urgencyScore`
- `leakReports`: `municipality` + `status` + `createdAt`
- `users`: `municipality` + `points`
- `leakReports`: `suburb` + `status` + `createdAt`
