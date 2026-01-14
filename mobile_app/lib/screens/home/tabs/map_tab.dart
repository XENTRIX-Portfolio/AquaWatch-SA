import 'package:flutter/material.dart';
import 'package:google_maps_flutter/google_maps_flutter.dart';
import 'package:provider/provider.dart';
import 'package:cloud_firestore/cloud_firestore.dart';
import '../../../providers/leak_provider.dart';

class MapTab extends StatefulWidget {
  const MapTab({super.key});

  @override
  State<MapTab> createState() => _MapTabState();
}

class _MapTabState extends State<MapTab> {
  final Set<Marker> _markers = {};

  @override
  void initState() {
    super.initState();
    _loadLeaks();
  }

  void _loadLeaks() {
    final leakProvider = Provider.of<LeakProvider>(context, listen: false);
    leakProvider.loadLeaks();
    
    // Listen to leaks changes
    leakProvider.addListener(_updateMarkers);
  }

  void _updateMarkers() {
    final leakProvider = Provider.of<LeakProvider>(context, listen: false);
    final leaks = leakProvider.leaks;

    setState(() {
      _markers.clear();
      for (var leak in leaks) {
        final location = leak['location'] as GeoPoint?;
        if (location != null) {
          _markers.add(
            Marker(
              markerId: MarkerId(leak['id'] as String),
              position: LatLng(location.latitude, location.longitude),
              infoWindow: InfoWindow(
                title: leak['severity'] as String? ?? 'Leak',
                snippet: leak['address'] as String? ?? '',
              ),
              icon: _getMarkerIcon(leak['severity'] as String? ?? 'drip'),
            ),
          );
        }
      }
    });
  }

  BitmapDescriptor _getMarkerIcon(String severity) {
    // In production, use BitmapDescriptor.fromAssetImage for custom icons
    return BitmapDescriptor.defaultMarkerWithHue(
      severity == 'gusher' ? BitmapDescriptor.hueRed :
      severity == 'stream' ? BitmapDescriptor.hueOrange :
      BitmapDescriptor.hueBlue,
    );
  }

  @override
  void dispose() {
    final leakProvider = Provider.of<LeakProvider>(context, listen: false);
    leakProvider.removeListener(_updateMarkers);
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    return Stack(
      children: [
        GoogleMap(
          initialCameraPosition: const CameraPosition(
            target: LatLng(-25.7479, 28.2293), // Pretoria, South Africa
            zoom: 12,
          ),
          markers: _markers,
          myLocationEnabled: true,
          myLocationButtonEnabled: true,
        ),
        Positioned(
          top: 16,
          left: 16,
          right: 16,
          child: Card(
            child: Padding(
              padding: const EdgeInsets.all(16),
              child: Row(
                children: [
                  const Icon(Icons.info_outline),
                  const SizedBox(width: 8),
                  Expanded(
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      mainAxisSize: MainAxisSize.min,
                      children: [
                        const Text(
                          'Leak Map',
                          style: TextStyle(
                            fontWeight: FontWeight.bold,
                            fontSize: 16,
                          ),
                        ),
                        Text(
                          '${_markers.length} leaks reported',
                          style: const TextStyle(fontSize: 12),
                        ),
                      ],
                    ),
                  ),
                ],
              ),
            ),
          ),
        ),
      ],
    );
  }
}
