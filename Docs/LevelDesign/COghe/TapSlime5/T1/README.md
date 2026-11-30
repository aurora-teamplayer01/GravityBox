# COghe — Hồ sơ level `T1` — `Bám kính, tuột tím`

Nguồn chuẩn: [quy trình và quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md), [luật kính](../../../../Verification/COgheGlassRule/README.md), [Day Lab](../../../../ArtDirection/COghe/STYLE_RULES.md), [bộ Tap Slime 5](../README.md).

## 1. Định danh, phạm vi và trạng thái

- LevelId / tên / vị trí: `coghe.spatial.plus.t1` / `Bám kính, tuột tím` / 68, sau F3, ngoài 65 màn và ngoài chuỗi học.
- Scene `Assets/_Game/Venom/SpatialCampaign/COgheSpatialPlusT1.unity`, definition `Definitions/SpatialPlusT1.asset`, builder `PlusT1` trong `Assets/_Game/Editor/COgheTapSlimeLevels.cs`.
- Người thực hiện / ngày / commit: Claude / 30/11/2026 / `e1adb6bd` (dựng), `7c4ad15f` (test sửa + clip).
- Phạm vi do Mrk giao 30/11/2026 01:29 UTC: 5 màn điều khiển chạm cũ, mỗi màn một đặc tính. T1 = bám.
- Trạng thái: **Prototype**. Có bằng chứng Editor/Mac batch (test tự động). Chưa chơi tay, chưa đo trên điện thoại.

## 2. Mục tiêu trải nghiệm

- Ý chính: cùng một thân, kính trong thì bám, lớp tím thì tuột. Chỉ leo bằng kính trong mới tới được lỗ thoát.
- Khoảnh khắc khám phá: chạm thẳng lỗ thoát từ sàn → COghe bò tới chân vách phải, leo lên lớp tím ~7 cm rồi đứng/tuột lại.
  Người chơi chạm kính trong ngay cạnh lỗ → COghe tự leo vách trái, bò qua trần, xuống vách phải.
- Vai trò: giới thiệu bộ đặc tính. Gần G1/G3 về hình thức (leo kính, qua trần); khác ở chỗ màn **không có cơ quan nào**,
  chỉ có tương phản bám/tuột trên chính đường người chơi thử đầu tiên.
- Gợi ý dưới tên: "Kính trong thì bám được; lớp tím thì tuột."

## 3. Hình học

- Hộp chuẩn 80 × 60 × 40 cm, sàn y −0,30, trần y +0,10. Spawn (−0,20; −0,25; −0,10).
- Lỗ thoát trên vách phải, tâm (0,40; −0,05; 0), bán kính 4,6 cm (mép dưới −0,096).
- Lớp tím (`SlipRegions`) 18 cm dưới chân vách trước, sau và phải (y −0,30 → −0,12). ≥ 12 cm (luật 6.1.3); mép trên thấp hơn mép lỗ 2,4 cm.
- Vách trái và trần: kính trần, bám. Không cờ `NoSlickClimb` (chạm xa được phép thử leo lớp tím rồi tuột, như bài Origin).
- Vách trái quay lưng với camera mở màn: chạm vào đó đi xuyên qua kính. Không cần chạm nó: chạm kính cạnh lỗ là đủ.

## 4. Lời giải và phục hồi

| Bước | Chạm | Kết quả |
| --- | --- | --- |
| 1 | Kính trong vách phải, cạnh lỗ (0,40; −0,03; −0,12) | Leo vách trái, qua trần, xuống vách phải |
| 2 | Lỗ thoát | Ra đủ 32 hạt, thắng |

- Sai thường gặp: chạm lỗ thoát từ sàn → đứng ở chân lớp tím. Chạm lại kính trong là đi tiếp. Gọi về sàn giữa chừng rồi giải lại: đạt.

## 5–7. Cơ quan, hình ảnh, ngân sách

- Không cơ quan. Lớp tím hiển thị bằng `COgheSoftEdges` từ đúng `SlipRegions` (mesh khớp dữ liệu).
- Không thêm vật lý, cơ quan động hay runtime mới. Chưa đo FPS.

## 8. Kiểm chứng (Unity 6000.3.19f1, Mac batch, Editor PlayMode)

| Ca | Test | Commit | Kết quả |
| --- | --- | --- | --- |
| Giải bằng chạm thật + Retry | `SpatialPlusT1Solve` | e1adb6bd | Đạt |
| Wander (kẹt) + Retry + giải | `SpatialPlusT1Wander` | e1adb6bd | Đạt: đi 5/tới 5, về nhà |
| 60 fps / 30 fps | `TapSlimeT1SolveAtFrameRate`, `TapSlimeT1SolveAt30Fps` | e1adb6bd | Đạt |
| Chạm lỗ từ sàn không vượt lớp tím | `TapSlimeT1ExitTapNeverCrossesTheCoating` | e1adb6bd | Đạt: không thắng, hạt cao nhất phía phải −0,228 (mép lớp tím −0,12) |
| Đối chứng không bám (fixture: mọi kính trơn) | `TapSlimeT1FailsWithoutCling` | e1adb6bd | Đạt: không thắng, hạt cao nhất −0,277 |
| Leo rồi gọi về, giải lại | `TapSlimeT1BackDownThenSolve` | 7c4ad15f | Đạt |
| `GlassExitTapSweep` (AUDIT_LEVELS=68) | Explicit | 7c4ad15f | 10 điểm xuất phát, 0 thắng (`Artifacts/TapSlime/exit-sweep-t1t2.tsv`) |
| `RandomTapsSweep` (COGHE_PROBE_LEVELS=68, 3 lượt) | Explicit | 09305bb0 | 0 ra ngoài hộp, 0 kẹt (run4, vòng 1) |
| Chạy lại toàn bộ test T1 (vòng 2, route đổi chữ ký) | | 4ec017f9, e6ddaf2e | Đạt (lượt 28/28 và 36/36) |
| Clip | `TapSlimeFilm` (Explicit) | 7c4ad15f | `COGHE_TAPSLIME_T1.mp4`, phát lại tự động |

Chưa làm: chơi tay, điện thoại.

## 10. Kết luận

Prototype đạt các test trên. Giai đoạn 2 (tấm kính trên ray chở thân bám) **bỏ**: theo đọc code của phiên buzz-52,
`COghePassengerLift` giả định sàn nằm ngang và lực cơ quan bị kẹp ±0,45 N, dưới trọng lượng thân 0,94 N; làm được cần sửa
runtime dùng chung, ngoài phạm vi vòng này. Tao chưa tự chạy probe cho ý đó.
