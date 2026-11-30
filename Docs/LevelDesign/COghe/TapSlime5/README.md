# Tap Slime 5 — năm màn, điều khiển chạm giao việc, mỗi màn một đặc tính slime

Yêu cầu: Mrk 30/11/2026 01:29 UTC (thread Venom `0a0d672f…`): "build 5 levels mới sử dụng cơ chế điều khiển cũ để thể hiện
rõ ràng các đặc tính của COghe". Điều khiển cũ = chạm giao việc (chạm đích, COghe tự làm; xoay/pinch camera giữ nguyên),
không phải kéo–thả của Slime Trial.

Luật chọn màn: đặc tính phải **đổi cách giải**, và mỗi màn có một ca đối chứng "không có đặc tính thì thua".

| Màn | Khoá | Đặc tính | Vị trí | Trạng thái |
| --- | --- | --- | --- | --- |
| [T1](T1/README.md) | `coghe.spatial.plus.t1` | Bám: kính trong bám, lớp tím tuột | 68 (sau F3, ngoài 65) | Prototype, test Editor/Mac batch đạt |
| [T2](T2/README.md) | `coghe.spatial.plus.t2` | Dẹp: chui khe 3,5 cm | 69 (ngoài 65) | Prototype, test Editor/Mac batch đạt |
| T3 | — | Nhẹ (gió nâng theo khối lượng mảnh) | — | Chưa dựng (ngoài vòng 1). Runtime `COgheSlimeBodyDraft` đã có trong nhánh ở `3c3aa518` |
| T4 | — | Đàn hồi | — | Chưa dựng (ngoài vòng 1). Runtime `COgheSlimeBodyElastic` đã có ở `3c3aa518` |
| T5 | — | Tổng hợp | — | Chưa dựng |

## Tích hợp

- Code: `Assets/_Game/Editor/COgheTapSlimeLevels.cs` (`PlusT1`, `PlusT2`, batch `GenerateTapSlimeLevels`),
  route `Assets/_Game/Venom/Runtime/ChapterProof/COgheTapSlimeRoutes.cs`, test `Assets/_Game/Tests/PlayMode/COgheTapSlimeTests.cs`.
- Đăng ký: cuối `PlusLevels` (sau F3, luật 6.4.3), cuối `SpatialOrder` sau dấu `// Prototypes` nên
  `Tools/check-coghe-curriculum.py` vẫn đếm 67 và không đổi chuỗi học. Catalog sản phẩm 67 → 69; ba test đếm số màn sửa theo.
  `COgheGlassRuleAuthoring.Configure` bỏ qua khoá `T` như khoá `G` (lớp phủ do builder khai báo, không sinh tự động).
  `COgheSpatialPlusScenario` chuyển T1/T2 sang `COgheTapSlimeRoutes`.
- Save: ID ổn định mới, 67 vị trí cũ không đổi, không cần revision trong `COgheProgressionMilestones`.
- Dựng lại: Unity batch `-executeMethod GravityBox.Editor.VenomCampaignBuilder.GenerateTapSlimeLevels -coghe-plus-levels T1,T2`
  (dựng hai scene, `ApplySpatialOrder`, `RenumberSpatialPlaques`, `COgheProductUIBuilder.Prepare`). Bắt buộc có `-coghe-plus-levels`.
- `Tools/verify-coghe-expansion.sh` chạy toàn bộ PlayMode, không có danh sách test để đăng ký thêm.

## Không dùng runtime mới

Nhánh có commit cơ chế của Codex `3c3aa518` (cherry-pick từ `301a1b72`: gió và thân đàn hồi, chỉ bật khi màn khai báo component).
T1 và T2 không đặt hai component đó; chúng chỉ dùng runtime đã có ở `b8b69f03`. Không sửa `VenomCampaignMotion`, `CohesiveOrganism`, bộ tìm đường hay cơ quan
dùng chung. Khe của T2 dựa trên probe của Codex (30/11, `/tmp/coghe-slit-probe3.xml`, 6/6): khe 3,5 cm, vách 4 cm, đi và về ở
60/30 fps, khe 5 cm qua, hầm 24 cm qua ở 60 fps; 32/32 hạt, `FreedNodes`=0.
