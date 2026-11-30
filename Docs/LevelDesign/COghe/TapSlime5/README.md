# Tap Slime 5 — năm màn, điều khiển chạm giao việc, mỗi màn một đặc tính slime

Yêu cầu: Mrk 30/11/2026 01:29 UTC (thread Venom `0a0d672f…`): "build 5 levels mới sử dụng cơ chế điều khiển cũ để thể hiện
rõ ràng các đặc tính của COghe". Điều khiển cũ = chạm giao việc (chạm đích, COghe tự làm; xoay/pinch camera giữ nguyên),
không phải kéo–thả của Slime Trial.

Luật chọn màn: đặc tính phải **đổi cách giải**, và mỗi màn có một ca đối chứng "không có đặc tính thì thua".

| Màn | Khoá | Đặc tính | Vị trí | Trạng thái |
| --- | --- | --- | --- | --- |
| [T1](T1/README.md) | `coghe.spatial.plus.t1` | Bám: kính trong bám, lớp tím tuột | 68 (sau F3, ngoài 65) | Prototype, test Editor/Mac batch đạt |
| [T2](T2/README.md) | `coghe.spatial.plus.t2` | Dẹp: chui khe 3,5 cm | 69 (ngoài 65) | Prototype, test Editor/Mac batch đạt |
| [T3](T3/README.md) | `coghe.spatial.plus.t3` | Nhẹ: gió nâng nửa thân của Q, cả thân chìm | 70 (ngoài 65) | Prototype, test Editor/Mac batch đạt (`4ec017f9`). Dùng `COgheSlimeBodyDraft` (Codex `3c3aa518`) |
| [T4](T4/README.md) | — | Đàn hồi | **chưa đạt** | Việc còn chặn, vẫn trong phạm vi năm màn. Nảy có thật (8 cm so với 0,3 cm) nhưng chưa thành màn chắc chắn. Bản chẩn đoán `ced00d05`, gỡ khỏi thứ tự ở `7ad9c47d`. Hướng neo căng–bật mới là ứng viên cần prototype; chưa có runtime |
| [T5](T5/README.md) | `coghe.spatial.plus.t5` | Tổng hợp: dẹp qua khe (T2) rồi bám kính (T1) | 71 (ngoài 65) | Prototype, test Editor/Mac batch đạt (`e6ddaf2e`) |

## Cách vào màn 68–71 trong bản build thử

Bản build thử (Android `COgheAndroidBuilder.BuildSpatial`, có `COGHE_TEST_TOOLS`): mở app, vào một màn bất kỳ, bấm nút Tạm dừng →
**Test levels** (Levels (test)) → cuộn xuống cuối → chạm **68** (T1), **69** (T2), **70** (T3), **71** (T5). Bản store (`COGHE_STORE=1`) không có bảng này;
ở đó các màn nằm sau F3 và phải đi hết 67 màn mới tới.

## Tích hợp

- Code: `Assets/_Game/Editor/COgheTapSlimeLevels.cs` (`PlusT1`, `PlusT2`, batch `GenerateTapSlimeLevels`),
  route `Assets/_Game/Venom/Runtime/ChapterProof/COgheTapSlimeRoutes.cs`, test `Assets/_Game/Tests/PlayMode/COgheTapSlimeTests.cs`.
- Đăng ký: cuối `PlusLevels` (sau F3, luật 6.4.3), cuối `SpatialOrder` sau dấu `// Prototypes` nên
  `Tools/check-coghe-curriculum.py` vẫn đếm 67 và không đổi chuỗi học. Catalog sản phẩm 67 → 69 (vòng 1) → 70 (T3) → 71 (T5); ba test đếm số màn sửa theo. Vòng 2 sửa luôn lỗi vòng 1: chú thích `//` chèn giữa dòng đã nuốt mất assert vị trí F1 và assert `ProgressKey` ở hai test đếm.
  `COgheGlassRuleAuthoring.Configure` bỏ qua khoá `T` như khoá `G` (lớp phủ do builder khai báo, không sinh tự động).
  `COgheSpatialPlusScenario` chuyển T1–T3, T5 sang `COgheTapSlimeRoutes` (vòng 2 truyền thêm hàm chạm `tap`).
- Save: ID ổn định mới, 67 vị trí cũ không đổi, không cần revision trong `COgheProgressionMilestones`.
- Dựng lại: Unity batch `-executeMethod GravityBox.Editor.VenomCampaignBuilder.GenerateTapSlimeLevels -coghe-plus-levels T1,T2,T3,T5`
  (dựng hai scene, `ApplySpatialOrder`, `RenumberSpatialPlaques`, `COgheProductUIBuilder.Prepare`). Bắt buộc có `-coghe-plus-levels`.
- `Tools/verify-coghe-expansion.sh` chạy toàn bộ PlayMode, không có danh sách test để đăng ký thêm.

## Runtime mới

Nhánh có commit cơ chế của Codex `3c3aa518` (cherry-pick từ `301a1b72`: gió và thân đàn hồi, chỉ bật khi màn khai báo component).
T1 và T2 không đặt hai component đó. T3 đặt `COgheSlimeBodyDraft` bằng builder (không sửa runtime). Không sửa `VenomCampaignMotion`,
`CohesiveOrganism`, bộ tìm đường hay cơ quan dùng chung. Khe của T2 dựa trên probe của Codex (30/11, `/tmp/coghe-slit-probe3.xml`, 6/6):
khe 3,5 cm, vách 4 cm, đi và về ở 60/30 fps, khe 5 cm qua, hầm 24 cm qua ở 60 fps; 32/32 hạt, `FreedNodes`=0.

Phát hiện khi dựng T3 (đo trong scene, chi tiết ở [T3](T3/README.md) mục 5): trong bố cục gió chạm sàn trần, cả thân đang bám bị nhấc
rồi nhấp nhô và kẹt (kết quả của bố cục đó, chưa phải luật chung); bộ tìm đường không tự bước khỏi mép; nửa thân được nâng đi thẳng đứng.

## Bản build giao Mrk (30/11/2026)

- APK Android thử (ARM64, IL2CPP, có `COGHE_TEST_TOOLS`): `~/.buzz/OUTBOX/TapSlime5/COghe-TapSlime5-967e6a2f.apk`, dựng bằng
  `COgheAndroidBuilder.BuildSpatial` từ bản chép không dấu cách của `967e6a2f` (45 161 file tracked trùng hash với commit), 59 528 378 byte,
  sha256 `d01adb65fc4ee1f038fefed90208d97e448c6d097a281553fe79291c8a7f9b21`. Không đưa lên GitHub (repo public).
  (Bản `7e919dc7` dựng trước đó đã xoá: thiếu mục Clever book cho 68–71.)
- Smoke trên emulator Android 11 (arm64, 1080 × 2340, swiftshader; không phải điện thoại thật): app chạy, qua màn chọn tuổi, đồng ý,
  bỏ qua intro, vào màn 01; Tạm dừng → Levels (test) có đủ 68–71. Cả bốn màn giải bằng chạm `adb` thật: 68 (T1) 2 chạm, 69 (T2) 2 chạm,
  70 (T3) khoảng 10 chạm, 71 (T5) 2 chạm. Ở 70, bước gọi hai nửa nhập lại trên kệ khó: hai lần chạm đầu không nhập; lần chạm thứ ba,
  sát lỗ, thì thắng (hai nửa đã nhập rồi ra). Ảnh: `~/.buzz/OUTBOX/TapSlime5/emulator/`. Không đo FPS, không đánh giá cảm giác cầm máy.
