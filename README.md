<h1 align="center">🔍 Family File Renamer & Revit Project Family Renamer</h1>

<p align="center">
  <strong>เครื่องมือจัดการและเปลี่ยนชื่อไฟล์แฟมิลี่ (Revit Family) ทั้งแบบ Standalone สำหรับ Windows และแบบ Add-in ภายในโปรเจกต์ Revit</strong>
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Revit%20API-2025-blue?style=for-the-badge&logo=autodesk" alt="Revit 2025">
  <img src="https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=c-sharp" alt="C#">
  <img src="https://img.shields.io/badge/UI-WPF-512BD4?style=for-the-badge" alt="WPF">
  <img src="https://img.shields.io/badge/Framework-.NET%208-512BD4?style=for-the-badge" alt=".NET 8">
</p>

---

## 💡 ภาพรวม (Overview)
เครื่องมือ **Family Renamer** ถูกออกแบบมาเพื่อจัดการและตั้งชื่อแฟมิลี่ใหม่ (Find and Replace) ได้อย่างเป็นระบบ โดยแยกออกเป็น 2 ส่วนหลัก:
1. **FileRenamer (Windows Standalone):** สำหรับเปลี่ยนชื่อไฟล์ `.rfa` และไฟล์ `.txt` (Type Catalog) จำนวนมากใน Library Folder ใดๆ บนเครื่อง 
2. **RevitProjectFamilyRenamer (Revit Add-in):** สำหรับการเปลี่ยนชื่อแฟมิลี่ที่โหลดเข้าโปรเจกต์ (Loaded Families) ในโมเดล Revit 2025 โดยตรง

ไม่ต้องมานั่งเปลี่ยนชื่อทีละไฟล์หรือทีละแฟมิลี่ใน Revit ให้เสียเวลาอีกต่อไป!

## ✨ ฟีเจอร์หลัก (Key Features)
- 🚀 **Find and Replace แบบ Bulk:** สามารถเปลี่ยนชื่อแฟมิลี่หลายๆ ตัวพร้อมกันได้ในคลิกเดียว
- 🎯 **Advanced Filtering:** ค้นหาไฟล์ได้ง่ายด้วยระบบ Wildcard (เช่น `*door*`) และตัวกรองนามสกุลไฟล์
- 🔄 **Relative Path & Grouping (Standalone):** จัดกลุ่มตารางผลลัพธ์ตามชื่อโฟลเดอร์ให้ดูง่ายสบายตา พร้อมระบบ Virtualization สแกนไดรฟ์ใหญ่ๆ ได้ไม่มีค้าง!
- 🎨 **Sync Type Catalog:** ระบบจะเปลี่ยนชื่อไฟล์ `.txt` ที่เป็น Type Catalog คู่กับไฟล์ `.rfa` ให้โดยอัตโนมัติ
- 🛠 **Safe Execution:** ระบบ Transaction ใน Revit API ปกป้องข้อมูลของคุณไม่ให้พัง และสามารถตั้งชื่อใหม่ได้อย่างปลอดภัย

## 🛠️ การติดตั้ง (Installation)
### สำหรับ FileRenamer (Standalone)
1. เข้าไปที่โฟลเดอร์ `FileRenamer/bin/Debug/net8.0-windows/`
2. เปิดไฟล์ `FileRenamer.exe` และเริ่มใช้งานได้ทันที

### สำหรับ RevitProjectFamilyRenamer (Revit Add-in)
1. Build โปรเจกต์ด้วย Visual Studio (ใช้ Target Framework `.NET 8`)
2. คัดลอกโฟลเดอร์ `bin` ไปไว้ในพื้นที่ที่ต้องการ
3. แก้ไข Path ในไฟล์ `RevitProjectFamilyRenamer.addin` ให้ชี้ไปยังตำแหน่ง `.dll` 
4. นำไฟล์ `.addin` ไปวางที่:
   `%APPDATA%\Autodesk\Revit\Addins\2025`
5. เปิด Autodesk Revit 2025 อีกครั้ง

## 🚀 วิธีใช้งาน (How to Use)
**การใช้ FileRenamer:**
1. เปิดโปรแกรมและเลือกโฟลเดอร์ Library
2. ระบุคำที่ต้องการค้นหา (Find) และคำที่ต้องการเปลี่ยน (Replace)
3. กด Apply Preview เพื่อดูผลลัพธ์
4. กด Execute เพื่อยืนยันการเปลี่ยนชื่อไฟล์ทั้งหมด

**การใช้ Revit Add-in:**
1. เปิดโปรเจกต์ Revit 2025
2. ไปที่แท็บ Ribbon > กดรันคำสั่ง **Family Renamer**
3. ค้นหาและแทนที่ชื่อแฟมิลี่ที่ต้องการ แล้วกดยืนยัน!

---
*พัฒนาด้วย ❤️ เพื่อยกระดับการทำงานสาย BIM*
