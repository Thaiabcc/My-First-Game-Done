---
name: unity6-gameplay
description: Chuẩn lập trình gameplay Unity 6.7 (2D URP) cho dự án, gồm linearVelocity, FindFirstObjectByType, New Input System, GameTime.WorldScale và EventBus.
---

# Skill: Unity 6.7 Gameplay (2D URP)

Áp dụng khi tạo hoặc sửa mọi script gameplay trong `Assets/_Game/Scripts/`.

## 1. API bắt buộc của Unity 6.7
- **Physics 2D:** Luôn dùng `Rigidbody2D.linearVelocity` (CẤM dùng `rb.velocity` đã deprecated).
- **Tìm kiếm Scene Object:**
  - Dùng `Object.FindFirstObjectByType<T>()` thay cho `FindObjectOfType<T>()`.
  - Dùng `Object.FindObjectsByType<T>(FindObjectsSortMode.None)` thay cho `FindObjectsOfType<T>()`.
- **New Input System:** Dùng `UnityEngine.InputSystem` (ví dụ `InputActionReference`, `InputSystem_Actions`, `PlayerInput`), tránh dùng `UnityEngine.Input.GetKey*`.

## 2. Thời gian & Time Freeze (`GameTime.WorldScale`)
- **CẤM** set `Time.timeScale = 0` trực tiếp cho cơ chế Time Freeze.
- **Thế giới bị đóng băng** (quái, đạn, bẫy, timer môi trường): implement `ITimeFreezable` và nhân tốc độ / delta thời gian với `GameTime.WorldScale` (`Time.deltaTime * GameTime.WorldScale`).
- **Player & VFX:** dùng `Time.unscaledDeltaTime` để di chuyển, slide-roll, chém và phát hiệu ứng bình thường trong lúc Time Freeze.

## 3. Tách rời & Giao tiếp (`EventBus`)
- `PlayerController` và các `State` **không** tham chiếu trực tiếp tới `TimeFreezeSystem`, `RelicManager` hoặc UI.
- Mọi giao tiếp chéo giữa hệ thống (tích/tiêu Nhịp, kích hoạt Time Freeze, nhặt Relic, đổi thoại) đi qua `EventBus` hoặc C# `event`/`Action`.
- Thực thể nhận sát thương implement `IDamageable`; thực thể bị đóng băng implement `ITimeFreezable`.

## 4. Quy chuẩn code sạch
- Mỗi file chỉ làm 1 nhiệm vụ, giữ độ dài hợp lý (~250 dòng trở xuống).
- **Không hardcode:** thông số tuning đặt ở `[SerializeField] private` hoặc `ScriptableObject`; dùng `const string` và `Animator.StringToHash` cho Tag/Layer/Anim parameters.
- **Comment tối giản:** chỉ comment 1 dòng khi có lý do kỹ thuật đặc biệt (như lý do dùng `unscaledDeltaTime`).
- Đặt tên `_camelCase` cho private field, `PascalCase` cho public property/method; không thêm `try/catch` hay null-check thừa cho component đã có `[RequireComponent]`.
- Sau khi tạo/sửa script, luôn nêu ngắn gọn gắn vào GameObject nào và kéo ref gì trên Inspector.
