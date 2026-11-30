# COghe — Hồ sơ level `T2` — `Chui khe`

Nguồn chuẩn: [quy trình và quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md), [luật kính](../../../../Verification/COgheGlassRule/README.md), [Day Lab](../../../../ArtDirection/COghe/STYLE_RULES.md), [bộ Tap Slime 5](../README.md).

## 1. Định danh, phạm vi và trạng thái

- LevelId / tên / vị trí: `coghe.spatial.plus.t2` / `Chui khe` / 69, ngoài 65 màn và ngoài chuỗi học.
- Scene `Assets/_Game/Venom/SpatialCampaign/COgheSpatialPlusT2.unity`, definition `Definitions/SpatialPlusT2.asset`, builder `PlusT2` trong `Assets/_Game/Editor/COgheTapSlimeLevels.cs`.
- Người thực hiện / ngày / commit: Claude / 30/11/2026 / `e1adb6bd` (dựng), `7c4ad15f` (test sửa + clip).
- Trạng thái: **Prototype**. Bằng chứng Editor/Mac batch. Chưa chơi tay, chưa đo trên điện thoại.

## 2. Mục tiêu trải nghiệm

- Ý chính: thân COghe dẹp được. Vách tím chặn hai phòng, cửa rộng bị thùng cứng bít; khe 3,5 cm dưới vách (thân nghỉ ~6,8 cm) là đường duy nhất.
- Khám phá: chạm tay nắm A bên kia vách → COghe dẹp người chui khe, kéo A.
- Gợi ý: "Khe thấp hơn thân: COghe dẹp người chui qua, thùng cứng thì không."

## 3. Hình học

- Hộp chuẩn 80 × 60 × 40 cm. Spawn (−0,22; −0,25; −0,05).
- Vách ngăn tại x = 0, dày 4 cm, từ y −0,265 lên chạm trần (khe 3,5 cm sát sàn, đúng cấu hình Codex đã đo). Mọi mặt trơn, `NoSlickClimb`.
- Cửa z −0,08 → 0,08, bít bằng thùng ngà cố định (0,10 × 0,17 × 0,16 m) từ sàn lên tới đáy lanh tô: không có khe trên thùng.
  Vì thùng chạm sàn, khe thật là hai đoạn rộng 22 cm (z −0,30 → −0,08 và 0,08 → 0,30). Probe của Codex dùng khe suốt chiều rộng;
  khe 22 cm được kiểm bằng test riêng của màn này (dưới).
- Lớp tím 12 cm mỗi bên vách trên trần và kính trước/sau (không leo vòng qua vách).
- Phòng phải: tay nắm A trên sàn (0,20 → 0,28; −0,277; −0,14), lỗ thoát vách phải (0,40; −0,245; 0,10) có cửa chớp do A mở.
- Khe nhìn từ camera mở màn là một vệt mảnh dưới vách tím; tay nắm A và lỗ thoát nhìn thấy qua phía trên vách.

## 4. Lời giải và phục hồi

| Bước | Chạm | Kết quả |
| --- | --- | --- |
| 1 | Tay nắm A | Chui khe sang phòng phải, kéo A; cửa chớp mở |
| 2 | Lỗ thoát | Thắng |

- Chạm lỗ thoát trước khi kéo A: không ra được, vẫn giải tiếp được. Đi qua khe rồi quay về (đủ 32 hạt mỗi chiều), rồi giải: đạt.

## 5–7. Cơ quan, hình ảnh, ngân sách

- A (`ViewTask`) → `ExitShutter`. Không runtime mới.
- Chưa đo FPS.

## 8. Kiểm chứng (Unity 6000.3.19f1, Mac batch, Editor PlayMode)

| Ca | Test | Commit | Kết quả |
| --- | --- | --- | --- |
| Giải bằng chạm thật + Retry | `SpatialPlusT2Solve` | e1adb6bd | Đạt |
| Wander + Retry + giải | `SpatialPlusT2Wander` | e1adb6bd | Đạt: đi 6/tới 4 (nóc thùng không tới được, đúng thiết kế), về nhà |
| 60 / 30 fps | `TapSlimeT2SolveAtFrameRate`, `TapSlimeT2SolveAt30Fps` | e1adb6bd | Đạt |
| Không đường tắt (kính cao hai phòng, nóc, lỗ thoát) | `TapSlimeT2NoShortcut` | e1adb6bd | Đạt: không thắng, A không bị kéo |
| Thoát sớm rồi giải | `TapSlimeT2PrematureExitThenSolve` | e1adb6bd | Đạt |
| Hai chiều qua khe | `TapSlimeT2SlitBothWays` | e1adb6bd | Đạt: 32/32 mỗi chiều, `FreedNodes`=0, hạt cao nhất trong khe 3,50 / 3,61 cm |
| Đối chứng thân cứng (fixture: hộp cứng 7,4 × 6,8 × 7,4 cm, 0,096 kg, đẩy 2× trọng lượng 10 s) | `TapSlimeT2RigidBodyCannotPass` | 7c4ad15f | Đạt: không qua; mặt trước lún 1,2 cm vào mặt vách (collider mặt phẳng mỏng), thùng cửa không nhúc nhích |
| `GlassExitTapSweep` (AUDIT_LEVELS=69) | Explicit | 7c4ad15f | 13 điểm xuất phát, 0 thắng |
| `RandomTapsSweep` (COGHE_PROBE_LEVELS=69, 3 lượt) | Explicit | 09305bb0 | 0 ra ngoài hộp, 0 kẹt (run4, vòng 1) |
| Chạy lại toàn bộ test T2 (vòng 2, route đổi chữ ký) | | 4ec017f9, e6ddaf2e | Đạt (lượt 28/28 và 36/36) |
| Clip | `TapSlimeFilm` | 7c4ad15f | `COGHE_TAPSLIME_T2.mp4`, phát lại tự động |

Chưa làm: chơi tay, điện thoại, hầm dài / khe trên bậc (chưa đo 30 fps cho hầm).

## 10. Kết luận

Prototype đạt các test trên. Cần người chơi xác nhận khe đủ dễ thấy từ camera mở màn.
