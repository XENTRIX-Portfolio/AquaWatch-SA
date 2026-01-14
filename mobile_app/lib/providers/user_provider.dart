import 'package:flutter/foundation.dart';
import 'package:cloud_firestore/cloud_firestore.dart';

class UserProvider with ChangeNotifier {
  final FirebaseFirestore _firestore = FirebaseFirestore.instance;

  List<Map<String, dynamic>> _leaderboard = [];
  bool _isLoading = false;

  List<Map<String, dynamic>> get leaderboard => _leaderboard;
  bool get isLoading => _isLoading;

  Future<void> loadLeaderboard(String municipality) async {
    _isLoading = true;
    notifyListeners();

    try {
      final snapshot = await _firestore
          .collection('users')
          .where('municipality', isEqualTo: municipality)
          .orderBy('points', descending: true)
          .limit(100)
          .get();

      _leaderboard = snapshot.docs
          .map((doc) => {'id': doc.id, ...doc.data()})
          .toList();

      _isLoading = false;
      notifyListeners();
    } catch (e) {
      print('Error loading leaderboard: $e');
      _isLoading = false;
      notifyListeners();
    }
  }

  Future<void> updateWaterUsage({
    required String userId,
    required int liters,
    required int month,
    required int year,
    required int meterReading,
  }) async {
    try {
      await _firestore
          .collection('waterUsage')
          .doc(userId)
          .collection('readings')
          .add({
        'liters': liters,
        'month': month,
        'year': year,
        'meterReading': meterReading,
        'createdAt': FieldValue.serverTimestamp(),
      });

      // Simple calculation: if usage decreased, add to saved
      // This is a simplified version - you'd compare with previous month
      await _firestore.collection('users').doc(userId).update({
        'waterSaved': FieldValue.increment(liters > 0 ? -liters : 0),
      });
    } catch (e) {
      print('Error updating water usage: $e');
    }
  }
}
