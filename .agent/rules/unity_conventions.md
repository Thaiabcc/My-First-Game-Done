# Quy chuẩn Code Unity / C#

## Phiên bản Engine (Bắt buộc)
- Project sử dụng **Unity 6.7 (2D URP)**.
- **Dùng API mới của Unity 6:**
  - Dùng `Rigidbody2D.linearVelocity` thay cho `velocity` cũ.
  - Dùng `Object.FindFirstObjectByType<T>()` thay cho `FindObjectOfType<T>()`.
  - Dùng `Object.FindObjectsByType<T>(FindObjectsSortMode.None)` thay cho `FindObjectsOfType<T>()`.
- **Input System:** Ưu tiên dùng **New Input System** (`UnityEngine.InputSystem`) thay vì `Input.GetKey` cũ (trừ khi Project Settings bật Both).
- Không tự ý cài thêm package bên thứ ba nếu chưa hỏi.

1. **Không Hardcode:** Mọi thông số tuning (tốc độ, lực nhảy, cooldown, damage, duration) phải là `[SerializeField] private` hoặc nằm trong `ScriptableObject`. Dùng `const string` hoặc `Animator.StringToHash` cho Tag/Layer/Anim params.
2. **Comment tối giản:** CẤM comment giải thích dòng code hiển nhiên. Chỉ comment ngắn 1 dòng khi có lý do kỹ thuật đặc biệt (VD: lý do dùng `unscaledDeltaTime`).
3. **Không code thừa:** Không thêm `try/catch` hoặc null-check tràn lan cho component đã có `[RequireComponent]`. Không viết sẵn code "để sau này dùng".
4. **Đặt tên:** `_camelCase` cho private field, `PascalCase` cho public property/method.
5. **Hướng dẫn gắn Unity:** Sau khi sửa/tạo script, luôn tóm tắt ngắn gọn: gắn vào GameObject nào và kéo ref gì trên Inspector.
