import 'package:flutter/material.dart';
import 'report_leak_screen.dart';

class ReportTab extends StatelessWidget {
  const ReportTab({super.key});

  @override
  Widget build(BuildContext context) {
    return SingleChildScrollView(
      padding: const EdgeInsets.all(24),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          const SizedBox(height: 20),
          const Icon(
            Icons.water_drop,
            size: 80,
            color: Color(0xFF0066CC),
          ),
          const SizedBox(height: 24),
          const Text(
            'Report a Leak',
            style: TextStyle(
              fontSize: 28,
              fontWeight: FontWeight.bold,
              fontFamily: 'Poppins',
            ),
            textAlign: TextAlign.center,
          ),
          const SizedBox(height: 8),
          const Text(
            'Help us save water by reporting leaks in your area',
            style: TextStyle(
              fontSize: 16,
              color: Colors.grey,
              fontFamily: 'Inter',
            ),
            textAlign: TextAlign.center,
          ),
          const SizedBox(height: 48),
          ElevatedButton.icon(
            onPressed: () {
              Navigator.of(context).push(
                MaterialPageRoute(
                  builder: (_) => const ReportLeakScreen(),
                ),
              );
            },
            icon: const Icon(Icons.add_circle, size: 28),
            label: const Padding(
              padding: EdgeInsets.all(16),
              child: Text(
                'Quick Report',
                style: TextStyle(fontSize: 18),
              ),
            ),
            style: ElevatedButton.styleFrom(
              padding: const EdgeInsets.symmetric(vertical: 20),
            ),
          ),
          const SizedBox(height: 32),
          _buildInfoCard(
            context,
            icon: Icons.camera_alt,
            title: 'Take a Photo',
            description: 'Snap a picture of the leak',
          ),
          const SizedBox(height: 16),
          _buildInfoCard(
            context,
            icon: Icons.location_on,
            title: 'Drop a Pin',
            description: 'We\'ll use your GPS location',
          ),
          const SizedBox(height: 16),
          _buildInfoCard(
            context,
            icon: Icons.send,
            title: 'Submit in 30 Seconds',
            description: 'Quick and easy reporting',
          ),
        ],
      ),
    );
  }

  Widget _buildInfoCard(
    BuildContext context, {
    required IconData icon,
    required String title,
    required String description,
  }) {
    return Card(
      child: Padding(
        padding: const EdgeInsets.all(16),
        child: Row(
          children: [
            Icon(icon, color: Theme.of(context).colorScheme.primary),
            const SizedBox(width: 16),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    title,
                    style: const TextStyle(
                      fontWeight: FontWeight.bold,
                      fontSize: 16,
                    ),
                  ),
                  Text(
                    description,
                    style: const TextStyle(
                      color: Colors.grey,
                      fontSize: 14,
                    ),
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }
}
