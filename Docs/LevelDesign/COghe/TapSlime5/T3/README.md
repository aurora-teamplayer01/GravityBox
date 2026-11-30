# COghe — Hồ sơ level `T3` — `Nhẹ thì bay`

Nguồn chuẩn: [quy trình và quy tắc level](../../../../COGHE_LEVEL_DESIGN_RULES.md), [luật kính](../../../../Verification/COgheGlassRule/README.md), [Day Lab](../../../../ArtDirection/COghe/STYLE_RULES.md), [bộ Tap Slime 5](../README.md).

## 1. Định danh, phạm vi và trạng thái

- LevelId / tên / vị trí: `coghe.spatial.plus.t3` / `Nhẹ thì bay` / 70, sau T2, ngoài 65 màn và ngoài chuỗi học.
- Scene `Assets/_Game/Venom/SpatialCampaign/COgheSpatialPlusT3.unity`, definition `Definitions/SpatialPlusT3.asset`, builder `PlusT3` trong `Assets/_Game/Editor/COgheTapSlimeLevels.cs`.
- Người thực hiện / ngày / commit: Claude / 30/11/2026 / `4ec017f9` (dựng + test), `500214e1` (cảnh đối chứng trong clip).
- Phạm vi: Mrk 30/11/2026 02:15 UTC "hoàn thiện 5 màn". T3 = nhẹ.
- Runtime: `COgheSlimeBodyDraft` của Codex (`3c3aa518`), đặt bằng builder, không sửa runtime.
- Trạng thái: **Prototype**. Bằng chứng Editor/Mac batch. Chưa chơi tay, chưa đo trên điện thoại.

## 2. Mục tiêu trải nghiệm

- Ý chính: luồng gió nâng mảnh theo khối lượng mũ 2/3. Cả thân nặng hơn lực nâng (0,86 N so với 0,94 N), nửa thân nhẹ hơn (0,54 N so với 0,47 N). Khối lượng giữ nguyên, chỉ chia ra mới bay.
- Khám phá: cả thân trượt xuống dốc tím, chìm xuyên qua gió xuống đáy giếng. Chia đôi ở Q thì nửa thân vừa bước qua mép đã bị thổi thẳng lên dính dưới kệ.
- Gợi ý dưới tên: "Cả thân quá nặng cho luồng gió; chia đôi ở Q thì từng nửa bay lên."

## 3. Hình học (toạ độ gốc hộp, mét)

- Hộp chuẩn 80 × 60 × 40 cm. Sàn đầu (bare) cao 11 cm: x −0,40 → 0,10, mặt −0,19. Spawn (−0,20; −0,14; −0,20). Máy Q (−0,20; −0,19; 0,06).
- Dốc trượt tím (`Slippery`, `NoSlickClimb`) từ mép (0,10; −0,19) xuống sàn (0,22; −0,30), z −0,14 → 0,30. Gầm dốc kín (sàn đầu, cầu tàu, kính sau).
- Cầu tàu (bare, cao bằng sàn đầu) x 0,10 → 0,22, z −0,30 → −0,14. Mặt đầu x 0,22 là đường bò ra khỏi giếng; mặt sau (giáp dốc) trơn, `NoSlickClimb`.
- Gió `COgheSlimeBodyDraft`: tâm (0,25; −0,11; 0,125), kích thước (0,30; 0,21; 0,33): từ −0,215 (8,5 cm trên đáy giếng) lên −0,005; cách cầu tàu 10 cm.
  `ForceAtRest` 0,86 N, `WindSpeed` 2,5 m/s, `ReferenceMass` 0,096 kg (mặc định của Codex).
- Kệ (bare mọi mặt) x 0,06 → 0,22, z 0,06 → 0,298, đáy −0,02, mặt 0,0: treo trên kính sau ngay trên mép dốc (cao 17 cm so với sàn đầu).
- Lỗ thoát trên kính sau (0,14; 0,05; 0,30), mép dưới cách mặt kệ 4 mm.
- Lớp tím: mọi kính 12 cm trên sàn đầu (−0,07); quanh vùng gió tới trần (trước, phải, phần sau ngoài kệ); kính sau dưới kệ tới −0,02. Trên kệ kính sau trần (kính của lỗ).

## 4. Lời giải và phục hồi

| Bước | Chạm | Kết quả |
| --- | --- | --- |
| 1 | Q | Q chia đúng 16 + 16 |
| 2 | Nửa phải, rồi dốc tím (0,13; −0,22; 0,20) | Bước qua mép, gió thổi thẳng lên, bám đáy kệ |
| 3 | Mặt kệ (0,09; 0; 0,18) | Bò vòng mép lên mặt kệ |
| 4 | Nửa trái: ra trước Q, tới mép, dốc tím (z 0,12), rồi mặt kệ (0,18; 0; 0,10) | Như bước 2–3 |
| 5 | Gọi hai nửa lại giữa kệ | Nhập lại (lỗ chỉ nhận một thân liền, `VenomCampaign.EvaluateExit`) |
| 6 | Lỗ thoát | Thắng |

- Sai thường gặp: cả thân chạm dốc → trượt xuyên gió xuống đáy giếng (dưới gió), bò lên đầu cầu tàu về sàn đầu (test, 3 vị trí dốc: giữa và hai mép gió).
- Cả thân chạm kệ / lỗ từ sàn: đứng ở mép hoặc dưới kệ, không lên.

## 5. Vì sao bố cục như vậy (đo trong scene này, probe 30/11/2026)

1. Lỗ thoát không nhận một nửa: nửa đầu tiên chui ra → `MergeFailure`, thua. Nên kệ là chỗ hai nửa nhập lại.
2. **Trong bố cục cũ (gió chạm sàn trần), cả thân đang bám bị gió nhấc lên rồi nhấp nhô.** Khi có ≥2 hạt bám, lực bò bù trọng lực (`VenomCampaignMotion`, `acceleration=Vector3.up*9.81f`) nhưng vẫn còn phanh vận tốc, lực dính và giới hạn lực (Codex review 30/11). Đo được: cả thân 32 hạt nhấp nhô, kẹt không bò ra (Wander hỏng). Đây là kết quả của bố cục đó, chưa phải luật chung. Tao không sửa runtime, chỉ đổi bố cục: trong gió không có mặt nào bám được trừ kệ, và gió dừng 8,5 cm trên đáy giếng.
3. Bộ tìm đường không tự bước khỏi mép: nửa thân chạm kệ từ sàn chỉ đi tới "điểm gần nhất" rồi đứng. Dốc trơn là cách vào gió: chạm dốc, thân trượt, hết bám thì gió nâng.
4. Nửa thân được nâng đi thẳng lên (không có lực ngang trong không khí), nên kệ phải nằm ngay trên mép dốc.
5. Ở mép, cả thân (một phần trên sàn đầu, một phần trong gió) chồm lên khoảng 9–10 cm trước khi trượt: hạt cao nhất −0,064 đến −0,087 trong các test; đáy kệ −0,02.

## 6–7. Cơ quan, hình ảnh, ngân sách

- Q (`NextQuantum`), gió (`COgheSlimeBodyDraft`, `CanRotate=false`). Lưới thông gió dưới đáy giếng chỉ để nhìn (không collider).
- Chưa đo FPS.

## 8. Kiểm chứng (Unity 6000.3.19f1, Mac batch, Editor PlayMode; commit `4ec017f9`, worktree sạch)

| Ca | Test | Kết quả |
| --- | --- | --- |
| Giải bằng chạm thật + Retry | `SpatialPlusT3Solve` | Đạt |
| Wander + Retry | `SpatialPlusT3Wander` | Đạt: đi 16, tới 8; 8 điểm không tới bằng đi bộ (3 điểm sàn nằm dưới sàn đầu, 3 điểm trên kệ, 2 góc đáy giếng: chỉ xuống được bằng dốc), về nhà |
| 60 / 30 fps (khung hình mỗi 2 / 4 tick) | `TapSlimeT3SolveAtFrameRate`, `TapSlimeT3SolveAt30Fps` | Đạt |
| Gió đi qua vòng lặp game | `TapSlimeT3WindRunsThroughTheGameLoop` | Đạt: gió nằm trong `game.Mechanisms`, `CanRotate=false`; khi giải thật tối đa 16 hạt trong gió, lực nâng 0,54 N; Retry → `AppliedForce`=0, `ImmersedParticles`=0; sau Retry gió tác dụng lại |
| Đối chứng cả thân (không Q; chạm lỗ trước = thoát sớm, kệ, dốc, kính) | `TapSlimeT3WholeBodyStaysDown` | Đạt: không thắng, không tách, hạt cao nhất −0,064 (đáy kệ −0,02) |
| Đối chứng mảnh 3/4 (fixture: `Matter.Partition` 24/8, tách 15 cm như fixture của Codex) | `TapSlimeT3ThreeQuarterPieceFixture` | **Phát hiện**: mảnh 24 hạt trượt dốc rồi **cũng lên tới đáy kệ** (hạt cao nhất −0,027). Mô hình 1-D cho dư +0,004 N; trên dốc trơn không có gì cản. Mảnh 1/4 cũng lên. Không thắng (hai mảnh rời). |
| Phục hồi: cả thân trượt dốc ở giữa và hai mép gió (z 0,10 / −0,06 / 0,27) rồi về nhà, rồi giải | `TapSlimeT3WholeBodyWalksOutOfTheWind` | Đạt: nằm trên đáy giếng (−0,284…−0,286); ở mép z −0,06 chỉ 4 hạt chạm gió |
| `GlassExitTapSweep` (AUDIT_LEVELS=70) | Explicit | 26 điểm: 23 không, 2 không đứng được, 1 thắng: xuất phát ngay trên mặt kệ (chính bệ thoát của lời giải) |
| `RandomTapsSweep` (COGHE_PROBE_LEVELS=70, 3 lượt) | Explicit | 0 ra ngoài hộp, 0 kẹt, 0 thua khác |
| Clip | `TapSlimeFilm` (TAPSLIME_KEYS=T3) | `500214e1`, phát lại tự động |

Chưa làm: chơi tay, điện thoại, đo FPS. Mảnh 3/4 trong fixture lên được, nên chuỗi Q → nửa → Q → phần tư → gộp nửa + phần tư **có thể** cũng lên kệ. Đây là khả năng chưa kiểm chứng: chưa có lời giải toàn trình bằng chạm cho chuỗi đó (Codex review 30/11).

## 10. Kết luận

Prototype đạt các test trên. Điểm cần người chơi xác nhận: có hiểu "chạm dốc tím" là cách thả nửa thân vào gió không (chạm thẳng kệ thì nửa thân chỉ đi tới chỗ gần nhất).
