import 'package:flutter/foundation.dart';
import 'package:cloud_firestore/cloud_firestore.dart';
import 'package:geolocator/geolocator.dart';

class LeakProvider with ChangeNotifier {
  final FirebaseFirestore _firestore = FirebaseFirestore.instance;

  List<Map<String, dynamic>> _leaks = [];
  bool _isLoading = false;
  String? _error;

  List<Map<String, dynamic>> get leaks => _leaks;
  bool get isLoading => _isLoading;
  String? get error => _error;

  Future<void> loadLeaks({
    String? municipality,
    String? suburb,
    String? status,
  }) async {
    _isLoading = true;
    _error = null;
    notifyListeners();

    try {
      Query query = _firestore.collection('leakReports');

      if (municipality != null) {
        query = query.where('municipality', isEqualTo: municipality);
      }

      if (suburb != null) {
        query = query.where('suburb', isEqualTo: suburb);
      }

      if (status != null) {
        query = query.where('status', isEqualTo: status);
      }

      query = query.orderBy('createdAt', descending: true).limit(50);

      final snapshot = await query.get();
      _leaks = snapshot.docs
          .map((doc) => {'id': doc.id, ...doc.data() as Map<String, dynamic>})
          .toList();

      _isLoading = false;
      notifyListeners();
    } catch (e) {
      _error = e.toString();
      _isLoading = false;
      notifyListeners();
    }
  }

  Future<String?> reportLeak({
    required String userId,
    required String userName,
    required Position location,
    required String address,
    required String suburb,
    required String municipality,
    required String severity,
    required String category,
    required String description,
    String? imageUrl,
  }) async {
    try {
      // Calculate urgency score (simple algorithm)
      int urgencyScore = _calculateUrgencyScore(severity, category);

      final leakData = {
        'userId': userId,
        'userName': userName,
        'location': GeoPoint(location.latitude, location.longitude),
        'address': address,
        'suburb': suburb,
        'municipality': municipality,
        'severity': severity,
        'category': category,
        'description': description,
        'imageUrl': imageUrl ?? '',
        'status': 'pending',
        'urgencyScore': urgencyScore,
        'upvotes': 0,
        'createdAt': FieldValue.serverTimestamp(),
      };

      final docRef = await _firestore.collection('leakReports').add(leakData);

      // Update user stats
      await _firestore.collection('users').doc(userId).update({
        'leaksReported': FieldValue.increment(1),
        'points': FieldValue.increment(10),
      });

      // Update municipality stats
      await _firestore.collection('municipalities')
          .doc(municipality)
          .set({
        'totalLeaksReported': FieldValue.increment(1),
      }, SetOptions(merge: true));

      return docRef.id;
    } catch (e) {
      print('Error reporting leak: $e');
      return null;
    }
  }

  int _calculateUrgencyScore(String severity, String category) {
    int score = 0;

    // Severity points
    switch (severity) {
      case 'gusher':
        score += 50;
        break;
      case 'stream':
        score += 30;
        break;
      case 'drip':
        score += 10;
        break;
    }

    // Category points
    if (category == 'burst_pipe') {
      score += 20;
    } else if (category == 'illegal_connection') {
      score += 15;
    }

    return score;
  }

  Future<void> upvoteLeak(String leakId) async {
    try {
      await _firestore.collection('leakReports').doc(leakId).update({
        'upvotes': FieldValue.increment(1),
        'urgencyScore': FieldValue.increment(5),
      });
    } catch (e) {
      print('Error upvoting leak: $e');
    }
  }

  Stream<QuerySnapshot> getLeaksStream({
    String? municipality,
    String? status,
  }) {
    Query query = _firestore.collection('leakReports');

    if (municipality != null) {
      query = query.where('municipality', isEqualTo: municipality);
    }

    if (status != null) {
      query = query.where('status', isEqualTo: status);
    }

    return query.orderBy('urgencyScore', descending: true).snapshots();
  }
}
