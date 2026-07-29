# Hướng dẫn làm Đề 2 - Câu 4 (VFX Graph)

Yêu cầu này yêu cầu tạo **VFX Graph** mô phỏng Particle rơi từ trên xuống, chạm đất biến mất và sinh ra cụm particle nhỏ xung quanh. Do đây là thao tác trên Node Editor (không dùng C# Script), bạn hãy làm theo các bước sau trong Unity:

1. **Tạo File VFX Graph mới:**
   - Chuột phải vào thư mục `Assets/Prefabs/VFX` -> `Create` -> `Visual Effects` -> `Visual Effect Graph`. Đặt tên là `FallingParticles`.

2. **Cấu hình Spawn & Initialize:**
   - Trong khối **Spawn**, chọn `Constant Rate` = 10 (số lượng hạt rơi mỗi giây).
   - Trong khối **Initialize**, thêm block `Set Position (AABox)` để tạo vùng rơi từ trên cao (VD: Y = 10, X và Z dao động -5 đến 5).
   - Thêm block `Set Lifetime Random` (VD: từ 2 đến 3 giây).

3. **Cấu hình Update (Rơi xuống & Chạm đất):**
   - Đảm bảo có block `Gravity` để hạt rơi xuống tự nhiên.
   - Thêm block **`Collide with AABox`** hoặc **`Collide with Depth Buffer`** (Tùy phiên bản URP/HDRP) để phát hiện chạm đất.
   - Đánh dấu tích vào tùy chọn **Kill on Collision** để hạt biến mất khi chạm đất.

4. **Tạo sự kiện sinh hạt con (Trigger Event):**
   - Trong khối Update, thêm Node **`Trigger Event On Die`**.
   - Tạo một Hệ thống Particle thứ 2 (System thứ 2) bên cạnh System chính.
   - Nối dây từ **`Trigger Event On Die`** của System 1 sang cổng **`GPU Event`** của System 2.

5. **Cấu hình System thứ 2 (Hạt con nổ ra):**
   - System 2 này sẽ nhận Event và sinh ra 5-10 hạt (dùng block `Set Count`).
   - Khởi tạo (Initialize) hạt con: Sử dụng block `Set Velocity Random` (Hướng bung ra xung quanh).
   - Set Lifetime cho hạt con rất ngắn (VD: 0.5 giây).
   - Update: Thêm lực ma sát (Linear Drag) để hạt con từ từ dừng lại và tan biến.

*Lưu file VFX Graph và kéo nó vào Scene để kiểm tra kết quả!*
