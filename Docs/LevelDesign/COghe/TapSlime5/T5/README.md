# COghe — Hồ sơ level `T5` — `Dẹp rồi bám`

Nguồn chuẩn: [quy trình và quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md), [luật kính](../../../../Verification/COgheGlassRule/README.md), [Day Lab](../../../../ArtDirection/COghe/STYLE_RULES.md), [bộ Tap Slime 5](../README.md).

## 1. Định danh, phạm vi và trạng thái

- LevelId / tên / vị trí: `coghe.spatial.plus.t5` / `Dẹp rồi bám` / **71** (T4 không vào thứ tự nên T5 đứng sau T3), ngoài 65 màn và ngoài chuỗi học.
- Scene `Assets/_Game/Venom/SpatialCampaign/COgheSpatialPlusT5.unity`, definition `Definitions/SpatialPlusT5.asset`, builder `PlusT5` trong `Assets/_Game/Editor/COgheTapSlimeLevels.cs`.
- Người thực hiện / ngày / commit: Claude / 30/11/2026 / `e6ddaf2e`.
- Trạng thái: **Prototype**. Bằng chứng Editor/Mac batch. Chưa chơi tay, chưa đo trên điện thoại. Không phải Boss.

## 2. Mục tiêu trải nghiệm

- Ý chính: tổng hợp, và là màn khó nhất của bộ. Phải dùng cả hai đặc tính theo thứ tự: dẹp người chui khe (T2) rồi bám kính trong (T1).
- Khác đề xuất "một phòng hai đường" của Codex: không có T4 thì đường thứ hai (bám rồi nảy qua khe hở) không có. Tao chọn nối tiếp để cả hai đặc tính đều bắt buộc.
- Gợi ý: "Chui qua khe sang phòng bên, rồi leo kính trong tới lỗ."

## 3. Hình học (chỉ dùng cấu hình đã đạt ở T1/T2)

- Hộp chuẩn 80 × 60 × 40 cm. Spawn (−0,22; −0,25; −0,05).
- Vách T2 nguyên mẫu: x = 0, dày 4 cm, khe 3,5 cm sát sàn, cửa z ±0,08 bít bằng thùng cố định tới lanh tô; trần và kính trước/sau phủ 12 cm hai bên vách; `NoSlickClimb` trên trần và kính trước/sau.
- Phòng phải kiểu T1: lỗ (0,40; −0,05; 0) trên kính phải, đáy kính phải phủ 18 cm (tới −0,12); kính trước phòng phải phủ 18 cm; **kính sau phòng phải trần** (để leo).
- Phòng trái: kính trần, nhưng trần và kính quanh vách đã phủ 12 cm nên không vòng qua vách được.

## 4. Lời giải và phục hồi

| Bước | Chạm | Kết quả |
| --- | --- | --- |
| 1 | Kính phải trần cạnh lỗ, phía kính sau (0,40; −0,03; 0,12) | Dẹp người chui khe, leo kính sau, men theo kính sang kính phải trên lớp phủ |
| 2 | Lỗ thoát | Thắng |

- Sai thường gặp: chạm lỗ từ đầu → chui khe rồi leo thẳng kính phải có phủ, tuột lại (như T1). Không thắng.
- Điểm chạm bước 1 nằm ở phía kính sau của lỗ: điểm của T1 (z −0,12) bắt thân bò ngang miệng lỗ và bị lỗ hút luôn (probe 30/11).
- Leo kính sau rồi gọi về: xuống, chui khe ngược về chỗ xuất phát, rồi giải được.

## 5–7. Cơ quan, hình ảnh, ngân sách

- Không cơ quan, không runtime mới. Chưa đo FPS.

## 8. Kiểm chứng (Unity 6000.3.19f1, Mac batch, Editor PlayMode; commit `e6ddaf2e`, worktree sạch: 36/36 trong lượt chung với T1–T3)

| Ca | Test | Kết quả |
| --- | --- | --- |
| Giải bằng chạm thật + Retry | `SpatialPlusT5Solve` | Đạt |
| Wander + Retry | `SpatialPlusT5Wander` | Đạt: đi 6, tới 4, về nhà |
| 60 / 30 fps | `TapSlimeT5SolveAtFrameRate`, `TapSlimeT5SolveAt30Fps` | Đạt |
| Thoát sớm + không thấy đường bỏ qua đặc tính trong các ca đã thử | `TapSlimeT5NoThirdRouteThenSolve` | Đạt ở `e6ddaf2e`: chạm lỗ trước → chui khe, nằm dưới sàn phòng phải (0,333; −0,285), không thắng. Kính cao phòng trái, trần trên vách: không vòng qua; mô trong mặt phẳng vách cao nhất 3,51 cm (chỉ trong khe). Codex review: cờ "đã bám kính sau" ở bản đó tính cả kính sau phòng trái; đã sửa thành kính sau phòng phải (x > 0,14), chạy lại ở commit cuối. |
| Đối chứng thân cứng (fixture) | `TapSlimeT5RigidBodyCannotPass` | Đạt: mặt phải xa nhất x −0,008 (mặt phải vách +0,020) |
| Đối chứng không bám (fixture: mọi kính trơn) | `TapSlimeT5FailsWithoutCling` | Đạt: vẫn chui sang phòng phải (nay là assert tiền đề, theo Codex), không thắng, hạt cao nhất −0,274 |
| Phục hồi qua khe hai chiều | `TapSlimeT5BackThroughTheSlitThenSolve` | Đạt: `FreedNodes`=0 |
| `GlassExitTapSweep` (AUDIT_LEVELS=71) | Explicit | 11 điểm xuất phát, 0 thắng |
| `RandomTapsSweep` (COGHE_PROBE_LEVELS=71, 3 lượt) | Explicit | 0 ra ngoài hộp, 0 kẹt |
| Clip | `TapSlimeFilm` (TAPSLIME_KEYS=T5) | `e6ddaf2e`, phát lại tự động |

Chưa làm: chơi tay, điện thoại, đo FPS.

## 10. Kết luận

Prototype đạt các test trên. Đây là màn khó nhất vì phải nghĩ hai bước (khe rồi kính), nhưng lời giải chỉ có hai chạm. Cần người chơi xác nhận có nhận ra kính sau phòng phải là kính trong (bám được) không.
