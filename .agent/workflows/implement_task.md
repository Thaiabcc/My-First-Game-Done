# Quy trình thực hiện 1 Task
1. Đọc `docs/GDD_OnePager.md`, `docs/Data_Schema.md` và mục được giao trong `TASKS.md`.
2. Chỉ tạo/sửa các file nằm trong phạm vi task đó. Không tự ý refactor file đang chạy ổn.
3. Đảm bảo tuân thủ `.agent/rules/architecture.md` và `.agent/rules/unity_conventions.md`.
4. **Kiểm thử bắt buộc (Verification) trước khi đánh dấu xong:**
   - **Compile check:** Kiểm tra console/build của Unity (qua `unityMCP` nếu có) để đảm bảo **0 lỗi compile (red errors)**.
   - **Logic check (tùy loại task):** Nếu task là logic thuần (`KineticManager`, `PendingDamage`, `RelicManager`), kiểm tra biên độ (không chia cho 0, không bị kẹt state, giá trị không âm).
   - **Chốt nghiệm thu ngắn gọn:** Nếu task liên quan đến cảm giác chơi (*game feel*, animation, physics), ghi rõ 2–3 dòng **cách bạn tự test nhanh trong Play Mode** (ví dụ: *"Bấm Space khi vừa rời mép vực 0.08s xem có nhảy được không"*).
5. Chỉ khi pass Compile check mới đánh dấu `[x]` vào `TASKS.md`, sau đó liệt kê file đã tạo/sửa.
