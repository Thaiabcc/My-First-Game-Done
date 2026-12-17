# Quy trình thực hiện 1 Task

1. **Đọc task:** Đọc `docs/GDD_OnePager.md`, `docs/Data_Schema.md`, mục được giao trong `TASKS.md`, cùng `.agent/rules/architecture.md`, `.agent/rules/unity_conventions.md` và `.agent/skills/unity6-gameplay.md`.
2. **Lập kế hoạch ngắn:** Xác định danh sách file cần tạo/sửa trong phạm vi task (không tự ý refactor code đang chạy ổn) và các component/ref cần gắn trên Inspector.
3. **Viết code:** Triển khai theo chuẩn Unity 6.7 (`linearVelocity`, `FindFirstObjectByType`, New Input System, `GameTime.WorldScale`, `EventBus`), **không hardcode** (`[SerializeField] private` / `ScriptableObject` / `Animator.StringToHash`) và **comment tối giản** (chỉ giải thích lý do kỹ thuật đặc biệt).
4. **Kiểm tra 0 lỗi compile qua `unityMCP`:** Dùng `unityMCP` (`read_console` / refresh) để đảm bảo **0 lỗi compile (red errors)**; nếu là task logic thuần (`KineticManager`, `PendingDamage`, `RelicManager`), kiểm tra thêm biên độ (không chia cho 0, không kẹt state, giá trị không âm).
5. **Hướng dẫn tự test & chốt `TASKS.md`:** Chỉ khi pass Compile check mới đánh dấu `[x]` vào mục tương ứng trong `TASKS.md`, liệt kê các file đã tạo/sửa, tóm tắt cách gắn Inspector và **ghi rõ 2 dòng hướng dẫn tự test trong Play Mode**.
