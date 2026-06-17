<h1 align="center">🔍 Family File Renamer</h1>

<p align="center">
  <strong>เครื่องมือจัดการและเปลี่ยนชื่อไฟล์แฟมิลี่ (Revit Family) แบบ Standalone สำหรับ Windows</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=c-sharp" alt="C#">
  <img src="https://img.shields.io/badge/UI-WPF-512BD4?style=for-the-badge" alt="WPF">
  <img src="https://img.shields.io/badge/Framework-.NET%208-512BD4?style=for-the-badge" alt=".NET 8">
</p>

---

## 💡 ภาพรวม (Overview)
เครื่องมือ **Family Renamer** ถูกออกแบบมาเพื่อจัดการและตั้งชื่อแฟมิลี่ใหม่ (Find and Replace) ได้อย่างเป็นระบบ สำหรับเปลี่ยนชื่อไฟล์ `.rfa` และไฟล์ `.txt` (Type Catalog) จำนวนมากใน Library Folder ใดๆ บนเครื่อง

ไม่ต้องมานั่งเปลี่ยนชื่อทีละไฟล์ให้เสียเวลาอีกต่อไป!

## ✨ ฟีเจอร์หลัก (Key Features)
- 🚀 **Find and Replace แบบ Bulk:** สามารถเปลี่ยนชื่อแฟมิลี่หลายๆ ตัวพร้อมกันได้ในคลิกเดียว
- 🎯 **Advanced Filtering:** ค้นหาไฟล์ได้ง่ายด้วยระบบ Wildcard (เช่น `*door*`) และตัวกรองนามสกุลไฟล์
- 🔄 **Relative Path & Grouping:** จัดกลุ่มตารางผลลัพธ์ตามชื่อโฟลเดอร์ให้ดูง่ายสบายตา พร้อมระบบ Virtualization สแกนไดรฟ์ใหญ่ๆ ได้ไม่มีค้าง!
- 🎨 **Sync Type Catalog:** ระบบจะเปลี่ยนชื่อไฟล์ `.txt` ที่เป็น Type Catalog คู่กับไฟล์ `.rfa` ให้โดยอัตโนมัติ

## 🛠️ การติดตั้ง (Installation)
1. Build โปรเจกต์ด้วย Visual Studio (ใช้ Target Framework `.NET 8`) หรือโหลดตัวที่คอมไพล์แล้ว
2. เข้าไปที่โฟลเดอร์ `FileRenamer/bin/Debug/net8.0-windows/`
3. เปิดไฟล์ `FileRenamer.exe` และเริ่มใช้งานได้ทันที

## 🚀 วิธีใช้งาน (How to Use)
1. เปิดโปรแกรมและเลือกโฟลเดอร์ Library
2. ระบุคำที่ต้องการค้นหา (Find) และคำที่ต้องการเปลี่ยน (Replace)
3. กด Apply Preview เพื่อดูผลลัพธ์
4. กด Execute เพื่อยืนยันการเปลี่ยนชื่อไฟล์ทั้งหมด

## 🧑💻 ประวัติการพัฒนา (Development Log)
โปรเจกต์นี้มีไฟล์บันทึกการอัปเดต (`CHANGELOG.md`) (ใช้เป็นการภายใน) เพื่อใช้ติดตามฟีเจอร์และอัปเดตต่างๆ

---
*พัฒนาด้วย ❤️ เพื่อยกระดับการทำงานสาย BIM*
