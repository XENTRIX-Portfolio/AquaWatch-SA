/**
 * Cloud Functions for AquaWatch SA
 * 
 * These functions help optimize costs and automate tasks
 */

const functions = require('firebase-functions');
const admin = require('firebase-admin');

admin.initializeApp();

/**
 * Cleanup old resolved leaks (runs daily)
 * Moves leaks older than 90 days to 'closed' status
 * This helps reduce storage and query costs
 */
exports.cleanupOldLeaks = functions.pubsub
  .schedule('every 24 hours')
  .timeZone('Africa/Johannesburg')
  .onRun(async (context) => {
    const db = admin.firestore();
    const cutoffDate = admin.firestore.Timestamp.fromDate(
      new Date(Date.now() - 90 * 24 * 60 * 60 * 1000) // 90 days ago
    );

    try {
      const oldLeaks = await db.collection('leakReports')
        .where('status', '==', 'resolved')
        .where('resolvedAt', '<', cutoffDate)
        .limit(500) // Process in batches
        .get();

      if (oldLeaks.empty) {
        console.log('No old leaks to cleanup');
        return null;
      }

      const batch = db.batch();
      let count = 0;

      oldLeaks.docs.forEach(doc => {
        batch.update(doc.ref, { 
          status: 'closed',
          closedAt: admin.firestore.FieldValue.serverTimestamp()
        });
        count++;
      });

      await batch.commit();
      console.log(`Closed ${count} old leak reports`);
      return null;
    } catch (error) {
      console.error('Error cleaning up old leaks:', error);
      return null;
    }
  });

/**
 * Update municipality statistics (triggered on leak status change)
 * Pre-calculates stats to avoid expensive aggregation queries
 */
exports.updateMunicipalityStats = functions.firestore
  .document('leakReports/{leakId}')
  .onWrite(async (change, context) => {
    const db = admin.firestore();
    const before = change.before.data();
    const after = change.after.data();

    // Only process if status changed
    if (before && after && before.status === after.status) {
      return null;
    }

    const municipality = after?.municipality || before?.municipality;
    if (!municipality) return null;

    try {
      // Get current stats
      const municipalityRef = db.collection('municipalities').doc(municipality);
      const municipalityDoc = await municipalityRef.get();

      // Count leaks by status
      const [pending, inProgress, resolved] = await Promise.all([
        db.collection('leakReports')
          .where('municipality', '==', municipality)
          .where('status', '==', 'pending')
          .count()
          .get(),
        db.collection('leakReports')
          .where('municipality', '==', municipality)
          .where('status', '==', 'in_progress')
          .count()
          .get(),
        db.collection('leakReports')
          .where('municipality', '==', municipality)
          .where('status', '==', 'resolved')
          .count()
          .get(),
      ]);

      const stats = {
        totalLeaksReported: municipalityDoc.data()?.totalLeaksReported || 0,
        totalLeaksResolved: resolved.data().count,
        pendingLeaks: pending.data().count,
        inProgressLeaks: inProgress.data().count,
        lastUpdated: admin.firestore.FieldValue.serverTimestamp(),
      };

      await municipalityRef.set(stats, { merge: true });
      console.log(`Updated stats for ${municipality}`);
      return null;
    } catch (error) {
      console.error('Error updating municipality stats:', error);
      return null;
    }
  });

/**
 * Send notification when leak is assigned (optional)
 * Uses FCM to notify users about their reported leaks
 */
exports.notifyLeakAssigned = functions.firestore
  .document('leakReports/{leakId}')
  .onUpdate(async (change, context) => {
    const before = change.before.data();
    const after = change.after.data();

    // Only notify if status changed to 'in_progress'
    if (before.status !== 'pending' || after.status !== 'in_progress') {
      return null;
    }

    const userId = after.userId;
    if (!userId) return null;

    try {
      // Get user's FCM token
      const userDoc = await admin.firestore()
        .collection('users')
        .doc(userId)
        .get();

      const fcmToken = userDoc.data()?.fcmToken;
      if (!fcmToken) return null;

      // Send notification
      await admin.messaging().send({
        token: fcmToken,
        notification: {
          title: 'Leak Report Assigned',
          body: `Your leak report at ${after.address} has been assigned to a crew.`,
        },
        data: {
          type: 'leak_assigned',
          leakId: context.params.leakId,
        },
      });

      console.log(`Notification sent to user ${userId}`);
      return null;
    } catch (error) {
      console.error('Error sending notification:', error);
      return null;
    }
  });
