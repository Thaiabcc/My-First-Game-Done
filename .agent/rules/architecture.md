# Quy tắc Kiến trúc (Unity 2D Pixel Action Platformer)

## 1. Cấu trúc thư mục
- `Assets/_Game/Scripts/Core/`: GameTime (WorldScale), EventBus, KineticManager.
- `Assets/_Game/Scripts/Player/`: PlayerController + `States/` (mỗi state 1 file riêng).
- `Assets/_Game/Scripts/Combat/`: IDamageable, ITimeFreezable, PendingDamage, HitstopController.
- `Assets/_Game/Scripts/Systems/`: TimeFreezeSystem, RelicManager, EchoDialogueSystem.
- `Assets/_Game/Scripts/Data/`: Định nghĩa ScriptableObject (RelicData, SkillData, EchoDialogueData).

## 2. Nguyên tắc tách rời
- Mỗi script chỉ làm 1 nhiệm vụ. Không để file vượt quá ~250 dòng.
- `PlayerController` KHÔNG tham chiếu trực tiếp đến `TimeFreezeSystem`, `RelicManager` hoặc UI. Giao tiếp chéo đi qua C# Events / `EventBus`.
- KHÔNG dùng `Time.timeScale = 0` trực tiếp. Quái, đạn, bẫy nhân thời gian với `GameTime.WorldScale`. Player và VFX dùng `Time.unscaledDeltaTime`.
- Mọi thực thể chịu sát thương implement `IDamageable`. Mọi thực thể bị đóng băng implement `ITimeFreezable`.
