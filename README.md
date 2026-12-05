# AR Dinosaurus (Image Target) 🦖

Aplikasi **Augmented Reality (AR)** berbasis Android yang dikembangkan menggunakan **Unity 6** dengan metode *Image Tracking* untuk menampilkan objek 3D dinosaurus secara interaktif.

## ✨ Fitur Utama
- **Image Tracking:** Mendeteksi 3 marker dinosaurus (*Velociraptor*, *Stegosaurus*, dan *Pachycephalosaurus*).
- **Model 3D, Animasi & Audio:** Menampilkan objek 3D dinosaurus lengkap dengan animasi gerak dan efek suara.
- **Informasi & Kontrol Rotasi:** Menampilkan panel nama, deskripsi singkat, serta tombol rotasi kiri dan kanan (15° per klik).

## 🛠️ Teknologi
- **Engine:** Unity 6 (`6000.6.5f1`)
- **Framework AR:** AR Foundation & ARCore XR Plugin
- **Bahasa:** C#
- **3D Assets:** PBR Animated Dinosaurs (Unity Asset Store)

## 📱 Hasil Aplikasi di Android

| Velociraptor | Stegosaurus | Pachycephalosaurus |
| :---: | :---: | :---: |
| <img src="docs/images/hasil-velociraptor.jpeg" width="200"/> | <img src="docs/images/hasil-stegosaurus.jpeg" width="200"/> | <img src="docs/images/hasil-pachycephalosaurus.jpeg" width="200"/> |

## 🚀 Cara Menjalankan
1. Instal **Git LFS** terlebih dahulu sebelum *clone* agar aset 3D dan audio terunduh utuh:
   ```bash
   git lfs install
   git clone https://github.com/muhamadr25/AR_Dinosaurus.git
   ```
2. Buka folder project menggunakan **Unity Hub** (versi **6000.6.5f1** dengan modul *Android Build Support*).
3. Buka scene utama `Assets/Scenes/SampleScene.unity`, hubungkan HP Android (ARCore), lalu klik **Build and Run**.
