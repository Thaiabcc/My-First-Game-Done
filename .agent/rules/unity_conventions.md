# Quy chuẩn Code Unity / C#

1. **Không Hardcode:** Mọi thông số tuning (tốc độ, lực nhảy, cooldown, damage, duration) phải là `[SerializeField] private` hoặc nằm trong `ScriptableObject`. Dùng `const string` hoặc `Animator.StringToHash` cho Tag/Layer/Anim params.
2. **Comment tối giản:** CẤM comment giải thích dòng code hiển nhiên. Chỉ comment ngắn 1 dòng khi có lý do kỹ thuật đặc biệt (VD: lý do dùng `unscaledDeltaTime`).
3. **Không code thừa:** Không thêm `try/catch` hoặc null-check tràn lan cho component đã có `[RequireComponent]`. Không viết sẵn code "để sau này dùng".
4. **Đặt tên:** `_camelCase` cho private field, `PascalCase` cho public property/method.
5. **Hướng dẫn gắn Unity:** Sau khi sửa/tạo script, luôn tóm tắt ngắn gọn: gắn vào GameObject nào và kéo ref gì trên Inspector.
