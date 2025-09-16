# 🎮 COMPLETE SETUP GUIDE - ZValley Project

## 🎯 **TỔNG QUAN HỆ THỐNG ĐÃ TẠO**

### **💀 Enemy System:**
- BaseEnemy: AI với 5 states (Idle, Patrol, Chase, Attack, Dead)
- GoblinEnemy: Có thể ăn cắp resources
- EnemyClickHandler: Click để tấn công
- EnemyHealthBar: Thanh máu trên đầu
- EnemySpawner: Spawn enemies vào ban đêm
- EnemyManager: Debug và quản lý

### **🌅 Day/Night System:**
- DayNightCycle: Chu kỳ ngày/đêm chính
- SimpleNightEffect: Visual effects

---

## 🚀 **SETUP HOÀN CHỈNH - TỪNG BƯỚC:**

### **Bước 1: Setup Day/Night System**

#### **1.1. DayNight Manager:**
```
1. Hierarchy → Create Empty → "DayNightManager"
2. Add Component → DayNightCycle
3. Settings:
   - Day Duration: 20s (test mode)
   - Night Duration: 10s (test mode) 
   - Fast Time: ✅
```

#### **1.2. Night Effect Manager:**
```
1. Hierarchy → Create Empty → "NightEffectManager"
2. Add Component → SimpleNightEffect
3. XONG! (Tự động tạo effects)
```

---

### **Bước 2: Setup Enemy System**

#### **2.1. Tạo Goblin Prefab:**
```
1. Hierarchy → Create Empty → "Goblin"

2. Add Components:
   ✅ Sprite Renderer
   ✅ Rigidbody2D (Gravity Scale = 0, Freeze Rotation Z = ✅)
   ✅ Circle Collider 2D
   ✅ GoblinEnemy
   ✅ EnemyClickHandler  
   ✅ EnemyHealthBar

3. Setup Sprite:
   - PROJECT → Create → Sprites → Circle
   - Đổi tên "GoblinSprite" → chọn màu đỏ
   - Kéo vào Sprite Renderer của Goblin

4. Tạo Prefab:
   - Kéo Goblin từ Hierarchy → PROJECT window
   - Xóa Goblin khỏi Scene (giữ prefab)
```

#### **2.2. Setup Enemy Spawner:**
```
1. Hierarchy → Create Empty → "EnemySpawner"
2. Add Component → EnemySpawner
3. Settings:
   - Enemy Prefabs: Kéo GoblinPrefab vào
   - Spawn Interval: 5s
   - Max Enemies: 10
   - Only Spawn At Night: ✅
   - Spawn Radius: 6
```

#### **2.3. Setup Enemy Manager (Optional):**
```
1. Hierarchy → Create Empty → "EnemyManager"  
2. Add Component → EnemyManager
3. Show Debug Info: ✅
```

---

## 🎮 **CONTROLS & TESTING:**

### **🎹 Keyboard Controls:**
- **T**: Toggle fast time (10x speed)
- **F**: Force night
- **G**: Force day
- **E**: Force spawn enemy
- **K**: Kill all enemies

### **🖱️ Mouse Controls:**
- **Click Enemies**: Tấn công và gây damage
- **Hover Enemies**: Highlight màu đỏ

### **📊 GUI Panels:**
- **Góc phải**: Day/Night cycle info + controls
- **Góc trái**: Enemy system debug (nếu có EnemyManager)

---

## 🎯 **GAMEPLAY FLOW:**

### **☀️ Ban Ngày (20 giây):**
- Màn hình sáng với camera background xanh nhạt
- Workers thu thập resources an toàn
- Không có enemies spawn
- Thời gian để xây dựng và mở rộng

### **🌙 Ban Đêm (10 giây):**
- Màn hình tối với overlay xanh đậm
- Enemies spawn mỗi 5 giây (max 10 con)
- Click enemies để tấn công (25 damage)
- Goblin ăn cắp 5 resources khi tấn công worker
- Bảo vệ workers khỏi bị giết

---

## ✅ **TEST CHECKLIST:**

### **Khởi động:**
1. ✅ Chạy game → thấy GUI panel góc phải
2. ✅ Phase hiển thị "☀️ DAY" 
3. ✅ Camera background sáng

### **Day/Night Cycle:**
4. ✅ Press F → chuyển sang "🌙 NIGHT" + màn hình tối
5. ✅ Press G → chuyển sang "☀️ DAY" + màn hình sáng
6. ✅ Auto cycle sau 30 giây (20s day + 10s night)

### **Enemy System:**
7. ✅ Press F (night) → Press E → enemy spawn
8. ✅ Click enemy → enemy nhận damage + thanh máu giảm
9. ✅ Enemy AI: idle → patrol → chase workers
10. ✅ Enemy chết khi hết máu
11. ✅ Press G (day) → tất cả enemies biến mất

### **Console Logs:**
12. ✅ Thấy logs `[DayNight]` mỗi 5 giây
13. ✅ Thấy logs `[EnemySpawner]` khi spawn/kill
14. ✅ Thấy logs `[SimpleNightEffect]` khi đổi phase

---

## 🐛 **TROUBLESHOOTING:**

### **Enemy không spawn:**
- Check "Only Spawn At Night" = true
- Force night bằng F key
- Check Console logs cho lý do

### **Click không hoạt động:**
- Collider2D phải enabled
- Camera phải có Physics2DRaycaster (auto add)
- Enemy phải có EnemyClickHandler script

### **Màn hình không đổi màu:**
- Check SimpleNightEffect đã add chưa
- Xem Console logs có lỗi không
- Camera.main phải tồn tại

### **Day/Night không chạy:**
- DayNightCycle phải active
- Time.timeScale phải = 1
- Enable Fast Time để test nhanh

---

## 📈 **PERFORMANCE & BALANCE:**

### **Test Mode (hiện tại):**
- Day: 20s, Night: 10s
- Spawn Rate: 5s/enemy
- Max Enemies: 10
- Fast Time: 10x speed

### **Production Settings:**
```csharp
// Trong DayNightCycle:
dayDuration = 120f; // 2 phút
nightDuration = 60f; // 1 phút
fastTime = false;

// Trong EnemySpawner:
spawnInterval = 8f; // 8 giây/enemy
maxEnemies = 5; // Ít hơn để dễ chơi
```

---

## 🎊 **KẾT QUẢ:**

**Bạn đã có một survival game hoàn chỉnh với:**
- 🌅 Day/Night cycle với visual effects
- 👹 AI enemy system với click combat
- 💰 Resource stealing mechanics
- 🛡️ Tower defense gameplay
- 🛠️ Debug tools đầy đủ

**Game flow:** Ngày để phát triển, đêm để sinh tồn! 🌙⚔️☀️

---

## 📞 **SUPPORT:**

Nếu có lỗi, check Console logs và tìm:
- `[DayNight]` - Day/Night system issues
- `[EnemySpawner]` - Spawning problems  
- `[SimpleNightEffect]` - Visual effects issues
- `[BaseEnemy]` - AI và combat issues

**Chúc bạn có fun với game! 🎮🚀**