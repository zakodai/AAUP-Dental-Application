## 🦷 AAUP Dental Application

A mobile application developed as a graduation project at the **Arab American University (AAUP)** that bridges the gap between **patients seeking free dental care** and **dental students** who need real clinical cases for their practical training.

### 🌟 Overview

The app acts as a smart broker between two parties:
- **Patients** who need affordable dental treatment
- **Dental students** at AAUP who provide free procedures as part of their education

Rather than spending time searching for cases manually, students can find suitable patients through the app — and patients can receive care they might not otherwise access.

### ✨ Key Features

- 🤖 **AI-Powered Diagnosis** — Uses a YOLOv11-based model (trained on 578 dental images, achieving **94.7% mAP**) to provide preliminary dental anomaly detection from photos uploaded by patients
- 🔗 **Patient–Student Matching** — Instructors can match available patients with appropriate dental students based on their cases
- 💬 **In-App Chat** — Real-time messaging between patients, students, instructors, and admins
- 📅 **Appointment Scheduling** — Students can create, update, and delete appointments; patients can accept or reject them
- 📋 **Case Reporting** — Students submit treatment reports; instructors can review and assess them
- 🔔 **Push Notifications** — Users are notified about appointments, messages, and updates
- 👥 **Multi-Role System** — Separate interfaces and permissions for Patients, Students, Instructors, and Admins
- 🛡️ **Secure & Scalable** — Built with performance, security, and cross-platform compatibility in mind

### 🧠 AI Model

The dental anomaly detection model was trained using the **Ultralytics YOLOv11n** framework and deployed via the **Roboflow API** for real-time cloud inference. It detects conditions such as dental calcification, gingivitis, gum atrophy, and more.

| Metric    | Score  |
|-----------|--------|
| mAP       | 94.7%  |
| Precision | 98.5%  |
| Recall    | 92.1%  |

