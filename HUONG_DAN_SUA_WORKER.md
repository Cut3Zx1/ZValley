# Hướng Dẫn Sửa Lỗi Hệ Thống Worker - Game ZValley

## Vấn Đề
Workers trong game ZValley không hoạt động và không thu thập tài nguyên về kho.

## Nguyên Nhân Chính
1. **Chu kỳ ngày đêm**: Workers có thể bị ngủ ngay khi spawn vào ban đêm
2. **Thiếu Resource Nodes**: Không đủ hoặc cấu hình sai resource nodes
3. **Lỗi Warehouse**: Vấn đề với hệ thống giao nộp tài nguyên
4. **Lỗi Worker Spawning**: WorkerSpawner không được cấu hình đúng

## Giải Pháp Đã Tạo

### 🔧 Các File Mới/Đã Sửa

#### 1. **WorkerDebugger.cs** (MỚI)
- **Vị trí**: `Assets/Scenes/Scripts/Debug/WorkerDebugger.cs`
- **Chức năng**: Công cụ debug toàn diện cho workers
- **Tính năng**:
  - Theo dõi trạng thái hệ thống real-time
  - Tự động sửa lỗi
  - Điều khiển hotkey (F1 để bật/tắt GUI)
  - Phát hiện lỗi nghiêm trọng

#### 2. **WorkerFixer.cs** (MỚI)
- **Vị trí**: `Assets/Scenes/Scripts/Debug/WorkerFixer.cs`
- **Chức năng**: Tự động sửa các lỗi worker phổ biến
- **Tính năng**:
  - Tự động spawn worker tối thiểu
  - Reset workers bị kẹt
  - Ép thành ban ngày
  - Hotkeys: F2 (spawn), F3 (reset), F4 (ép ngày)

#### 3. **ResourceNodeValidator.cs** (MỚI)
- **Vị trí**: `Assets/Scenes/Scripts/Debug/ResourceNodeValidator.cs`
- **Chức năng**: Kiểm tra và sửa cấu hình resource nodes
- **Tính năng**:
  - Tự động validate tất cả resource nodes
  - Sửa ResourceTypeSO bị thiếu
  - Tạo test nodes nếu không có

#### 4. **Worker.cs** (ĐÃ SỬA)
- **Vị trí**: `Assets/Scenes/Scripts/Units/Worker.cs`
- **Thay đổi**:
  - Thêm nhận biết chu kỳ ngày đêm
  - Cải thiện di chuyển với Rigidbody2D
  - Xử lý lỗi tốt hơn khi giao tài nguyên
  - Debug logs chi tiết hơn
  - Thêm tùy chọn `workAtNight` để debug

## 🚀 Cách Áp Dụng Sửa Lỗi

### Bước 1: Thêm Debug Components Vào Scene
1. Mở scene game chính (`SampleScene.unity`)
2. Tạo GameObject rỗng tên "Debug Manager"
3. Thêm 3 components sau:
   - `WorkerDebugger`
   - `WorkerFixer`
   - `ResourceNodeValidator`

### Bước 2: Cấu Hình Debug Components

#### Cấu hình WorkerDebugger:
- Enable Debug Logs: ✅ **bật**
- Show On GUI: ✅ **bật**
- Auto Spawn Workers If Needed: ✅ **bật**
- Target Worker Count: **4** (hoặc số lượng mong muốn)

#### Cấu hình WorkerFixer:
- Enable Auto Fix: ✅ **bật**
- Fix Interval: **10** giây
- Minimum Workers: **2**
- Maximum Workers: **6**

#### Cấu hình ResourceNodeValidator:
- Validate On Start: ✅ **bật**
- Auto Fix Nodes: ✅ **bật**
- Gán các ResourceTypeSO assets vào:
  - Food Type
  - Wood Type
  - Stone Type

### Bước 3: Test Các Sửa Lỗi

#### Test Ngay Lập Tức:
1. **Bắt đầu Play Mode**
2. **Nhấn F1** để mở Worker Debugger GUI
3. **Kiểm tra trạng thái** của tất cả hệ thống:
   - PeopleSystem: Phải hiển thị ✅ Found
   - WorkerSpawner: Phải hiển thị ✅ Found
   - Warehouse: Phải hiển thị ✅ Found
   - ResourceSystem: Phải hiển thị ✅ Found

#### Nếu Phát Hiện Lỗi:
- **Nhấn F2** để ép spawn workers
- **Nhấn F4** để ép thành ban ngày
- **Dùng các nút GUI** trong debugger để sửa nhanh

### Bước 4: Cấu Hình Workers Có Sẵn (Tùy chọn)

Nếu bạn có Workers có sẵn trong scene:
1. Chọn từng Worker GameObject
2. Trong Worker component, bật **Work At Night** (để test)
3. Điều này cho phép workers hoạt động không phân biệt ngày đêm

## 🎮 Bảng Điều Khiển

### Phím Tắt Debug:
- **F1**: Bật/tắt Worker Debugger GUI
- **F2**: Ép spawn workers
- **F3**: Reset tất cả workers
- **F4**: Ép thành ban ngày

### Tính Năng Debug GUI:
- Theo dõi hệ thống real-time
- Trạng thái mã màu (🔴 Đỏ = Lỗi, 🟢 Xanh = OK, 🟡 Vàng = Đang xử lý)
- Nút sửa nhanh
- Logging chi tiết

## ⚠️ Các Lỗi Thường Gặp và Cách Sửa

### Lỗi: "Không có Worker objects trong scene"
**Giải pháp**: WorkerFixer sẽ tự động spawn workers. Bạn cũng có thể nhấn F2 thủ công.

### Lỗi: "Không có ResourceNodes hoạt động"
**Giải pháp**: ResourceNodeValidator sẽ phát hiện và sửa resource nodes, hoặc tạo test nodes.

### Lỗi: "Workers không di chuyển"
**Nguyên nhân có thể**:
1. Đang là ban đêm (nhấn F4 để ép ngày)
2. Không có target hợp lệ (kiểm tra ResourceNodes)
3. Workers bị kẹt (nhấn F3 để reset)

### Lỗi: "Tài nguyên không về kho"
**Kiểm tra**:
1. Warehouse có dropPoint hợp lệ
2. ResourceSystem tồn tại trong scene
3. Workers hoàn thành chu kỳ thu thập

## 📊 Theo Dõi Hiệu Suất Workers

WorkerDebugger cung cấp thông tin real-time:
- **Population System**: Hiển thị workers có sẵn vs. đã gán
- **Active Workers**: Hiển thị bao nhiêu workers đang làm việc
- **Resource Nodes**: Hiển thị điểm thu thập tài nguyên có sẵn
- **Trạng thái Ngày/Đêm**: Hiển thị pha thời gian hiện tại
- **Kho Tài Nguyên**: Hiển thị tài nguyên đã thu thập trong kho

## 🔍 Debug Nâng Cao

### Bật Logging Chi Tiết:
1. Trong WorkerDebugger, đảm bảo "Enable Debug Logs" được check
2. Kiểm tra Unity Console để xem logs chi tiết về hành vi workers
3. Tìm patterns trong việc thay đổi trạng thái workers

### Resource Types Tùy Chỉnh:
Nếu bạn có ResourceTypeSO assets tùy chỉnh:
1. Gán chúng vào ResourceNodeValidator
2. Validator sẽ tự động gán cho nodes dựa trên quy ước đặt tên

## 🎯 Kết Quả Mong Đợi

Sau khi áp dụng các sửa lỗi:
1. **Workers sẽ spawn tự động** khi game bắt đầu
2. **Workers sẽ tìm và di chuyển đến resource nodes** trong ban ngày
3. **Tài nguyên thu thập sẽ xuất hiện trong kho**
4. **Workers sẽ ngủ vào ban đêm** (trừ khi `workAtNight` được bật)
5. **Thông tin debug sẽ dễ dàng truy cập**

## 📝 Ghi Chú

- Tất cả thay đổi đều **không phá hỏng** - chức năng hiện tại được bảo toàn
- Debug components có thể **bị vô hiệu hóa hoặc xóa** sau khi sửa lỗi
- Các sửa lỗi bao gồm **logging mở rộng** để troubleshooting
- **Hotkeys và GUI** giúp testing và debugging dễ dàng hơn

## 🆘 Nếu Vấn Đề Vẫn Tiếp Tục

1. Kiểm tra Unity Console để tìm thông báo lỗi
2. Dùng WorkerDebugger GUI để xác định các vấn đề cụ thể
3. Xác minh rằng tất cả hệ thống singleton (PeopleSystem, ResourceSystem, v.v.) tồn tại trong scene
4. Đảm bảo ResourceTypeSO assets được tạo và gán đúng cách

Các công cụ debug toàn diện sẽ giúp bạn xác định và giải quyết mọi vấn đề workers còn lại trong game ZValley!