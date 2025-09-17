# Hướng Dẫn Setup Game Z-Valley

## 🎮 Tổng Quan Game
Game tower defense + quản lý tài nguyên với chu kỳ ngày đêm. Dân làm việc ban ngày, bảo vệ ban đêm.

## 📋 Các Bước Setup Unity Scene

### 1. Tạo Các GameObjects
Tạo các GameObject trống trong scene:

```
Game Scene
├── Managers/ (thư mục chứa các manager)
│   ├── GameManager (gắn script GameManager.cs)
│   ├── ResourceSystem (gắn script ResourceSystem.cs) 
│   ├── PeopleSystem (gắn script PeopleSystem.cs)
│   ├── DayNightCycle (gắn script DayNightCycle.cs)
│   ├── CitizenManager (gắn script CitizenManager.cs)
│   ├── ResourceSpawner (gắn script ResourceSpawner.cs)
│   └── WallBuilder (gắn script WallBuilder.cs)
├── World/ (thư mục chứa các đối tượng thế giới)
│   ├── Warehouse (gắn script Warehouse.cs)
│   └── Camera (Main Camera)
└── UI/ (thư mục chứa giao diện)
    └── Canvas (gắn script GameUI.cs)
```

### 2. Tạo Các Prefabs

#### 2.1 Prefabs Dân Cư
- **WorkerUnit**: GameObject có WorkerUnit.cs, Health.cs, Rigidbody2D, Collider2D
- **DefenderUnit**: GameObject có DefenderUnit.cs, Health.cs, MeleeAttacker.cs, Rigidbody2D, Collider2D

#### 2.2 Prefabs Nguồn Tài Nguyên
- **TreeNode**: GameObject có TreeNode.cs, SpriteRenderer (hình vuông nâu), Collider2D
- **RockNode**: GameObject có RockNode.cs, SpriteRenderer (hình vuông xám), Collider2D
- **Berry**: GameObject có ResourceNode.cs, SpriteRenderer (hình tròn đỏ), Collider2D

#### 2.3 Prefabs Quái Vật
- **BaseEnemy**: GameObject có BaseEnemy.cs, Health.cs, Rigidbody2D, Collider2D
- **GoblinEnemy**: GameObject có GoblinEnemy.cs, Health.cs, Rigidbody2D, Collider2D

#### 2.4 Prefabs Phòng Thủ
- **WallSegment**: GameObject có WallSegment.cs, Health.cs, SpriteRenderer (hình chữ nhật nâu), Collider2D
- **DefensePost**: GameObject có DefensePost.cs, SpriteRenderer (hình tròn xanh nhỏ), Collider2D

### 3. Tạo ScriptableObjects

#### 3.1 Loại Tài Nguyên
Tạo 3 ResourceTypeSO assets:
- **Food**: id = "Food"  
- **Wood**: id = "Wood"
- **Stone**: id = "Stone"

Đường dẫn: `Assets/Resources/ResourceTypes/`

### 4. Cấu Hình Các Managers

#### 4.1 ResourceSystem
- Gán tham chiếu Food, Wood, Stone SO
- Đặt số lượng tài nguyên ban đầu

#### 4.2 CitizenManager  
- Gán prefabs WorkerUnit và DefenderUnit
- Đặt spawn point (Warehouse transform)
- Đặt workerRatio = 0.7 (70% workers)

#### 4.3 ResourceSpawner
- Gán prefabs TreeNode, RockNode, Berry
- Gán tham chiếu Wood, Stone, Food SO
- Cấu hình số lượng spawn và khu vực

#### 4.4 DayNightCycle
- Đặt dayDuration = 20s (cho test)
- Đặt nightDuration = 10s
- Cấu hình màu sắc ánh sáng

#### 4.5 GameManager
- Đặt survivalDays = 7
- Bật checkWallHealth = true
- Đặt minWallHealthPercent = 0.1 (10%)

### 5. Thiết Lập Camera
- Đặt vị trí camera ở (0, 0, -10)
- Chọn Orthographic
- Size = 10 
- Clear Flags = Solid Color
- Background = màu xanh lá nhạt

### 6. Thiết Lập UI (Tùy chọn)
- Tạo Canvas với script GameUI
- Thêm các Text components cho tài nguyên, dân số, v.v.

## 🎮 Điều Khiển

- **B**: Bật/tắt chế độ xây tường
- **F1**: Bật/tắt bảng debug
- **Space**: Tạm dừng/Tiếp tục
- **F**: Ép buộc ban đêm (debug)
- **G**: Ép buộc ban ngày (debug)
- **ESC**: Menu tạm dừng

## 🎯 Luồng Chơi

### Giai Đoạn Ban Ngày
- Workers spawn và thu thập Food/Wood/Stone
- Defenders ngủ trong nhà
- Xây tường với phím B + kéo chuột

### Giai Đoạn Ban Đêm
- Workers ngủ trong nhà
- Defenders thức dậy và tuần tra tường
- Quái vật spawn và tấn công (thứ tự ưu tiên: Tường → Defender → Worker)

### Điều Kiện Thắng/Thua
- **Thắng**: Sống sót 7 ngày
- **Thua**: Dân số = 0 HOẬC Máu tường < 10%

## 🔧 Mẹo Test Game

1. Bắt đầu với fast time (phím T) để test chu kỳ ngày/đêm
2. Dùng Context Menu commands trên các managers để debug
3. Kiểm tra Console xem logs chi tiết
4. Dùng phím F/G để ép buộc ngày/đêm cho test

## 🐛 Xử Lý Lỗi

- **Không có workers spawn**: Kiểm tra CitizenManager có gán prefabs chưa
- **Không có tài nguyên**: Kiểm tra ResourceSpawner có gán prefabs và SOs chưa
- **Quái không tấn công**: Kiểm tra enemies có ICombatTarget interface chưa
- **Ngày/đêm không hoạt động**: Kiểm tra DayNightCycle có Light2D component chưa

## 📂 Cấu Trúc File
```
Assets/Scenes/Scripts/
├── Combat/ (hệ thống chiến đấu)
├── Core/ (các hệ thống cốt lõi)
├── Enemy/ (quái vật)
├── People/ (quản lý dân cư)
├── UI/ (giao diện)
├── Units/ (các unit)
├── World/ (thế giới game)
└── ScriptableObjects/ (dữ liệu game)
```

## 🎉 Sẵn Sàng Chơi!
Sau khi setup xong, nhấn Play và tận hưởng game tower defense của bạn! 🏰⚔️

---

## 📝 Hướng Dẫn Chi Tiết Thêm

### 🎮 Cách Chơi:
1. **Bắt đầu**: Game tự động spawn dân cư và tài nguyên
2. **Ban ngày**: Workers tự động đi kiếm berry (food), gỗ (wood), đá (stone)
3. **Xây tường**: Nhấn B để vào chế độ xây, kéo chuột để xây tường
4. **Ban đêm**: Workers về nhà ngủ, Defenders thức dậy bảo vệ
5. **Quái tấn công**: Quái sẽ tấn công tường trước, rồi đến defenders, cuối cùng là workers
6. **Mục tiêu**: Sống sót 7 ngày để thắng!

### 🚀 Mẹo Chơi Hay:
- Xây tường bao quanh khu vực quan trọng
- Để defenders gần tường để hỗ trợ phòng thủ
- Kiểm tra máu tường thường xuyên
- Cân bằng giữa workers và defenders (70%-30%)
- Thu thập đủ tài nguyên trước khi xây tường
