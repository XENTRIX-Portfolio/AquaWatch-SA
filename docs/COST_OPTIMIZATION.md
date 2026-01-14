# Cost Optimization Guide - Blaze Plan

Since you're on the **Blaze (pay-as-you-go) plan**, here are strategies to optimize Firestore costs while maintaining performance.

## Firestore Pricing (Blaze Plan)

- **Reads**: $0.06 per 100,000 documents
- **Writes**: $0.18 per 100,000 documents
- **Deletes**: $0.02 per 100,000 documents
- **Storage**: $0.18 per GB/month
- **Network Egress**: $0.12 per GB (first 10GB free/month)

## Cost Optimization Strategies

### 1. Query Optimization

✅ **Already Implemented:**
- All queries use `.limit()` to restrict results
- Composite indexes are properly configured
- Queries filter by municipality/suburb before fetching

**Example (Mobile App):**
```dart
query = query
  .where('municipality', isEqualTo: municipality)
  .where('status', isEqualTo: 'pending')
  .orderBy('urgencyScore', descending: true)
  .limit(50);  // ✅ Limits reads to 50 max
```

### 2. Pagination

For large datasets, implement pagination:

```dart
// Load first page
final firstPage = await query.limit(20).get();

// Load next page
final lastDoc = firstPage.docs.last;
final nextPage = await query
  .startAfterDocument(lastDoc)
  .limit(20)
  .get();
```

### 3. Cache Aggressively

**Mobile App:**
- ✅ Firestore offline persistence enabled
- ✅ Local caching reduces redundant reads

**Web App:**
- Consider adding IndexedDB caching for frequently accessed data
- Use React Query or SWR for client-side caching

**Desktop App:**
- ✅ SQLite local cache (to be implemented)
- Batch sync operations

### 4. Batch Operations

Use batch writes to reduce costs:

```dart
// Instead of multiple writes (costs more)
final batch = _firestore.batch();
batch.set(ref1, data1);
batch.set(ref2, data2);
batch.set(ref3, data3);
await batch.commit();  // Single write operation
```

### 5. Reduce Real-time Listeners

**Current Implementation:**
- Web dashboard uses real-time listeners (necessary for live updates)
- Mobile app uses one-time reads for map (✅ cost-efficient)

**Optimization:**
- Use one-time reads where real-time isn't critical
- Debounce real-time listeners (e.g., update every 5 seconds instead of instant)

### 6. Image Optimization

**Already Implemented:**
- Images compressed to 800x600px, 70% quality
- Reduces storage costs

**Additional Optimization:**
- Delete old leak images after 90 days
- Use Firebase Storage lifecycle rules to auto-delete

### 7. Data Cleanup

Implement scheduled cleanup:

```javascript
// Cloud Function (runs daily)
exports.cleanupOldLeaks = functions.pubsub
  .schedule('every 24 hours')
  .onRun(async (context) => {
    const cutoffDate = admin.firestore.Timestamp.fromDate(
      new Date(Date.now() - 90 * 24 * 60 * 60 * 1000)
    );
    
    const oldLeaks = await db.collection('leakReports')
      .where('status', '==', 'resolved')
      .where('resolvedAt', '<', cutoffDate)
      .get();
    
    const batch = db.batch();
    oldLeaks.docs.forEach(doc => {
      batch.update(doc.ref, { status: 'closed' });
    });
    await batch.commit();
  });
```

### 8. Use Subcollections Wisely

**Current Structure (✅ Good):**
```
waterUsage/{userId}/readings/{readingId}
```

This structure:
- Reduces read costs (only fetch user's data)
- Enables efficient queries
- Scales well

### 9. Monitor Usage

**Set up Billing Alerts:**
1. Go to Google Cloud Console > Billing
2. Set budget alerts at:
   - $10/month (warning)
   - $25/month (critical)
   - $50/month (hard limit)

**Track Usage:**
- Firebase Console > Usage and Billing
- Monitor daily reads/writes
- Identify expensive queries

### 10. Index Strategy

**Current Indexes (✅ Optimized):**
- All composite indexes are necessary
- No redundant indexes
- Properly ordered for query performance

## Estimated Monthly Costs

**Small Scale (1,000 users, 500 leaks/month):**
- Reads: ~50K/day = $9/month
- Writes: ~10K/day = $5.4/month
- Storage: ~1GB = $0.18/month
- **Total: ~$15/month**

**Medium Scale (10,000 users, 5,000 leaks/month):**
- Reads: ~200K/day = $36/month
- Writes: ~50K/day = $27/month
- Storage: ~5GB = $0.90/month
- **Total: ~$64/month**

**Large Scale (100,000 users, 50,000 leaks/month):**
- Reads: ~2M/day = $360/month
- Writes: ~500K/day = $270/month
- Storage: ~50GB = $9/month
- **Total: ~$639/month**

## Cost-Saving Tips

1. **Archive Old Data**: Move resolved leaks older than 1 year to a separate collection
2. **Aggregate Stats**: Pre-calculate municipality stats instead of querying all leaks
3. **Use Cloud Functions**: Run expensive operations server-side (1M invocations free/month)
4. **CDN for Images**: Use Firebase Hosting CDN for leak images (cheaper than Storage)
5. **Regional Pricing**: Deploy in cheaper regions if possible (e.g., `us-central1`)

## Monitoring Queries

Add query logging to identify expensive operations:

```dart
// Add to leak_provider.dart
void _logQueryCost(QuerySnapshot snapshot) {
  print('Query cost: ${snapshot.docs.length} reads');
  // In production, send to analytics
}
```

## Best Practices

✅ **DO:**
- Use `.limit()` on all queries
- Filter before ordering
- Cache frequently accessed data
- Use batch operations
- Monitor usage regularly

❌ **DON'T:**
- Query entire collections without limits
- Use real-time listeners unnecessarily
- Store large files in Firestore (use Storage)
- Create redundant indexes
- Ignore billing alerts

## Enterprise Features Available

With Blaze plan, you have access to:
- **Cloud Functions**: 2M invocations/month free
- **Cloud Scheduler**: For automated tasks
- **BigQuery Export**: Analyze data at scale
- **Multi-region**: Better performance globally
- **Custom Domains**: Professional branding

## Next Steps

1. Set up billing alerts
2. Monitor usage for first week
3. Implement data cleanup function
4. Add query cost logging
5. Review monthly usage reports
