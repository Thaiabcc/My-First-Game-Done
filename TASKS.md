# Kế hoạch Prototype 14 Ngày

## Giai đoạn 1: Khóa cứng Game Feel (Ngày 1 - 4)
- [x] Ngày 1: Dựng scene `01_Gym_Feel` (sàn phẳng, 1 dốc nghiêng, vài bục cao thấp, 1 tường).
- [x] Ngày 2: Tạo `PlayerController` + States cơ bản (`Idle`, `Run`, `Jump`) có Coyote Time (~0.1s), Jump Buffering (~0.12s), cắt độ cao nhảy khi thả nút sớm.
- [x] Ngày 3: Tạo `SlideRollState` (giữ đà qua dốc, i-frame ngắn, squash & stretch bằng code, particle bụi pixel).
- [x] Ngày 4: Nối Animator chuyển cảnh + đòn chém thường (`AttackState`) có Hitstop (~0.04s).

## Giai đoạn 2: Trục liên kết & Time Freeze (Ngày 5 - 8)
- [ ] Ngày 5: Tạo `GameTime.cs` (`WorldScale`), `ITimeFreezable`, `IDamageable`, `KineticManager` (tích/tiêu Nhịp).
- [ ] Ngày 6: Tạo `TimeFreezeSystem` Bậc 1 (`WorldScale = 0`, găm `PendingDamage` lên quái, hết giờ nổ dame cùng lúc).
- [ ] Ngày 7: Nâng cấp `TimeFreezeSystem` Bậc 2 (lưu thêm `PendingForce` vector khi chém/húc lúc đóng băng, hết giờ bắn văng đúng hướng).
- [ ] Ngày 8: Tạo 3 quái whitebox (đứng đất, bay lơ lửng, bắn đạn chậm).

## Giai đoạn 3: Relic Gacha & Lore (Ngày 9 - 11)
- [ ] Ngày 9: Tạo `RelicData`, `RelicManager` và 3 asset Relic mẫu (*Con Lắc Gãy*, *Gót Sắt Vỡ*, *Đồng Hồ Lệch*).
- [ ] Ngày 10: Tạo Prefab Bàn Tế Gacha (`AltarGachaUI` rút ngẫu nhiên Relic + hiện 1 dòng `loreShort`).
- [ ] Ngày 11: Tạo `EchoDialogueSystem` cho Tàn Hồn Boss (đọc `echoTag` từ Relic đang mang để đổi thoại).

## Giai đoạn 4: Vertical Slice (Ngày 12 - 14)
- [ ] Ngày 12: Dựng scene `02_VerticalSlice` nối 4 khu: Khởi đầu → Chiến đấu → Bàn tế → Mini-Boss & Tàn hồn.
- [ ] Ngày 13: Tạo Mini-Boss (2 chiêu: lao tới + bắn đạn chậm) + hiệu ứng âm thanh/màu sắc Time Freeze.
- [ ] Ngày 14: Chơi thử và tinh chỉnh toàn bộ thông số Inspector cho sướng tay.
